using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Text;

namespace FakeConsole
{
    /// <summary>一件物品的数据库信息。未知字段为 -1。</summary>
    public class DbItem
    {
        public string Name;
        public int StdMode = -1;
        // Need 表示需求类型，NeedLevel 表示需求数值；DC/MC/SC 取上限字段（DC2 等）。
        // 这些字段只用于自动换装时推断职业倾向，读不到时保持 -1。
        public int Need = -1;
        public int NeedLevel = -1;
        public int Dc = -1;
        public int Mc = -1;
        public int Sc = -1;
    }

    public class HeroDbResult
    {
        public string Path;
        public bool Found;
        public bool Ok;
        public string Error;
        public List<DbItem> DbItems = new List<DbItem>();
        // 与 DbItems 同序的名字/StdMode 列表，保留给主界面分类筛选等旧代码用。
        public List<string> Items = new List<string>();
        public List<int> ItemStdModes = new List<int>();
        public List<string> Skills = new List<string>();
    }

    /// <summary>
    /// 读取 GOM 版本目录下 Mud2\DB\HeroDB.MDB 里的物品表（StdItems）和技能表（Magic）。
    /// 只读打开，不修改数据库文件。
    /// 程序需编译为 x86，才能使用 32 位的 Microsoft.Jet.OLEDB.4.0。
    /// </summary>
    public static class HeroDbReader
    {
        public const string RelativePath = "Mud2\\DB\\HeroDB.MDB";

        public static string Find(string versionDir, string envir)
        {
            List<string> starts = new List<string>();
            if (!string.IsNullOrEmpty(envir)) starts.Add(envir);
            if (!string.IsNullOrEmpty(versionDir)) starts.Add(versionDir);
            foreach (string start in starts)
            {
                try
                {
                    DirectoryInfo d = new DirectoryInfo(start.Trim().TrimEnd('\\', '/'));
                    for (int i = 0; i < 8 && d != null; i++)
                    {
                        string candidate = Path.Combine(d.FullName, "Mud2", "DB", "HeroDB.MDB");
                        if (File.Exists(candidate)) return candidate;
                        d = d.Parent;
                    }
                }
                catch { }
            }
            return null;
        }

        public static HeroDbResult Load(string versionDir, string envir)
        {
            HeroDbResult res = new HeroDbResult();
            res.Path = Find(versionDir, envir);
            if (string.IsNullOrEmpty(res.Path))
            {
                res.Found = false;
                res.Error = "未找到版本目录下的 " + RelativePath + "。请选择包含 Mud2 和 Mir200 的服务端根目录。";
                return res;
            }
            res.Found = true;

            // 先试 Jet 4.0，再试 32 位 ACE；正常 GOM 机器用 Jet 就能读取。
            string[] providers = new string[] {
                "Microsoft.Jet.OLEDB.4.0",
                "Microsoft.ACE.OLEDB.12.0",
                "Microsoft.ACE.OLEDB.16.0"
            };
            StringBuilder errors = new StringBuilder();
            foreach (string provider in providers)
            {
                try
                {
                    List<DbItem> dbItems;
                    List<string> skills;
                    ReadWithProvider(res.Path, provider, out dbItems, out skills);
                    res.DbItems = dbItems;
                    res.Items = new List<string>();
                    res.ItemStdModes = new List<int>();
                    foreach (DbItem it in dbItems)
                    {
                        res.Items.Add(it.Name);
                        res.ItemStdModes.Add(it.StdMode);
                    }
                    res.Skills = skills;
                    res.Ok = true;
                    res.Error = null;
                    return res;
                }
                catch (Exception ex)
                {
                    errors.AppendLine(provider + ": " + Flatten(ex));
                }
            }

            res.Ok = false;
            res.Error = "读取 " + RelativePath + " 失败。\n\n" + errors.ToString().Trim() +
                "\n\n请确认：\r\n" +
                "1. 这个 HeroDB.MDB 是正常的 GOM 数据库，并且没有被其它程序独占；\r\n" +
                "2. 电脑装有 32 位 Microsoft Jet 4.0 或 Access Database Engine（安装 Office/Access 时通常会带）；\r\n" +
                "3. 读取只使用只读方式，不会修改数据库。\r\n";
            return res;
        }

