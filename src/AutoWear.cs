using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace FakeConsole
{
    [Serializable]
    public class WearItemSetting
    {
        public string Name { get; set; }
        public string Slot { get; set; }
        // 按数据库字段推断的职业：0 战士、1 法师、2 道士、-1 未能推断。
        // 只在自动生成默认名单时用；用户勾选保存后以勾选为准。
        public int GuessJob { get; set; }
        public WearItemSetting() { GuessJob = -1; }
    }

    [Serializable]
    public class JobWearSetting
    {
        public string Job { get; set; }
        public List<WearItemSetting> Items { get; set; }
    }

    /// <summary>
    /// 自动换装的佩戴名单。按 StdMode 分部位，再按 Need/DC/MC/SC 推断职业倾向
    /// 生成默认勾选（见 InferJob）；推断不出的装备三职业都勾选并计数提示，
    /// 最终以用户在自动换装列表里的勾选为准。
    /// </summary>
    public static class AutoWear
    {
        public static readonly string[] SlotNames = new string[] {
            "武器", "男衣服", "女衣服", "斗笠", "头盔", "项链", "勋章", "手镯",
            "戒指", "腰带", "靴子", "宝石", "护符", "马牌", "军鼓", "盾牌"
        };

        // 对应 AppSettings.SlotNames 中的分类索引。
        private static readonly string[] CategoryKeyNames = new string[] {
            "武器", "男衣服", "女衣服", "斗笠", "头盔", "项链", "勋章", "左手镯",
            "左戒指", "腰带", "靴子", "宝石", "护符", "马牌", "军鼓", "盾牌"
        };

        // 对应脚本里“假人穿戴\穿戴列表\*.txt”的文件名（不含 .txt）。
        private static readonly string[] SlotFileNames = new string[] {
            "武器", "盔甲", "盔甲女", "斗笠", "头盔", "项链", "勋章", "手镯",
            "戒指", "腰带", "靴子", "宝石", "毒符", "马牌", "军鼓", "盾牌"
        };

        public static string SlotForStdMode(int stdMode)
        {
            for (int i = 0; i < SlotNames.Length; i++)
            {
                int category = AppSettings.SlotIndex(CategoryKeyNames[i]);
                if (category >= 0 && ItemCategory.Match(category, stdMode)) return SlotNames[i];
            }
            return null;
        }

        public static bool TryReadDatabase(string versionDir, out List<WearItemSetting> items, out string error)
        {
            int unknown;
            return TryReadDatabase(versionDir, out items, out error, out unknown);
        }

        // unknownCount：未能推断职业的装备数（衣服不计，衣服默认三职业都保留）。
        public static bool TryReadDatabase(string versionDir, out List<WearItemSetting> items, out string error, out int unknownCount)
        {
            items = new List<WearItemSetting>();
            error = "";
            unknownCount = 0;
            if (string.IsNullOrEmpty(versionDir))
            {
                error = "还没有选择版本目录。";
                return false;
            }
            string env = Installer.ResolveEnvir(versionDir);
            HeroDbResult db = HeroDbReader.Load(versionDir, env);
            if (db == null || !db.Found || !db.Ok)
            {
                error = db == null ? "HeroDB.MDB 读取失败。" : (db.Error ?? "HeroDB.MDB 读取失败。");
                return false;
            }

            HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            List<WearItemSetting> raw = new List<WearItemSetting>();
            for (int i = 0; i < db.DbItems.Count; i++)
            {
                DbItem dbItem = db.DbItems[i];
                string slot = SlotForStdMode(dbItem.StdMode);
                if (slot == null) continue;
                string name = (dbItem.Name ?? "").Trim();
                if (name.Length == 0 || !seen.Add(name)) continue;
                WearItemSetting item = new WearItemSetting();
                item.Name = name;
                item.Slot = slot;
                item.GuessJob = InferJob(dbItem);
                if (item.GuessJob < 0 && slot != "男衣服" && slot != "女衣服") unknownCount++;
                raw.Add(item);
            }

            // 按部位归类，部位内保持数据库原顺序。
            for (int s = 0; s < SlotNames.Length; s++)
            {
                for (int i = 0; i < raw.Count; i++)
                    if (raw[i].Slot == SlotNames[s]) items.Add(raw[i]);
            }
            return true;
        }

        /// <summary>
        /// 按数据库字段推断装备的职业倾向，返回 0 战士、1 法师、2 道士、-1 未能推断。
        /// 常见 GOM StdItems 约定：Need=0 按等级需求，1 按攻击(DC)，2 按魔法(MC)，3 按道术(SC)；
        /// 其它 Need 值（转生、声望等）不带职业信号。没有 Need 信号时看 DC/MC/SC 上限
        /// 哪个明显占优；三项接近或全为 0 时不硬猜，返回 -1，默认三职业都勾选并提示用户检查。
        /// 注意：个别版本的 Need 约定可能不同，推断结果只是默认勾选，用户可改。
        /// </summary>
        public static int InferJob(DbItem item)
        {
            if (item == null) return -1;
            if (item.Need == 1) return 0;
            if (item.Need == 2) return 1;
            if (item.Need == 3) return 2;
            int[] attrs = new int[] { Math.Max(0, item.Dc), Math.Max(0, item.Mc), Math.Max(0, item.Sc) };
            int best = -1;
            int bestVal = 0;
            int secondVal = 0;
            for (int i = 0; i < 3; i++)
            {
                if (attrs[i] > bestVal) { secondVal = bestVal; bestVal = attrs[i]; best = i; }
                else if (attrs[i] > secondVal) { secondVal = attrs[i]; }
            }
            if (best < 0 || bestVal <= 0) return -1;
            // 明显占优才算数：最高项至少比第二项高一半（第二项为 0 时直接成立）。
            if (secondVal > 0 && bestVal * 2 < secondVal * 3) return -1;
            return best;
        }

        /// <summary>
        /// 按推断结果生成三职业默认名单，不再三职业全选：
        /// 推断出职业的只进该职业；未能推断的进三职业（靠 unknownCount 提示用户检查）；
        /// 男/女衣服两个部位三职业都保留——性别由穿戴脚本按假人性别处理，
        /// 按职业砍衣服反而会让某个职业的假人没衣服穿，取舍见改动说明。
        /// </summary>
        public static List<JobWearSetting> CreateDefault(List<WearItemSetting> candidates)
        {
            List<JobWearSetting> jobs = new List<JobWearSetting>();
            for (int j = 0; j < AppSettings.JobNames.Length; j++)
            {
                JobWearSetting job = new JobWearSetting();
                job.Job = AppSettings.JobNames[j];
                job.Items = new List<WearItemSetting>();
                if (candidates != null)
                {
                    for (int i = 0; i < candidates.Count; i++)
                    {
                        WearItemSetting cand = candidates[i];
                        if (cand == null) continue;
                        bool isClothes = cand.Slot == "男衣服" || cand.Slot == "女衣服";
                        if (!isClothes && cand.GuessJob >= 0 && cand.GuessJob != j) continue;
                        WearItemSetting copy = new WearItemSetting();
                        copy.Name = cand.Name;
                        copy.Slot = cand.Slot;
                        copy.GuessJob = cand.GuessJob;
                        job.Items.Add(copy);
                    }
                }
                jobs.Add(job);
            }
            return jobs;
        }

        public static List<JobWearSetting> CloneJobs(List<JobWearSetting> source)
        {
            List<JobWearSetting> result = new List<JobWearSetting>();
            if (source == null) return result;
            foreach (JobWearSetting job in source)
            {
                if (job == null) continue;
                JobWearSetting copy = new JobWearSetting();
                copy.Job = job.Job;
                copy.Items = new List<WearItemSetting>();
                if (job.Items != null)
                {
                    foreach (WearItemSetting item in job.Items)
                    {
                        if (item == null) continue;
                        WearItemSetting ci = new WearItemSetting();
                        ci.Name = item.Name;
                        ci.Slot = item.Slot;
                        ci.GuessJob = item.GuessJob;
                        copy.Items.Add(ci);
                    }
                }
                result.Add(copy);
            }
            return result;
        }

        public static List<JobWearSetting> NormalizeJobs(List<JobWearSetting> source)
        {
            List<JobWearSetting> result = new List<JobWearSetting>();
            for (int j = 0; j < AppSettings.JobNames.Length; j++)
            {
                string jobName = AppSettings.JobNames[j];
                JobWearSetting target = new JobWearSetting();
                target.Job = jobName;
                target.Items = new List<WearItemSetting>();
                JobWearSetting found = null;
                if (source != null)
                {
                    foreach (JobWearSetting job in source)
                    {
                        if (job != null && string.Equals(job.Job, jobName, StringComparison.OrdinalIgnoreCase))
                        {
                            found = job;
                            break;
                        }
                    }
                }
                HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                if (found != null && found.Items != null)
                {
                    foreach (WearItemSetting item in found.Items)
                    {
                        if (item == null) continue;
                        string name = (item.Name ?? "").Trim();
                        string slot = NormalizeSlot(item.Slot);
                        if (name.Length == 0 || slot == null || !seen.Add(name)) continue;
                        WearItemSetting n = new WearItemSetting();
                        n.Name = name;
                        n.Slot = slot;
                        target.Items.Add(n);
                    }
                }
                result.Add(target);
            }
            return result;
        }

        private static string NormalizeSlot(string slot)
        {
            if (string.IsNullOrEmpty(slot)) return null;
            string value = slot.Trim();
            for (int i = 0; i < SlotNames.Length; i++)
            {
                if (string.Equals(value, SlotNames[i], StringComparison.OrdinalIgnoreCase)) return SlotNames[i];
                if (string.Equals(value, CategoryKeyNames[i], StringComparison.OrdinalIgnoreCase)) return SlotNames[i];
            }
            return null;
        }

        public static int SlotOrder(string slot)
        {
            for (int i = 0; i < SlotNames.Length; i++)
                if (string.Equals(slot, SlotNames[i], StringComparison.OrdinalIgnoreCase)) return i;
            return int.MaxValue;
        }

        public static HashSet<string> NameSet(JobWearSetting job)
        {
            HashSet<string> set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (job == null || job.Items == null) return set;
            foreach (WearItemSetting item in job.Items)
                if (item != null && !string.IsNullOrEmpty(item.Name)) set.Add(item.Name);
            return set;
        }

        public static void AddToJob(JobWearSetting job, WearItemSetting item)
        {
            if (job == null || item == null) return;
            string name = (item.Name ?? "").Trim();
            string slot = NormalizeSlot(item.Slot);
            if (name.Length == 0 || slot == null) return;
            if (job.Items == null) job.Items = new List<WearItemSetting>();
            foreach (WearItemSetting existing in job.Items)
            {
                if (existing != null && string.Equals(existing.Name, name, StringComparison.OrdinalIgnoreCase))
                {
                    existing.Slot = slot;
                    return;
                }
            }
            WearItemSetting copy = new WearItemSetting();
            copy.Name = name;
            copy.Slot = slot;
            job.Items.Add(copy);
        }

        public static void RemoveFromJob(JobWearSetting job, string name)
        {
            if (job == null || job.Items == null || string.IsNullOrEmpty(name)) return;
            for (int i = job.Items.Count - 1; i >= 0; i--)
            {
                WearItemSetting item = job.Items[i];
                if (item != null && string.Equals(item.Name, name, StringComparison.OrdinalIgnoreCase))
                    job.Items.RemoveAt(i);
            }
        }

        public static bool IsManagedFile(string relativePath)
        {
            if (string.IsNullOrEmpty(relativePath)) return false;
            string key = relativePath.Replace('/', '\\').TrimStart('\\');
            if (key.StartsWith("假人穿戴\\穿戴列表\\", StringComparison.OrdinalIgnoreCase)) return true;
            for (int j = 0; j < AppSettings.JobNames.Length; j++)
            {
                if (string.Equals(key, "假人穿戴\\" + AppSettings.JobNames[j] + "佩戴列表.txt",
                    StringComparison.OrdinalIgnoreCase)) return true;
            }
            return false;
        }

        public static bool IsWearSeriesScript(string relativePath)
        {
            if (string.IsNullOrEmpty(relativePath)) return false;
            string key = relativePath.Replace('/', '\\').TrimStart('\\');
            return key.StartsWith("假人穿戴\\穿戴", StringComparison.OrdinalIgnoreCase) &&
                   key.EndsWith("系列.txt", StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>原脚本里法师、道士的换装调用被分号注释，这里只启用这两类调用。</summary>
        public static string EnableAllJobBranches(string content)
        {
            if (string.IsNullOrEmpty(content)) return content;
            return Regex.Replace(content, @"^(\s*);(DELAYGOTO\s+\d+\s+@(?:法师|道士)替换[^\r\n]*)",
                "$1$2", RegexOptions.Multiline);
        }

        public static void WriteFiles(string installDir, List<JobWearSetting> jobs)
        {
            List<JobWearSetting> normalized = NormalizeJobs(jobs);
            string wearRoot = Path.Combine(installDir, "假人穿戴");
            string slotRoot = Path.Combine(wearRoot, "穿戴列表");
            Directory.CreateDirectory(slotRoot);

            // 第一层：每个部位所有职业允许名字的并集。
            for (int s = 0; s < SlotNames.Length; s++)
            {
                HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                List<string> names = new List<string>();
                for (int j = 0; j < normalized.Count; j++)
                {
                    foreach (WearItemSetting item in normalized[j].Items)
                    {
                        if (item == null || !string.Equals(item.Slot, SlotNames[s], StringComparison.OrdinalIgnoreCase)) continue;
                        if (seen.Add(item.Name)) names.Add(item.Name);
                    }
                }
                WriteList(Path.Combine(slotRoot, SlotFileNames[s] + ".txt"), names);
            }

            // 第二层：每个职业自己的佩戴名单。
            for (int j = 0; j < normalized.Count; j++)
            {
                HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                List<string> names = new List<string>();
                for (int s = 0; s < SlotNames.Length; s++)
                {
                    foreach (WearItemSetting item in normalized[j].Items)
                    {
                        if (item == null || !string.Equals(item.Slot, SlotNames[s], StringComparison.OrdinalIgnoreCase)) continue;
                        if (seen.Add(item.Name)) names.Add(item.Name);
                    }
                }
                WriteList(Path.Combine(wearRoot, normalized[j].Job + "佩戴列表.txt"), names);
            }
        }

        private static void WriteList(string path, List<string> names)
        {
            StringBuilder sb = new StringBuilder();
            foreach (string name in names)
            {
                if (string.IsNullOrEmpty(name)) continue;
                sb.Append(name).Append("\r\n");
            }
            // 与脚本文件同一套严格 GBK + 原子写：名单里有 GBK 装不下的字时报错，不静默写成 ?。
            Installer.WriteGbk(path, sb.ToString());
        }
    }
}
