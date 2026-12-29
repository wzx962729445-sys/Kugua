using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Xml.Serialization;

namespace FakeConsole
{
    [Serializable]
    public class EquipSetting
    {
        public string Slot { get; set; }
        public string Item { get; set; }
    }

    [Serializable]
    public class MapSetting
    {
        public string Map { get; set; }
        public int MinLevel { get; set; }
        public int MaxDummies { get; set; }
        public int MinMonsters { get; set; }
        public bool Enabled { get; set; }
    }

    [Serializable]
    public class JobSetting
    {
        public string Name { get; set; }
        public List<EquipSetting> Equip { get; set; }
        public List<string> Skills { get; set; }
    }

    [Serializable]
    public class AppSettings
    {
        public string AppVersion = "1";
        public string VersionPath = "";
        public bool LoginEnabled = true;
        public string SpawnMap = "3";
        public int SpawnX1 = 324, SpawnX2 = 340, SpawnY1 = 323, SpawnY2 = 339;
        public string CityMap = "3";
        public int CityX1 = 324, CityX2 = 340, CityY1 = 323, CityY2 = 339;
        public int Count = 30, SpawnInterval = 3, StartLevel = 50, StartRebirth = 0, MapChance = 10;
        public int RunMin = 10000, RunMax = 50000, MapMin = 100000, MapMax = 300000, ClearBag = 10;
        public bool GenderMale = true, GenderFemale = false;
        public bool JobWarrior = true, JobWizard = false, JobTaoist = false;
        public List<JobSetting> Jobs = new List<JobSetting>();
        public bool WelfareEnabled = true;
        public string WelfareText = "【假人】<$USERNAME>领取了在线福利！";
        public bool RandomMove = true, AutoRevive = false, MapGrind = true;
        public List<MapSetting> Maps = new List<MapSetting>();
        public bool AutoRecycle = true, AutoEquip = true, AutoRecharge = false, RandomChat = false;
        // 回收定时器编号：由用户自己填写（1~255），默认 240。
        public int RecycleTimerId = 240;
        // 个人标识编号：由用户自己填写（1~1024），默认沿用原脚本的 555。
        public int PersonalFlagId = 555;
        // 假人充值脚本用的个人标识编号（1~1024），v1.8 以前写死 [37]，v1.9 起可改。
        // 旧版 XML 没有这个字段时，字段初始值 37 会保留，行为与旧版一致。
        public int RechargeFlag = 37;
        // 假人充值脚本用的全局变量编号（G 后面的数字，0~999），v1.8 以前写死 G259。
        public int RechargeGlobalVar = 259;
        // 自动换装的佩戴名单。未配置时安装会自动读取 HeroDB；配置后以用户勾选为准。
        public bool AutoWearConfigured = false;
        public List<JobWearSetting> AutoWearJobs = new List<JobWearSetting>();
        public string ChatText = "";
        public List<string> ManualItems = new List<string>();
        public List<string> ManualSkills = new List<string>();

        public static readonly string[] SlotNames = new string[] {
            "武器","男衣服","女衣服","斗笠","头盔","项链","勋章","左手镯","右手镯",
            "左戒指","右戒指","腰带","靴子","宝石","护符","马牌","军鼓","盾牌"
        };

        public static readonly string[] JobNames = new string[] { "战士", "法师", "道士" };

        public static int SlotIndex(string slot)
        {
            for (int i = 0; i < SlotNames.Length; i++)
                if (SlotNames[i] == slot) return i;
            return -1;
        }

        public static int TakeOnIndex(string slot)
        {
            switch (slot)
            {
                case "武器": return 1;
                case "男衣服": return 0;
                case "女衣服": return 0;
                case "斗笠": return 13;
                case "头盔": return 4;
                case "项链": return 3;
                case "勋章": return 2;
                case "左手镯": return 5;
                case "右手镯": return 6;
                case "左戒指": return 7;
                case "右戒指": return 8;
                case "腰带": return 10;
                case "靴子": return 11;
                case "宝石": return 12;
                case "护符": return 9;
                case "马牌": return 15;
                case "军鼓": return 14;
                case "盾牌": return 16;
            }
            return -1;
        }

        public static AppSettings CreateDefault()
        {
            AppSettings s = new AppSettings();
            s.WelfareText = "【假人】<$USERNAME>领取了在线福利！";
            s.ChatText = string.Join("\r\n", Embedded.DefaultChat);
            for (int j = 0; j < JobNames.Length; j++)
            {
                JobSetting js = new JobSetting();
                js.Name = JobNames[j];
                js.Equip = new List<EquipSetting>();
                for (int i = 0; i < SlotNames.Length; i++)
                {
                    EquipSetting e = new EquipSetting();
                    e.Slot = SlotNames[i];
                    e.Item = "";
                    js.Equip.Add(e);
                }
                js.Skills = new List<string>();
                s.Jobs.Add(js);
            }
            // 默认：战士初始装备（可在界面改成自己版本的装备）
            SetEquip(s, 0, "武器", "木剑");
            SetEquip(s, 0, "男衣服", "布衣(男)");
            AddDefaultSkills(s, 0, new string[] { "基本剑术","攻杀剑术","刺杀剑术","半月弯刀","野蛮冲撞","烈火剑法" });
            AddDefaultSkills(s, 1, new string[] { "大火球","地狱火","雷电术","抗拒火环","疾光电影","诱惑之光","瞬息移动","火墙","地狱雷光","魔法盾","圣言术","冰咆哮" });
            AddDefaultSkills(s, 2, new string[] { "治愈术","精神力战法","施毒术","灵魂火符","幽灵盾","神圣战甲术","隐身术","集体隐身术","心灵启示","困魔咒","群体治愈术","召唤神兽" });

            string[] maps = new string[] { "FMDT","CY1","CY2","CY3","SM1","SM2","SM3","SM4" };
            int[] lv = new int[] { 0,0,0,0,38,39,41,43 };
            for (int i = 0; i < maps.Length; i++)
            {
                MapSetting m = new MapSetting();
                m.Map = maps[i]; m.MinLevel = lv[i]; m.MaxDummies = 2; m.MinMonsters = 10; m.Enabled = true;
                s.Maps.Add(m);
            }
            return s;
        }