        private static void ReadWithProvider(string path, string provider, out List<DbItem> items, out List<string> skills)
        {
            string connStr = "Provider=" + provider + ";Data Source=\"" + path.Replace("\"", "\"\"") + "\";Mode=Read;";
            using (OleDbConnection conn = new OleDbConnection(connStr))
            {
                conn.Open();
                string itemTable = FindTable(conn, new string[] { "StdItems", "StdItemsDB" });
                if (itemTable == null) throw new Exception("数据库里找不到物品表 StdItems。");
                string skillTable = FindTable(conn, new string[] { "Magic", "Magics" });
                if (skillTable == null) throw new Exception("数据库里找不到技能表 Magic。");

                string itemName = FindColumn(conn, itemTable, new string[] { "Name", "ItemName" });
                if (itemName == null) throw new Exception("物品表 StdItems 里找不到 Name 字段。");
                // StdMode 用来做分类筛选；个别特殊数据库没有这个字段时仍然能读物品，只是无法按类别筛。
                string itemMode = FindColumn(conn, itemTable, new string[] { "StdMode", "STDMODE" });
                string skillName = FindColumn(conn, skillTable, new string[] { "MagName", "SkillName", "Name" });
                if (skillName == null) throw new Exception("技能表 Magic 里找不到 MagName 字段。");

                string itemOrder = FindColumn(conn, itemTable, new string[] { "Idx", "ID" });
                string skillOrder = FindColumn(conn, skillTable, new string[] { "MagID", "ID" });

                // 职业推断用的可选字段：存在才读，字段名各版本不完全一致，逐个试候选名。
                string[] extraCols = new string[] {
                    FindColumn(conn, itemTable, new string[] { "Need", "NeedType" }),
                    FindColumn(conn, itemTable, new string[] { "NeedLevel", "NeedLvl" }),
                    FindColumn(conn, itemTable, new string[] { "DC2", "MaxDC", "DC" }),
                    FindColumn(conn, itemTable, new string[] { "MC2", "MaxMC", "MC" }),
                    FindColumn(conn, itemTable, new string[] { "SC2", "MaxSC", "SC" })
                };
                ReadItems(conn, itemTable, itemName, itemMode, extraCols, itemOrder, out items);
                skills = ReadNames(conn, skillTable, skillName, skillOrder);
            }
        }

        // extraCols 依次是 Need、NeedLevel、DC、MC、SC 的实际字段名，读不到的为 null。
        private static void ReadItems(OleDbConnection conn, string table, string nameColumn, string modeColumn,
            string[] extraCols, string orderBy, out List<DbItem> items)
        {
            items = new List<DbItem>();
            List<string> cols = new List<string>();
            cols.Add(nameColumn);
            cols.Add(modeColumn);
            for (int i = 0; i < extraCols.Length; i++) cols.Add(extraCols[i]);
            StringBuilder select = new StringBuilder();
            for (int i = 0; i < cols.Count; i++)
            {
                if (i > 0) select.Append(", ");
                // 字段不存在时用名字段占位保持列序号固定，读取时按 cols[i]==null 跳过。
                select.Append(cols[i] == null ? Quote(nameColumn) : Quote(cols[i]));
            }
            HashSet<string> seen = new HashSet<string>(StringComparer.Ordinal);
            string sql = "SELECT " + select.ToString() + " FROM " + Quote(table);
            if (!string.IsNullOrEmpty(orderBy)) sql += " ORDER BY " + Quote(orderBy);
            using (OleDbCommand cmd = new OleDbCommand(sql, conn))
            using (OleDbDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    if (reader.IsDBNull(0)) continue;
                    string name = Convert.ToString(reader.GetValue(0));
                    if (name == null) continue;
                    name = name.Trim();
                    if (name.Length == 0) continue;
                    // 物品库里常用「======材料武器======」这类记录做分段标题，
                    // 不是可装备物品，过滤掉，免得筛选后干扰选择。
                    if (name.IndexOf("====", StringComparison.Ordinal) >= 0) continue;
                    if (!seen.Add(name)) continue;
                    DbItem item = new DbItem();
                    item.Name = name;
                    item.StdMode = cols[1] == null ? -1 : ReadInt(reader, 1);
                    item.Need = cols[2] == null ? -1 : ReadInt(reader, 2);
                    item.NeedLevel = cols[3] == null ? -1 : ReadInt(reader, 3);
                    item.Dc = cols[4] == null ? -1 : ReadInt(reader, 4);
                    item.Mc = cols[5] == null ? -1 : ReadInt(reader, 5);
                    item.Sc = cols[6] == null ? -1 : ReadInt(reader, 6);
                    items.Add(item);
                }
            }
        }

        private static int ReadInt(OleDbDataReader reader, int index)
        {
            if (index >= reader.FieldCount || reader.IsDBNull(index)) return -1;
            return SafeInt(reader.GetValue(index));
        }

        private static List<string> ReadNames(OleDbConnection conn, string table, string column, string orderBy)
        {
            List<string> list = new List<string>();
            HashSet<string> seen = new HashSet<string>(StringComparer.Ordinal);
            string sql = "SELECT " + Quote(column) + " FROM " + Quote(table);
            if (!string.IsNullOrEmpty(orderBy)) sql += " ORDER BY " + Quote(orderBy);
            using (OleDbCommand cmd = new OleDbCommand(sql, conn))
            using (OleDbDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    if (reader.IsDBNull(0)) continue;
                    string name = Convert.ToString(reader.GetValue(0));
                    if (name == null) continue;
                    name = name.Trim();
                    if (name.Length == 0) continue;
                    if (name.IndexOf("====", StringComparison.Ordinal) >= 0) continue;
                    if (seen.Add(name)) list.Add(name);
                }
            }
            return list;
        }

        private static string FindTable(OleDbConnection conn, string[] candidates)
        {
            DataTable tables = conn.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[] { null, null, null, "TABLE" });
            foreach (string cand in candidates)
            {
                foreach (DataRow row in tables.Rows)
                {
                    string name = Convert.ToString(row["TABLE_NAME"]).Trim();
                    if (name.Equals(cand, StringComparison.OrdinalIgnoreCase)) return name;
                }
            }
            return null;
        }

        private static string FindColumn(OleDbConnection conn, string table, string[] candidates)
        {
            DataTable cols = conn.GetOleDbSchemaTable(OleDbSchemaGuid.Columns, new object[] { null, null, table, null });
            foreach (string cand in candidates)
            {
                foreach (DataRow row in cols.Rows)
                {
                    string name = Convert.ToString(row["COLUMN_NAME"]).Trim();
                    if (name.Equals(cand, StringComparison.OrdinalIgnoreCase)) return name;
                }
            }
            return null;
        }

        private static string Quote(string name)
        {
            return "[" + name.Replace("]", "]]") + "]";
        }

        private static string Flatten(Exception ex)
        {
            StringBuilder sb = new StringBuilder();
            Exception e = ex;
            while (e != null)
            {
                if (sb.Length > 0) sb.Append(" -> ");
                sb.Append(e.Message);
                e = e.InnerException;
            }
            return sb.ToString();
        }

        private static int SafeInt(object value)
        {
            try
            {
                // 浮点存的 StdMode 不能四舍五入（5.6 不能变 6），截断并做范围检查。
                double d = Convert.ToDouble(value);
                if (d > 1000000 || d < -1000000) return -1;
                return (int)Math.Truncate(d);
            }
            catch { return -1; }
        }
    }
}