        public static void SetEquip(AppSettings s, int job, string slot, string item)
        {
            if (job < 0 || job >= s.Jobs.Count) return;
            foreach (EquipSetting e in s.Jobs[job].Equip)
                if (e.Slot == slot) { e.Item = item; return; }
        }

        public static void AddDefaultSkills(AppSettings s, int job, string[] skills)
        {
            if (job < 0 || job >= s.Jobs.Count) return;
            foreach (string sk in skills) s.Jobs[job].Skills.Add(sk);
        }

        public static string GetEquip(AppSettings s, int job, string slot)
        {
            if (job < 0 || job >= s.Jobs.Count) return "";
            foreach (EquipSetting e in s.Jobs[job].Equip)
                if (e.Slot == slot) return e.Item ?? "";
            return "";
        }

        public static string ConfigPath
        {
            get
            {
                string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "FakeConsole");
                Directory.CreateDirectory(dir);
                return Path.Combine(dir, "settings.xml");
            }
        }

        /// <summary>
        /// 保存设置 XML。先写同目录临时文件，写完再原子替换，避免中途崩溃留下半个文件。
        /// 失败返回 false 并给出原因，调用方必须处理，不能再静默吞掉。
        /// </summary>
        public static bool SaveXml(AppSettings s, string path)
        {
            string error;
            return SaveXml(s, path, out error);
        }

        public static bool SaveXml(AppSettings s, string path, out string error)
        {
            error = null;
            string tmp = path + ".tmp";
            try
            {
                string dir = Path.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
                XmlSerializer xs = new XmlSerializer(typeof(AppSettings));
                using (FileStream fs = new FileStream(tmp, FileMode.Create, FileAccess.Write))
                {
                    xs.Serialize(fs, s);
                }
                if (File.Exists(path)) File.Replace(tmp, path, null);
                else File.Move(tmp, path);
                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                try { if (File.Exists(tmp)) File.Delete(tmp); } catch { }
                return false;
            }
        }

        public static AppSettings LoadXml(string path)
        {
            try
            {
                if (!File.Exists(path)) return null;
                XmlSerializer xs = new XmlSerializer(typeof(AppSettings));
                using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read))
                {
                    AppSettings s = (AppSettings)xs.Deserialize(fs);
                    Normalize(s);
                    // 兼容测试版/旧存的 0：新版本的编号由用户填写，读到 0 时回到默认 240。
                    if (s.RecycleTimerId <= 0) s.RecycleTimerId = 240;
                    return s;
                }
            }
            catch { return null; }
        }

        public static void Normalize(AppSettings s)
        {
            if (s == null) return;
            if (s.Jobs == null) s.Jobs = new List<JobSetting>();
            while (s.Jobs.Count < 3)
            {
                JobSetting js = new JobSetting();
                js.Name = JobNames[s.Jobs.Count];
                js.Equip = new List<EquipSetting>();
                for (int i = 0; i < SlotNames.Length; i++)
                {
                    EquipSetting e = new EquipSetting();
                    e.Slot = SlotNames[i]; e.Item = "";
                    js.Equip.Add(e);
                }
                js.Skills = new List<string>();
                s.Jobs.Add(js);
            }
            for (int j = 0; j < 3; j++)
            {
                if (s.Jobs[j].Equip == null) s.Jobs[j].Equip = new List<EquipSetting>();
                if (s.Jobs[j].Skills == null) s.Jobs[j].Skills = new List<string>();
                foreach (string slot in SlotNames)
                {
                    bool found = false;
                    foreach (EquipSetting e in s.Jobs[j].Equip) if (e.Slot == slot) { found = true; break; }
                    if (!found) { EquipSetting e = new EquipSetting(); e.Slot = slot; e.Item = ""; s.Jobs[j].Equip.Add(e); }
                }
            }
            // v1.9 新增编号：旧 XML 缺字段时初始值已是 37/259，这里只兜底异常值。
            if (s.RechargeFlag <= 0) s.RechargeFlag = 37;
            if (s.RechargeGlobalVar < 0) s.RechargeGlobalVar = 259;
            if (s.Maps == null) s.Maps = new List<MapSetting>();
            if (s.ManualItems == null) s.ManualItems = new List<string>();
            if (s.ManualSkills == null) s.ManualSkills = new List<string>();
            s.AutoWearJobs = AutoWear.NormalizeJobs(s.AutoWearJobs);
            // XML 解析会把换行统一成 \n；WinForms 的多行文本框和 GOM 脚本需要 \r\n。
            s.ChatText = NormalizeNewlines(s.ChatText);
            s.WelfareText = NormalizeNewlines(s.WelfareText);
        }

        private static string NormalizeNewlines(string value)
        {
            if (string.IsNullOrEmpty(value)) return value ?? "";
            return value.Replace("\r\n", "\n").Replace('\r', '\n').Replace("\n", "\r\n");
        }
    }
}
