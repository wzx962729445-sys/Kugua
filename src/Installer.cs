using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace FakeConsole
{
    public class InstallResult
    {
        public string Envir;
        public string InstallDir;
        public int TimerId;
        public int PersonalFlagId;
        public string AutoWearInfo;
        public string BackupDir;
        public string Message;
    }

    public static class Installer
    {
        public const string BEGIN = ";===== 假人控制台 BEGIN =====";
        public const string END = ";===== 假人控制台 END =====";
        public const string FolderName = "假人控制台";
        public const string RobotLabel = "假人控制台_触发";

        public static string ResolveEnvir(string versionDir)
        {
            if (string.IsNullOrEmpty(versionDir)) return null;
            string p = versionDir.Trim().TrimEnd('\\');
            if (!Directory.Exists(p)) return null;
            string[] cands = new string[] {
                p,
                Path.Combine(p, "Envir"),
                Path.Combine(p, "Mir200", "Envir"),
                Path.Combine(p, "Mir200"),
                Path.Combine(p, "MirServer", "Mir200", "Envir")
            };
            foreach (string c in cands)
            {
                if (LooksLikeEnvir(c)) return c;
            }
            // 最多向下找 2 层
            try
            {
                foreach (string d in Directory.GetDirectories(p))
                {
                    if (LooksLikeEnvir(d)) return d;
                    foreach (string d2 in Directory.GetDirectories(d))
                    {
                        if (LooksLikeEnvir(d2)) return d2;
                    }
                }
            }
            catch { }
            return null;
        }

        private static bool LooksLikeEnvir(string dir)
        {
            if (!Directory.Exists(dir)) return false;
            if (Directory.Exists(Path.Combine(dir, "QuestDiary"))) return true;
            if (File.Exists(Path.Combine(dir, "QManage.txt"))) return true;
            if (File.Exists(Path.Combine(dir, "MapQuest_def", "QManage.txt"))) return true;
            if (File.Exists(Path.Combine(dir, "Market_Def", "QFunction-0.txt"))) return true;
            return false;
        }

        /// <summary>
        /// GOM 常见两种布局：
        ///   MapQuest_def\QManage.txt（正式 GOM 布局）或 Envir\QManage.txt（部分版本/整合包）。
        /// 如果两个位置都有，优先真正生效的 MapQuest_def。
        /// 如果都不存在、但存在 MapQuest_def 目录，则写进 MapQuest_def。
        /// </summary>
        public static string GetQManagePath(string envir)
        {
            string mapQuest = Path.Combine(envir, "MapQuest_def", "QManage.txt");
            string root = Path.Combine(envir, "QManage.txt");
            if (File.Exists(mapQuest)) return mapQuest;
            if (File.Exists(root)) return root;
            if (Directory.Exists(Path.Combine(envir, "MapQuest_def"))) return mapQuest;
            return root;
        }

        /// <summary>
        /// GOM 常见的拾取/触发脚本路径：Market_Def\QFunction-0.txt，也有版本放在 Envir 根目录。
        /// 如果都不存在，按现有目录选择创建位置。
        /// </summary>
        public static string GetQFunctionPath(string envir)
        {
            string market = Path.Combine(envir, "Market_Def", "QFunction-0.txt");
            string mapQuest = Path.Combine(envir, "MapQuest_def", "QFunction-0.txt");
            string root = Path.Combine(envir, "QFunction-0.txt");
            if (File.Exists(market)) return market;
            if (File.Exists(mapQuest)) return mapQuest;
            if (File.Exists(root)) return root;
            if (Directory.Exists(Path.Combine(envir, "Market_Def"))) return market;
            if (Directory.Exists(Path.Combine(envir, "MapQuest_def"))) return mapQuest;
            return root;
        }

        /// <summary>文件相对 Envir 的路径，用于备份目录还原。</summary>
        public static string RelativeToEnvir(string envir, string file)
        {
            string root = Path.GetFullPath(envir).TrimEnd('\\', '/') + Path.DirectorySeparatorChar;
            string full = Path.GetFullPath(file);
            if (full.StartsWith(root, StringComparison.OrdinalIgnoreCase))
                return full.Substring(root.Length);
            return Path.GetFileName(file);
        }

        public static string InstallDir(string envir)
        {
            return Path.Combine(envir, "QuestDiary", FolderName);
        }

        public static bool IsInstalled(string envir)
        {
            if (string.IsNullOrEmpty(envir)) return false;
            return Directory.Exists(InstallDir(envir));
        }

        /// <summary>检测目标版本里已有的其它假人系统，避免两套假人同时运行。</summary>
        public static bool HasLegacyDummy(string envir)
        {
            if (string.IsNullOrEmpty(envir)) return false;
            try
            {
                string quest = Path.Combine(envir, "QuestDiary");
                if (Directory.Exists(quest))
                {
                    foreach (string dir in Directory.GetDirectories(quest))
                    {
                        string name = Path.GetFileName(dir);
                        if (name.IndexOf("假人", StringComparison.Ordinal) >= 0 &&
                            !name.Equals(FolderName, StringComparison.OrdinalIgnoreCase))
                            return true;
                    }
                }
                string qm = GetQManagePath(envir);
                if (File.Exists(qm))
                {
                    string text = Normalize(ReadText(qm));
                    foreach (Match m in Regex.Matches(text, @"(?i)#CALL\s*\[\\?([^\]]*假人[^\]]*)\]"))
                    {
                        if (m.Groups[1].Value.IndexOf(FolderName, StringComparison.OrdinalIgnoreCase) < 0) return true;
                    }
                }
                string ar = Path.Combine(envir, "Robot_def", "AutoRunRobot.txt");
                if (File.Exists(ar))
                {
                    foreach (string line in Normalize(ReadText(ar)).Split('\n'))
                    {
                        string t = line.Trim();
                        if (t.StartsWith(";") || t.Length == 0) continue;
                        if (t.IndexOf(RobotLabel, StringComparison.OrdinalIgnoreCase) >= 0) continue;
                        if (Regex.IsMatch(t, @"@[^\s]*假人")) return true;
                    }
                }
            }
            catch { }
            return false;
        }

        public static string GetInstallTime(string envir)
        {
            try
            {
                string f = Path.Combine(InstallDir(envir), "安装标记.txt");
                if (File.Exists(f)) return ReadText(f).Replace("\r", "").Replace("\n", " ").Trim();
            }
            catch { }
            return "";
        }

        // 严格 GBK：解码/编码遇到装不下的字节或字符直接抛错，绝不静默写成 ? 或乱码。
        private static Encoding StrictGbk()
        {
            return Encoding.GetEncoding(936, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback);
        }

        /// <summary>
        /// 读脚本文件并探测编码：UTF-8/UTF-16 BOM 直接认；无 BOM 时先做 UTF-8 合法性校验，
        /// 合法且含非 ASCII 按 UTF-8 解码，否则按严格 GBK 解码。两种都解不了就抛错，
        /// 宁可中止安装，也不能把原文件解成乱码再写回去。
        /// 注意：写回时统一转 GBK（引擎要求），UTF-8 原文件会被转码但内容不丢。
        /// </summary>
        private static string ReadText(string path)
        {
            byte[] b = File.ReadAllBytes(path);
            if (b.Length >= 3 && b[0] == 0xEF && b[1] == 0xBB && b[2] == 0xBF)
                return Encoding.UTF8.GetString(b, 3, b.Length - 3);
            if (b.Length >= 2 && b[0] == 0xFF && b[1] == 0xFE)
                return Encoding.Unicode.GetString(b, 2, b.Length - 2);
            if (b.Length >= 2 && b[0] == 0xFE && b[1] == 0xFF)
                return Encoding.BigEndianUnicode.GetString(b, 2, b.Length - 2);
            bool hasNonAscii = false;
            for (int i = 0; i < b.Length; i++) if (b[i] >= 0x80) { hasNonAscii = true; break; }
            if (hasNonAscii && IsValidUtf8(b))
            {
                try { return new UTF8Encoding(false, true).GetString(b); }
                catch { /* 落到下面按 GBK 试 */ }
            }
            try
            {
                return StrictGbk().GetString(b);
            }
            catch (DecoderFallbackException)
            {
                throw new Exception("文件编码无法识别：" + path +
                    "\n它既不是合法的 UTF-8，也不是 GBK。请先用记事本/编辑器把它另存为 GBK（ANSI）或 UTF-8，再重新安装。本工具没有改动这个文件。");
            }
        }

        // UTF-8 合法性校验（含过长编码和代理区检查），纯 ASCII 返回 true。
        private static bool IsValidUtf8(byte[] b)
        {
            int i = 0;
            while (i < b.Length)
            {
                byte c = b[i];
                if (c < 0x80) { i++; continue; }
                int extra;
                int code;
                if ((c & 0xE0) == 0xC0) { extra = 1; code = c & 0x1F; if (code < 2) return false; }
                else if ((c & 0xF0) == 0xE0) { extra = 2; code = c & 0x0F; }
                else if ((c & 0xF8) == 0xF0) { extra = 3; code = c & 0x07; if (code > 4) return false; }
                else return false;
                if (i + extra >= b.Length) return false;
                for (int k = 1; k <= extra; k++)
                {
                    byte cc = b[i + k];
                    if ((cc & 0xC0) != 0x80) return false;
                    code = (code << 6) | (cc & 0x3F);
                }
                if (extra == 2 && code < 0x800) return false;
                if (extra == 3 && code < 0x10000) return false;
                if (code > 0x10FFFF || (code >= 0xD800 && code <= 0xDFFF)) return false;
                i += extra + 1;
            }
            return true;
        }

        private static string Normalize(string t)
        {
            if (t == null) return "";
            t = Regex.Replace(t, "\r+\n", "\n");
            t = t.Replace("\r", "\n");
            return t;
        }

        private static string ToCrlf(string t)
        {
            return Normalize(t).Replace("\n", "\r\n");
        }

        /// <summary>
        /// 原子写文件：先写同目录 .tmp，写完再替换目标。写一半崩溃/断电，
        /// 目标文件要么是旧的、要么是新的，不会留下半截文件。
        /// </summary>
        internal static void WriteBytesAtomic(string path, byte[] bytes)
        {
            string dir = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
            string tmp = path + ".tmp";
            try
            {
                File.WriteAllBytes(tmp, bytes);
                if (File.Exists(path)) File.Replace(tmp, path, null);
                else File.Move(tmp, path);
            }
            catch
            {
                try { if (File.Exists(tmp)) File.Delete(tmp); } catch { }
                throw;
            }
        }

        /// <summary>按严格 GBK + CRLF 原子写入脚本。有 GBK 装不下的字符时抛错并指出位置。</summary>
        internal static void WriteGbk(string path, string text)
        {
            string crlf = ToCrlf(text ?? "");
            byte[] bytes;
            try
            {
                bytes = StrictGbk().GetBytes(crlf);
            }
            catch (EncoderFallbackException ex)
            {
                int line = 1;
                int idx = Math.Min(ex.Index, crlf.Length);
                for (int i = 0; i < idx; i++) if (crlf[i] == '\n') line++;
                string bad = ex.CharUnknownHigh != '\0'
                    ? new string(new char[] { ex.CharUnknownHigh, ex.CharUnknownLow })
                    : ex.CharUnknown.ToString();
                throw new Exception("写入失败：" + path + " 第 " + line + " 行有 GBK 编码装不下的字符「" + bad +
                    "」。GOM 脚本必须是 GBK，请把这个字符改成常用字后重试。");
            }
            WriteBytesAtomic(path, bytes);
        }

        // 递归复制目录（备份用）。目标已存在的文件会被覆盖。
        private static void CopyDirectory(string src, string dst)
        {
            Directory.CreateDirectory(dst);
            foreach (string file in Directory.GetFiles(src))
                File.Copy(file, Path.Combine(dst, Path.GetFileName(file)), true);
            foreach (string dir in Directory.GetDirectories(src))
                CopyDirectory(dir, Path.Combine(dst, Path.GetFileName(dir)));
        }

        private static string NewBackupDir(string backupRoot, string prefix)
        {
            string stamp = DateTime.Now.ToString("yyyyMMdd-HHmmss-fff");
            string dir = Path.Combine(backupRoot, prefix + stamp);
            int seq = 1;
            while (Directory.Exists(dir))
                dir = Path.Combine(backupRoot, prefix + stamp + "-" + (seq++).ToString());
            Directory.CreateDirectory(dir);
            return dir;
        }

        // ================= 编号冲突扫描 =================
        // 安装前扫描 QManage/QFunction/AutoRunRobot/RobotManage（已剥离本工具自己的
        // 标记块、去掉注释行）里已占用的定时器编号、个人标识 [N] 和全局变量 G编号，
        // 与用户填写的编号冲突就中止安装，避免撞号后功能静默失效或改到真人玩家状态。
        private class UsedNumbers
        {
            public HashSet<int> Timers = new HashSet<int>();
            public HashSet<int> Flags = new HashSet<int>();
            public HashSet<int> GVars = new HashSet<int>();
            public Dictionary<int, string> TimerWhere = new Dictionary<int, string>();
            public Dictionary<int, string> FlagWhere = new Dictionary<int, string>();
            public Dictionary<int, string> GVarWhere = new Dictionary<int, string>();
        }

        private static void ScanUsedNumbers(string label, string text, UsedNumbers used)
        {
            if (string.IsNullOrEmpty(text)) return;
            StringBuilder sb = new StringBuilder();
            foreach (string line in Normalize(text).Split('\n'))
            {
                if (line.TrimStart().StartsWith(";")) continue;
                sb.Append(line).Append('\n');
            }
            string body = sb.ToString();
            foreach (Match m in Regex.Matches(body, @"(?i)\[@OnTimer(\d{1,3})\]|\bSetOnTimer\s+(\d{1,3})\b|\bSetOffTimer\s+(\d{1,3})\b"))
            {
                string v = m.Groups[1].Success ? m.Groups[1].Value : (m.Groups[2].Success ? m.Groups[2].Value : m.Groups[3].Value);
                int n = int.Parse(v);
                if (used.Timers.Add(n)) used.TimerWhere[n] = label;
            }
            foreach (Match m in Regex.Matches(body, @"\[(\d{1,4})\]"))
            {
                int n = int.Parse(m.Groups[1].Value);
                if (used.Flags.Add(n)) used.FlagWhere[n] = label;
            }
            foreach (Match m in Regex.Matches(body, @"(?i)(?<![A-Za-z0-9_])G(\d{1,4})(?![0-9])"))
            {
                int n = int.Parse(m.Groups[1].Value);
                if (used.GVars.Add(n)) used.GVarWhere[n] = label;
            }
        }

        private static int SuggestFree(HashSet<int> used, int min, int max, params int[] alsoAvoid)
        {
            for (int n = min; n <= max; n++)
            {
                if (used.Contains(n)) continue;
                bool avoid = false;
                foreach (int a in alsoAvoid) if (a == n) { avoid = true; break; }
                if (!avoid) return n;
            }
            return -1;
        }

        private static void CheckNumberConflicts(AppSettings s, int timerId, string[] labels, string[] texts)
        {
            UsedNumbers used = new UsedNumbers();
            for (int i = 0; i < labels.Length; i++) ScanUsedNumbers(labels[i], texts[i], used);
            List<string> problems = new List<string>();
            if (timerId > 0 && used.Timers.Contains(timerId))
            {
                int free = SuggestFree(used.Timers, 1, 255);
                problems.Add("回收定时器编号 " + timerId + " 已被 " + used.TimerWhere[timerId] + " 占用" +
                    (free > 0 ? "，建议改成空闲的 " + free : "，且 1~255 已无空闲编号"));
            }
            if (used.Flags.Contains(s.PersonalFlagId))
            {
                int free = SuggestFree(used.Flags, 1, 1024, s.RechargeFlag);
                problems.Add("个人标识编号 [" + s.PersonalFlagId + "] 已被 " + used.FlagWhere[s.PersonalFlagId] + " 占用" +
                    (free > 0 ? "，建议改成空闲的 " + free : "，且 1~1024 已无空闲编号"));
            }
            if (s.AutoRecharge)
            {
                if (s.RechargeFlag == s.PersonalFlagId)
                    problems.Add("充值标识编号 [" + s.RechargeFlag + "] 与个人标识编号相同，两个编号不能一样，请改掉一个");
                else if (used.Flags.Contains(s.RechargeFlag))
                {
                    int free = SuggestFree(used.Flags, 1, 1024, s.PersonalFlagId);
                    problems.Add("充值标识编号 [" + s.RechargeFlag + "] 已被 " + used.FlagWhere[s.RechargeFlag] + " 占用" +
                        (free > 0 ? "，建议改成空闲的 " + free : "，且 1~1024 已无空闲编号"));
                }
                // G 变量是全服持久变量，撞上会污染版本数据，所以和标识一样中止而不是只警告。
                if (used.GVars.Contains(s.RechargeGlobalVar))
                {
                    int free = SuggestFree(used.GVars, 0, 999);
                    problems.Add("充值全局变量 G" + s.RechargeGlobalVar + " 已被 " + used.GVarWhere[s.RechargeGlobalVar] + " 使用" +
                        (free >= 0 ? "，建议改成空闲的 G" + free : "，且 G0~G999 已无空闲编号"));
                }
            }
            if (problems.Count > 0)
                throw new Exception("编号冲突，已中止安装（没有改动任何文件）：\n\n" +
                    string.Join("\n", problems.ToArray()) +
                    "\n\n请在“扩展功能”里改成空闲编号后再保存。扫描范围：QManage、QFunction、AutoRunRobot、RobotManage（不含本工具自己的标记块和注释行）。");
        }

        private static string StripMarkers(string text)
        {
            string pat = Regex.Escape(BEGIN) + @"\n[\s\S]*?" + Regex.Escape(END) + @"\n?";
            return Regex.Replace(text, pat, "");
        }

        private static string InsertIntoLabel(string text, string label, string block)
        {
            List<string> lines = new List<string>(text.Split('\n'));
            string header = "[@" + label + "]";
            int idx = -1;
            for (int i = 0; i < lines.Count; i++)
                if (lines[i].Trim().Equals(header, StringComparison.OrdinalIgnoreCase)) { idx = i; break; }
            if (idx < 0)
            {
                StringBuilder sb = new StringBuilder(text);
                if (sb.Length > 0 && sb[sb.Length - 1] != '\n') sb.Append('\n');
                sb.Append('\n').Append(header).Append('\n').Append(Normalize(block)).Append('\n');
                return sb.ToString();
            }
            int ins = idx + 1;
            if (ins < lines.Count && lines[ins].Trim() == "{") ins++;
            string[] bl = Normalize(block).Split('\n');
            lines.InsertRange(ins, bl);
            return string.Join("\n", lines.ToArray());
        }

        private static string AppendBlock(string text, string block)
        {
            StringBuilder sb = new StringBuilder(text ?? "");
            if (sb.Length > 0 && sb[sb.Length - 1] != '\n') sb.Append('\n');
            sb.Append(Normalize(block).TrimEnd('\n')).Append('\n');
            return sb.ToString();
        }

        private static string MarkerBlock(string body)
        {
            // 标记块本身不带多余的尾空行：插入/移除时不会越积越多空行。
            return BEGIN + "\n" + Normalize(body).TrimEnd('\n') + "\n" + END;
        }

        private static bool JobEnabled(AppSettings s, int idx)
        {
            if (idx == 0) return s.JobWarrior;
            if (idx == 1) return s.JobWizard;
            return s.JobTaoist;
        }

        private static List<int> EnabledJobs(AppSettings s)
        {
            List<int> list = new List<int>();
            if (s.JobWarrior) list.Add(0);
            if (s.JobWizard) list.Add(1);
            if (s.JobTaoist) list.Add(2);
            if (list.Count == 0) list.Add(0);
            return list;
        }

        private static string Clean(string s)
        {
            if (s == null) return "";
            return s.Replace("\r", " ").Replace("\n", " ").Trim();
        }

        // 原“穿戴X系列.txt”里有 166 处 DELAYGOTO @保存xxx数据，但文件没有这些标签。
        // 原穿戴脚本直接漏报错；这里给每个被引用但缺失的本地标签补一个实现，
        // 统一调用“假人保存装备”，这样自动换装后的装备能写回假人存档。
        private static string PatchWearScript(string content)
        {
            if (string.IsNullOrEmpty(content)) return "";
            string text = Normalize(content);
            HashSet<string> defined = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (Match m in Regex.Matches(text, @"(?im)^\s*\[@([^\]\r\n]+)\]"))
                defined.Add(m.Groups[1].Value.Trim());
            List<string> missing = new List<string>();
            HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (string line in text.Split('\n'))
            {
                if (line.TrimStart().StartsWith(";")) continue;
                foreach (Match m in Regex.Matches(line, @"(?i)\b(?:DELAYGOTO|GOTO|DELAYCALL)\b[^\r\n]*?@([^\s;]+)"))
                {
                    string label = m.Groups[1].Value.Trim();
                    if (label.Length == 0 || label.IndexOf('<') >= 0 || label.IndexOf('$') >= 0) continue;
                    if (defined.Contains(label) || !seen.Add(label)) continue;
                    missing.Add(label);
                }
            }
            if (missing.Count == 0) return text;
            StringBuilder sb = new StringBuilder(text);
            if (sb.Length > 0 && sb[sb.Length - 1] != '\n') sb.Append('\n');
            foreach (string label in missing)
            {
                sb.Append('\n');
                sb.Append("[@").Append(label).Append("]\n");
                sb.Append("#IF\nISDUMMY\n#ACT\n");
                sb.Append("#CALL [\\").Append(FolderName).Append("\\假人保存装备.txt] @保存装备\n");
                sb.Append("BREAK\n");
            }
            return sb.ToString();
        }

        private static int Clamp(int v, int min, int max) { if (v < min) return min; if (v > max) return max; return v; }

        // =====================================================================
        public static InstallResult Install(string versionDir, AppSettings s)
        {
            string envir = ResolveEnvir(versionDir);
            if (envir == null)
                throw new Exception("找不到 Mir200\\Envir 目录。请选择版本根目录（例如 D:\\MirServer）或 Mir200\\Envir。");
            AppSettings.Normalize(s);
            ClampSettings(s);

            InstallResult res = new InstallResult();
            res.Envir = envir;
            res.InstallDir = InstallDir(envir);
            string idir = res.InstallDir;
            bool wasInstalled = IsInstalled(envir);
            string qmPath = GetQManagePath(envir);
            string qfPath = GetQFunctionPath(envir);
            string robotDir = Path.Combine(envir, "Robot_def");
            bool robotDirExisted = Directory.Exists(robotDir);
            string autoRunPath = Path.Combine(robotDir, "AutoRunRobot.txt");
            string robotMgrPath = Path.Combine(robotDir, "RobotManage.txt");
            string dnlPath = Path.Combine(envir, "DummyNameList.txt");

            // 编号校验（范围）。冲突扫描在下面读完原文件后、写任何文件之前做。
            int timerId = 0;
            if (s.AutoRecycle)
            {
                if (s.RecycleTimerId < 1 || s.RecycleTimerId > 255)
                    throw new Exception("回收定时器编号必须填 1~255。\n请在“扩展功能”的“回收定时器编号”里填写。");
                timerId = s.RecycleTimerId;
            }
            res.TimerId = timerId;
            if (s.PersonalFlagId < 1 || s.PersonalFlagId > 1024)
                throw new Exception("个人标识编号必须填 1~1024。\n请在“扩展功能”的“个人标识编号”里填写。");
            res.PersonalFlagId = s.PersonalFlagId;
            if (s.RechargeFlag < 1 || s.RechargeFlag > 1024)
                throw new Exception("充值标识编号必须填 1~1024。\n请在“扩展功能”的“充值标识编号”里填写。");
            if (s.RechargeGlobalVar < 0 || s.RechargeGlobalVar > 999)
                throw new Exception("充值全局变量编号必须填 0~999（G 后面的数字）。\n请在“扩展功能”的“充值全局变量”里填写。");

            // 先把要改的原文件全部读出来并剥离本工具旧标记块；编码有问题在这里就报错，
            // 还没有动任何文件。冲突扫描用的也是剥离后的内容，不会把自己误判为冲突。
            string qm = File.Exists(qmPath) ? StripMarkers(Normalize(ReadText(qmPath))) : "";
            string qf = File.Exists(qfPath) ? StripMarkers(Normalize(ReadText(qfPath))) : "";
            string autoRun = File.Exists(autoRunPath) ? StripMarkers(Normalize(ReadText(autoRunPath))) : "";
            string robotMgr = File.Exists(robotMgrPath) ? StripMarkers(Normalize(ReadText(robotMgrPath))) : "";
            CheckNumberConflicts(s, timerId,
                new string[] { "QManage", "QFunction", "AutoRunRobot", "RobotManage" },
                new string[] { qm, qf, autoRun, robotMgr });

            // 备份：目录无条件先建好（哪怕 5 个文件都不存在，备份目录也要存在）；
            // 已有假人控制台目录整目录备份，重装/回滚都靠它。
            string backupRoot = Path.Combine(envir, "_假人控制台备份");
            Directory.CreateDirectory(backupRoot);
            string backupDir = NewBackupDir(backupRoot, "");
            res.BackupDir = backupDir;
            string[] backs = new string[] { qmPath, qfPath, dnlPath, autoRunPath, robotMgrPath };
            bool[] backExisted = new bool[backs.Length];
            string oldInstallBackup = Path.Combine(backupDir, FolderName + "_旧版");
            try
            {
                for (int i = 0; i < backs.Length; i++)
                {
                    backExisted[i] = File.Exists(backs[i]);
                    if (backExisted[i])
                    {
                        string dst = Path.Combine(backupDir, RelativeToEnvir(envir, backs[i]));
                        Directory.CreateDirectory(Path.GetDirectoryName(dst));
                        File.Copy(backs[i], dst, true);
                    }
                }
                if (wasInstalled) CopyDirectory(idir, oldInstallBackup);
            }
            catch (Exception ex)
            {
                throw new Exception("安装前备份失败，已中止安装（没有改动版本文件）。\n原因：" + ex.Message +
                    "\n备份目录: " + backupDir, ex);
            }

            string origDnl = Path.Combine(backupRoot, "DummyNameList_原始.txt");
            string noDnl = Path.Combine(backupRoot, "DummyNameList_原本不存在.txt");
            bool origDnlExisted = File.Exists(origDnl);
            bool noDnlExisted = File.Exists(noDnl);
            byte[] origDnlBytes = origDnlExisted ? File.ReadAllBytes(origDnl) : null;

            List<string> skippedCustom = new List<string>();
            try
            {
                // 全新安装（不是覆盖已有安装）时重新记录当前 DummyNameList，
                // 这样卸载后外部又改过名字库、再次安装时，不会恢复到很旧的备份。
                if (!wasInstalled)
                {
                    if (File.Exists(dnlPath))
                    {
                        File.Copy(dnlPath, origDnl, true);
                        if (File.Exists(noDnl)) File.Delete(noDnl);
                    }
                    else
                    {
                        if (File.Exists(origDnl)) File.Delete(origDnl);
                        WriteBytesAtomic(noDnl, new byte[0]);
                    }
                }

                // 目录
                Directory.CreateDirectory(idir);
                Directory.CreateDirectory(Path.Combine(idir, "假人配置"));
                Directory.CreateDirectory(Path.Combine(idir, "假人数据"));
                Directory.CreateDirectory(Path.Combine(idir, "自定义功能"));
                Directory.CreateDirectory(Path.Combine(idir, "假人穿戴"));

                // 写文件（全部原子写）
                WriteGbk(Path.Combine(idir, "假人登录.txt"), BuildLogin(s, timerId));
                WriteGbk(Path.Combine(idir, "假人AI.txt"), BuildAI(s));
                WriteGbk(Path.Combine(idir, "假人地图.txt"), BuildMaps(s));
                WriteGbk(Path.Combine(idir, "假人回收.txt"), BuildRecycle());
                WriteGbk(Path.Combine(idir, "假人保存装备.txt"), BuildSaveEquip());
                List<int> ej = EnabledJobs(s);
                StringBuilder jobTxt = new StringBuilder();
                foreach (int j in ej) jobTxt.Append(s.Jobs[j].Name).Append("\n");
                // GetRandomText 的源文件不要留空行，避免随机到空职业。
                WriteGbk(Path.Combine(idir, "假人职业.txt"), jobTxt.ToString().TrimEnd('\n'));
                // 个人数据只在不存在时创建：重装绝不能把假人职业存档清零。
                string personalSave = Path.Combine(idir, "假人数据", "个人数据Save.txt");
                if (!File.Exists(personalSave)) WriteGbk(personalSave, "");
                WriteGbk(Path.Combine(idir, "喊话内容.txt"), s.ChatText ?? "");
                List<JobWearSetting> wearJobs = null;
                bool autoWearFiles = false;
                if (s.AutoWearConfigured)
                {
                    wearJobs = AutoWear.NormalizeJobs(s.AutoWearJobs);
                    autoWearFiles = true;
                    res.AutoWearInfo = "自定义（战士 " + wearJobs[0].Items.Count +
                        " / 法师 " + wearJobs[1].Items.Count + " / 道士 " + wearJobs[2].Items.Count + " 件）";
                }
                else
                {
                    List<WearItemSetting> generated;
                    string wearError;
                    int unknownCount;
                    if (AutoWear.TryReadDatabase(versionDir, out generated, out wearError, out unknownCount))
                    {
                        wearJobs = AutoWear.CreateDefault(generated);
                        autoWearFiles = true;
                        res.AutoWearInfo = "已按数据库字段推断职业自动生成（战士 " + wearJobs[0].Items.Count +
                            " / 法师 " + wearJobs[1].Items.Count + " / 道士 " + wearJobs[2].Items.Count + " 件" +
                            (unknownCount > 0 ? "，其中 " + unknownCount + " 件未能推断职业、已三职业都勾选" : "") +
                            "）。★ 请到“扩展功能 → 自动换装列表”检查一遍再开服";
                    }
                    else
                    {
                        res.AutoWearInfo = "旧默认（未读取到 HeroDB）";
                    }
                }
                foreach (KeyValuePair<string, string> kv in Embedded.ExtraFiles)
                {
                    if (autoWearFiles && AutoWear.IsManagedFile(kv.Key)) continue;
                    string target = Path.Combine(idir, kv.Key);
                    // 自定义功能里的文件用户可能改过：已有就不覆盖（旧版已整目录备份），
                    // 结果里提示。想恢复默认就删掉该文件再重装。
                    if (wasInstalled && kv.Key.StartsWith("自定义功能\\", StringComparison.Ordinal) && File.Exists(target))
                    {
                        skippedCustom.Add(kv.Key);
                        continue;
                    }
                    string extraText = kv.Value;
                    // 充值编号占位符替换为用户填写的编号（模板里不再写死 [37]/G259）。
                    extraText = extraText.Replace("[__RECHARGE_FLAG__]", "[" + s.RechargeFlag + "]");
                    extraText = extraText.Replace("G__RECHARGE_GVAR__", "G" + s.RechargeGlobalVar);
                    if (kv.Key.StartsWith("假人穿戴\\", StringComparison.Ordinal))
                        extraText = PatchWearScript(extraText);
                    if (AutoWear.IsWearSeriesScript(kv.Key))
                        extraText = AutoWear.EnableAllJobBranches(extraText);
                    WriteGbk(target, extraText);
                }
                if (autoWearFiles) AutoWear.WriteFiles(idir, wearJobs);

                // QManage
                string loginBlock = MarkerBlock("#IF\nISDUMMY\n#ACT\n#CALL [\\" + FolderName + "\\假人登录.txt] @假人登录\n");
                qm = InsertIntoLabel(qm, "Login", loginBlock);
                if (s.AutoRecycle)
                {
                    string timerBlock = MarkerBlock(
                        "[@OnTimer" + timerId + "]\n#IF\nISDUMMY\nNOT CHECKBAGSIZE " + s.ClearBag +
                        "\n#ACT\n#CALL [\\" + FolderName + "\\假人回收.txt] @假人回收\nBREAK\n");
                    qm = AppendBlock(qm, timerBlock);
                }
                WriteGbk(qmPath, qm);

                // QFunction
                if (s.AutoEquip)
                {
                    string pickBlock = MarkerBlock("#IF\nISDUMMY\n#ACT\n#CALL [\\" + FolderName + "\\自定义功能\\捡取触发.txt] @自动换装\n");
                    qf = InsertIntoLabel(qf, "PickUpItemEx", pickBlock);
                }
                WriteGbk(qfPath, qf);

                // Robot
                if (s.LoginEnabled)
                {
                    autoRun = AppendBlock(autoRun, MarkerBlock("#AutoRun NPC SEC " + s.SpawnInterval + " @" + RobotLabel + "\n"));
                    string spawnBlock = "[@" + RobotLabel + "]\n#IF\nCHECKDUMMYCOUNT < " + s.Count +
                        "\n#ACT\nMOVR I11 " + s.SpawnX1 + " " + s.SpawnX2 +
                        "\nMOVR I12 " + s.SpawnY1 + " " + s.SpawnY2 +
                        "\nDUMMYLOGON " + s.SpawnMap + " <$STR(I11)> <$STR(I12)> 1\nBREAK\n";
                    robotMgr = AppendBlock(robotMgr, MarkerBlock(spawnBlock));
                }
                Directory.CreateDirectory(robotDir);
                WriteGbk(autoRunPath, autoRun);
                WriteGbk(robotMgrPath, robotMgr);

                // DummyNameList 合并
                List<string> names = new List<string>();
                if (File.Exists(dnlPath))
                {
                    foreach (string line in Normalize(ReadText(dnlPath)).Split('\n'))
                        if (line.Trim().Length > 0) names.Add(line.Trim());
                }
                foreach (string n in Embedded.DummyNames)
                    if (!names.Contains(n)) names.Add(n);
                WriteGbk(dnlPath, string.Join("\n", names.ToArray()));

                // 保存配置：失败就抛错回滚，不能报“安装成功”却没存下配置。
                string saveError;
                if (!AppSettings.SaveXml(s, Path.Combine(idir, "保存配置.xml"), out saveError))
                    throw new Exception("保存配置.xml 失败：" + saveError);
                string marker = "GOM 假人控制台\n安装时间: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") +
                    "\n定时器: " + (timerId > 0 ? timerId.ToString() : "关闭回收") +
                    "\n个人标识: " + s.PersonalFlagId +
                    "\n充值标识: " + s.RechargeFlag + "  充值全局变量: G" + s.RechargeGlobalVar +
                    "\n自动换装列表: " + res.AutoWearInfo;
                WriteGbk(Path.Combine(idir, "安装标记.txt"), marker);
            }
            catch (Exception ex)
            {
                // 事务回滚：恢复 5 个 Envir 文件和旧安装目录，删掉本次新建的东西，
                // 尽量回到安装前状态；回滚本身失败也要把情况说清楚。
                List<string> rollbackErrors = new List<string>();
                for (int i = 0; i < backs.Length; i++)
                {
                    try
                    {
                        string backupFile = Path.Combine(backupDir, RelativeToEnvir(envir, backs[i]));
                        if (backExisted[i]) WriteBytesAtomic(backs[i], File.ReadAllBytes(backupFile));
                        else if (File.Exists(backs[i])) File.Delete(backs[i]);
                    }
                    catch (Exception rex) { rollbackErrors.Add(RelativeToEnvir(envir, backs[i]) + "：" + rex.Message); }
                }
                try
                {
                    if (Directory.Exists(idir)) Directory.Delete(idir, true);
                    if (wasInstalled && Directory.Exists(oldInstallBackup))
                        CopyDirectory(oldInstallBackup, idir);
                }
                catch (Exception rex) { rollbackErrors.Add(FolderName + " 目录：" + rex.Message); }
                try
                {
                    if (origDnlExisted) WriteBytesAtomic(origDnl, origDnlBytes);
                    else if (File.Exists(origDnl)) File.Delete(origDnl);
                    if (noDnlExisted) WriteBytesAtomic(noDnl, new byte[0]);
                    else if (File.Exists(noDnl)) File.Delete(noDnl);
                    if (!robotDirExisted && Directory.Exists(robotDir) &&
                        Directory.GetFiles(robotDir).Length == 0 && Directory.GetDirectories(robotDir).Length == 0)
                        Directory.Delete(robotDir);
                }
                catch (Exception rex) { rollbackErrors.Add("名字库备份标记：" + rex.Message); }

                string msg = "安装失败，已自动回滚到安装前状态。\n失败原因：" + ex.Message +
                    "\n备份目录: " + backupDir;
                if (rollbackErrors.Count > 0)
                    msg += "\n\n⚠ 以下文件回滚失败，请手动从备份目录恢复：\n" + string.Join("\n", rollbackErrors.ToArray());
                throw new Exception(msg, ex);
            }

            res.Message = "安装成功。\n安装目录: " + idir +
                "\n登录入口: " + RelativeToEnvir(envir, qmPath) +
                "\n拾取入口: " + RelativeToEnvir(envir, qfPath) +
                "\n占用编号: 定时器 " + (timerId > 0 ? timerId.ToString() : "无") +
                "，个人标识 [" + s.PersonalFlagId + "]" +
                (s.AutoRecharge ? "，充值标识 [" + s.RechargeFlag + "]，充值全局变量 G" + s.RechargeGlobalVar : "") +
                "\n自动换装列表: " + res.AutoWearInfo +
                "\n自动回收: " + (s.AutoRecycle ? "开" : "关") + "  自动换装: " + (s.AutoEquip ? "开" : "关");
            if (skippedCustom.Count > 0)
                res.Message += "\n已保留你改过的自定义文件（未覆盖）: " + string.Join("、", skippedCustom.ToArray()) +
                    "。注意：保留的假人充值脚本里编号不会自动更新，改了充值编号请手动改该文件，或删掉它再重装。";
            return res;
        }

        private static void ClampSettings(AppSettings s)
        {
            s.Count = Clamp(s.Count, 1, 500);
            s.SpawnInterval = Clamp(s.SpawnInterval, 1, 3600);
            s.StartLevel = Clamp(s.StartLevel, 1, 1000);
            s.StartRebirth = Clamp(s.StartRebirth, 0, 100);
            s.MapChance = Clamp(s.MapChance, 0, 100);
            s.RunMin = Clamp(s.RunMin, 1000, 3600000);
            s.RunMax = Clamp(s.RunMax, s.RunMin, 3600000);
            s.MapMin = Clamp(s.MapMin, 1000, 7200000);
            s.MapMax = Clamp(s.MapMax, s.MapMin, 7200000);
            s.ClearBag = Clamp(s.ClearBag, 1, 100);
            if (s.GenderMale == false && s.GenderFemale == false) s.GenderMale = true;
            if (s.JobWarrior == false && s.JobWizard == false && s.JobTaoist == false) s.JobWarrior = true;
            if (string.IsNullOrEmpty(s.SpawnMap)) s.SpawnMap = "3";
            if (string.IsNullOrEmpty(s.CityMap)) s.CityMap = "3";
            if (s.SpawnX1 > s.SpawnX2) { int t = s.SpawnX1; s.SpawnX1 = s.SpawnX2; s.SpawnX2 = t; }
            if (s.SpawnY1 > s.SpawnY2) { int t = s.SpawnY1; s.SpawnY1 = s.SpawnY2; s.SpawnY2 = t; }
            if (s.CityX1 > s.CityX2) { int t = s.CityX1; s.CityX1 = s.CityX2; s.CityX2 = t; }
            if (s.CityY1 > s.CityY2) { int t = s.CityY1; s.CityY1 = s.CityY2; s.CityY2 = t; }
        }

        // =====================================================================
        private static void L(StringBuilder sb, string s) { sb.Append(s).Append('\n'); }

        private static List<string> MapEntries(AppSettings s)
        {
            List<string> list = new List<string>();
            foreach (MapSetting m in s.Maps) if (m.Enabled) list.Add(m.Map);
            return list;
        }

        private static string StartBlock(AppSettings s, int timerId, bool withMap)
        {
            StringBuilder sb = new StringBuilder();
            L(sb, "#IF"); L(sb, "ISDUMMY"); L(sb, "#ACT");
            L(sb, "MOVR P1 " + s.CityX1 + " " + s.CityX2);
            L(sb, "MOVR P2 " + s.CityY1 + " " + s.CityY2);
            L(sb, "MAPMOVE " + s.CityMap + " <$STR(P1)> <$STR(P2)>");
            L(sb, "GotoNow <$STR(P1)> <$STR(P2)>");
            L(sb, "MOVR P90 " + s.RunMin + " " + s.RunMax);
            L(sb, "DELAYGOTO <$STR(P90)> @假人AI");
            if (withMap)
            {
                L(sb, "MOVR P91 " + s.MapMin + " " + s.MapMax);
                L(sb, "DELAYGOTO <$STR(P91)> @假人下图触发");
            }
            if (timerId > 0) L(sb, "SetOnTimer " + timerId + " 15");
            L(sb, "BREAK");
            return sb.ToString();
        }

        private static string BuildLogin(AppSettings s, int timerId)
        {
            List<int> jobs = EnabledJobs(s);
            bool withMap = s.MapGrind && s.MapChance > 0 && MapEntries(s).Count > 0;
            string start = StartBlock(s, timerId, withMap);
            StringBuilder sb = new StringBuilder();
            L(sb, "[@假人登录]"); L(sb, "{");
            L(sb, "#IF"); L(sb, "ISDUMMY"); L(sb, "#ACT");
            L(sb, "VAR String HUMAN 假人_职业");
            L(sb, "LOADVAR HUMAN 假人_职业 ..\\QuestDiary\\" + FolderName + "\\假人数据\\个人数据Save.txt");
            L(sb, "");
            L(sb, "#IF"); L(sb, "ISDUMMY"); L(sb, "CHECKVAR HUMAN 假人_职业 ="); L(sb, "#ACT");
            L(sb, "GetRandomText ..\\QuestDiary\\" + FolderName + "\\假人职业.txt S1");
            L(sb, "CALCVAR HUMAN 假人_职业 = <$STR(S1)>");
            L(sb, "SAVEVAR HUMAN 假人_职业 ..\\QuestDiary\\" + FolderName + "\\假人数据\\个人数据Save.txt");
            L(sb, "CREATEFILE ..\\QuestDiary\\" + FolderName + "\\假人配置\\<$USERNAME>.txt");
            L(sb, "GOTO @假人控制台_新人");
            L(sb, "#ELSEACT");
            L(sb, "GOTO @假人控制台_旧人");
            L(sb, "BREAK");
            L(sb, "");
            L(sb, "[@假人控制台_新人]");
            // 职业判定：D21
            foreach (int j in jobs)
            {
                L(sb, "#IF"); L(sb, "CHECKVAR HUMAN 假人_职业 = " + s.Jobs[j].Name); L(sb, "#ACT");
                L(sb, "MOV D21 " + j);
            }
            // 性别：D22
            L(sb, "#IF"); L(sb, "#ACT");
            if (s.GenderMale && s.GenderFemale)
            {
                L(sb, "MOV D22 0");
                L(sb, "#IF"); L(sb, "RANDOM 2"); L(sb, "#ACT"); L(sb, "MOV D22 1");
            }
            else if (s.GenderFemale) { L(sb, "MOV D22 1"); }
            else { L(sb, "MOV D22 0"); }
            // 配置写入
            L(sb, "#IF"); L(sb, "ISDUMMY"); L(sb, "CHECK [" + s.PersonalFlagId + "] 0"); L(sb, "#ACT");
            L(sb, "SET [" + s.PersonalFlagId + "] 1");
            string cfgRel = "..\\QuestDiary\\" + FolderName + "\\假人配置\\<$USERNAME>.txt";
            int line = 0;
            string[] info = new string[] {
                "[Info]","AutoPickUpItem=1","AttackMode=5","SayRate=1","ItemAddValueRate=1",
                "ItemNewAddValueRate=1","DropUseItem=1","DropUseItemRate=150","DropBagItem=1",
                "Job=<$STR(D21)>","GENDER=<$STR(D22)>","HAIR=0","Level=" + s.StartLevel,
                "NeedMagicItem=1","UseSkill=","InitItems=疗伤药,"
            };
            foreach (string lineText in info) { L(sb, "AddTextListEx " + cfgRel + " " + lineText + " " + line); line++; }
            for (int k = 1; k <= 18; k++)
            {
                L(sb, "AddTextListEx " + cfgRel + " [" + k.ToString("00") + "] " + line); line++;
                L(sb, "AddTextListEx " + cfgRel + " Level=3 " + line); line++;
            }
            L(sb, "AddTextListEx " + cfgRel + " [UseItems] " + line); line++;
            for (int k = 0; k <= 13; k++)
            {
                L(sb, "AddTextListEx " + cfgRel + " UseItems" + k + "= " + line); line++;
            }
            L(sb, "SETDUMMYCONFIGFILENAME " + cfgRel);
            L(sb, "LOADDUMMYCONFIGFILE");
            if (s.StartRebirth > 0)
            {
                // 只给新假人设置初始转生，避免同一假人重复登录时叠加。
                L(sb, "#IF"); L(sb, "ISDUMMY"); L(sb, "CHECKRENEWLEVEL = 0"); L(sb, "#ACT");
                L(sb, "RENEWLEVEL " + s.StartRebirth + " " + s.StartLevel + " 0");
            }
            L(sb, "");
            // 职业装备 & 技能
            foreach (int j in jobs)
            {
                JobSetting js = s.Jobs[j];
                string jobName = js.Name;
                bool anyUni = false;
                StringBuilder uni = new StringBuilder();
                foreach (EquipSetting e in js.Equip)
                {
                    if (e.Slot == "男衣服" || e.Slot == "女衣服") continue;
                    if (string.IsNullOrEmpty(e.Item)) continue;
                    int idx = AppSettings.TakeOnIndex(e.Slot);
                    if (idx < 0) continue;
                    L(uni, "GIVE " + Clean(e.Item) + " 1");
                    L(uni, "AutoTakeOnItem " + Clean(e.Item) + " " + idx);
                    anyUni = true;
                }
                if (js.Skills.Count > 0) anyUni = true;
                if (anyUni)
                {
                    L(sb, "#IF"); L(sb, "ISDUMMY"); L(sb, "CHECKVAR HUMAN 假人_职业 = " + jobName); L(sb, "#ACT");
                    sb.Append(uni.ToString());
                    foreach (string sk in js.Skills) if (!string.IsNullOrEmpty(sk)) L(sb, "ADDSKILL " + Clean(sk) + " 3");
                }
                string male = AppSettings.GetEquip(s, j, "男衣服");
                if (!string.IsNullOrEmpty(male))
                {
                    L(sb, "#IF"); L(sb, "ISDUMMY"); L(sb, "CHECKVAR HUMAN 假人_职业 = " + jobName);
                    L(sb, "gender man"); L(sb, "#ACT");
                    L(sb, "GIVE " + Clean(male) + " 1"); L(sb, "AutoTakeOnItem " + Clean(male) + " 0");
                }
                string female = AppSettings.GetEquip(s, j, "女衣服");
                if (!string.IsNullOrEmpty(female))
                {
                    L(sb, "#IF"); L(sb, "ISDUMMY"); L(sb, "CHECKVAR HUMAN 假人_职业 = " + jobName);
                    L(sb, "gender woman"); L(sb, "#ACT");
                    L(sb, "GIVE " + Clean(female) + " 1"); L(sb, "AutoTakeOnItem " + Clean(female) + " 0");
                }
            }
            sb.Append(start);
            L(sb, "");
            L(sb, "[@假人控制台_旧人]");
            L(sb, "#IF"); L(sb, "ISDUMMY"); L(sb, "#ACT");
            L(sb, "SETDUMMYCONFIGFILENAME " + cfgRel);
            L(sb, "LOADDUMMYCONFIGFILE");
            sb.Append(start);
            L(sb, "");
            // 定时调度必须和被调用的代码在同一个文件里：GOM 的 DELAYGOTO 只在本文件查找标签。
            // 登录文件负责重新定时并 #CALL 到 AI/地图文件，AI/地图文件只做动作。
            L(sb, "[@假人AI]");
            L(sb, "#IF"); L(sb, "ISDUMMY"); L(sb, "#ACT");
            L(sb, "MOVR P90 " + s.RunMin + " " + s.RunMax);
            L(sb, "DELAYGOTO <$STR(P90)> @假人AI");
            L(sb, "#CALL [\\" + FolderName + "\\假人AI.txt] @假人AI执行");
            L(sb, "BREAK");
            L(sb, "");
            if (withMap)
            {
                L(sb, "[@假人下图触发]");
                L(sb, "#IF"); L(sb, "ISDUMMY"); L(sb, "#ACT");
                L(sb, "MOVR P91 " + s.MapMin + " " + s.MapMax);
                L(sb, "DELAYGOTO <$STR(P91)> @假人下图触发");
                L(sb, "");
                L(sb, "#IF"); L(sb, "ISDUMMY"); L(sb, "ISONMAP " + s.CityMap);
                if (s.MapChance < 100)
                {
                    int n = (int)Math.Round(100.0 / Math.Max(1, s.MapChance));
                    if (n < 1) n = 1;
                    L(sb, "RANDOM " + n);
                }
                L(sb, "#ACT");
                L(sb, "#CALL [\\" + FolderName + "\\假人地图.txt] @假人选择地图");
                L(sb, "BREAK");
                L(sb, "");
            }
            L(sb, "}");
            return sb.ToString();
        }

        private static string BuildAI(AppSettings s)
        {
            StringBuilder sb = new StringBuilder();
            // 标签名带“执行”：本文件只被登录文件里的 @假人AI 调度标签调用。
            L(sb, "[@假人AI执行]"); L(sb, "{");
            // 打怪地图无怪回城
            foreach (MapSetting m in s.Maps)
            {
                if (!m.Enabled) continue;
                if (m.Map == s.CityMap) continue;
                L(sb, "#IF"); L(sb, "ISDUMMY"); L(sb, "ISONMAP " + m.Map);
                L(sb, "CheckRangeMonCount <$MAP> <$X> <$Y> 60 < 1"); L(sb, "#ACT");
                L(sb, "DUMMYSTOP");
                L(sb, "MOVR P1 " + s.CityX1 + " " + s.CityX2);
                L(sb, "MOVR P2 " + s.CityY1 + " " + s.CityY2);
                L(sb, "MAPMOVE " + s.CityMap + " <$STR(P1)> <$STR(P2)>");
                L(sb, "GotoNow <$STR(P1)> <$STR(P2)>");
                L(sb, "BREAK");
                L(sb, "");
            }
            if (s.RandomMove)
            {
                L(sb, "#IF"); L(sb, "ISDUMMY"); L(sb, "ISONMAP " + s.CityMap); L(sb, "RANDOM 2"); L(sb, "#ACT");
                L(sb, "DUMMYSTOP");
                L(sb, "MOVR P1 " + s.CityX1 + " " + s.CityX2);
                L(sb, "MOVR P2 " + s.CityY1 + " " + s.CityY2);
                L(sb, "GotoNow <$STR(P1)> <$STR(P2)>");
                L(sb, "BREAK");
                L(sb, "");
            }
            if (s.WelfareEnabled && !string.IsNullOrWhiteSpace(s.WelfareText))
            {
                L(sb, "#IF"); L(sb, "ISDUMMY"); L(sb, "RANDOM 100"); L(sb, "#ACT");
                L(sb, "SENDMSG 0 7 0 " + Clean(s.WelfareText));
                L(sb, "BREAK");
                L(sb, "");
            }
            if (s.RandomChat && !string.IsNullOrWhiteSpace(s.ChatText))
            {
                L(sb, "#IF"); L(sb, "ISDUMMY"); L(sb, "RANDOM 20"); L(sb, "#ACT");
                L(sb, "GETRANDOMLINETEXT ..\\QuestDiary\\" + FolderName + "\\喊话内容.txt <$STR(S$喊话)>");
                L(sb, "SENDMSG 0 7 0 <$STR(S$喊话)>");
                L(sb, "BREAK");
                L(sb, "");
            }
            if (s.AutoRecharge)
            {
                L(sb, "#IF"); L(sb, "ISDUMMY"); L(sb, "#ACT");
                L(sb, "#CALL [\\" + FolderName + "\\自定义功能\\假人充值.txt] @开始充值A");
                L(sb, "BREAK");
                L(sb, "");
            }
            // 保存等级+装备
            L(sb, "#IF"); L(sb, "ISDUMMY"); L(sb, "RANDOM 30"); L(sb, "#ACT");
            string cfgRel = "..\\QuestDiary\\" + FolderName + "\\假人配置\\<$USERNAME>.txt";
            L(sb, "GetRandomText " + cfgRel + " S12 12");
            L(sb, "DelTextList " + cfgRel + " <$STR(S12)>");
            L(sb, "AddTextListEx " + cfgRel + " Level=<$LEVEL> 12");
            L(sb, "#CALL [\\" + FolderName + "\\假人保存装备.txt] @保存装备");
            L(sb, "BREAK");
            L(sb, "}");
            return sb.ToString();
        }

        private static string BuildMaps(AppSettings s)
        {
            StringBuilder sb = new StringBuilder();
            List<MapSetting> maps = new List<MapSetting>();
            foreach (MapSetting m in s.Maps) if (m.Enabled && m.Map != s.CityMap) maps.Add(m);
            // 本文件只负责选择地图和下图；定时重新调度放在登录文件的 @假人下图触发。
            L(sb, "[@假人选择地图]"); L(sb, "{");
            foreach (MapSetting m in maps)
            {
                L(sb, "#IF"); L(sb, "ISDUMMY"); L(sb, "ISONMAP " + s.CityMap);
                if (m.MaxDummies > 0) L(sb, "CHECKMAPDUMMYCOUNT " + m.Map + " < " + m.MaxDummies);
                if (m.MinMonsters > 0) L(sb, "CheckMonMap " + m.Map + " " + m.MinMonsters);
                if (m.MinLevel > 1) L(sb, "CHECKLEVELEX > " + (m.MinLevel - 1));
                L(sb, "#ACT");
                L(sb, "Map " + m.Map);
                L(sb, "DUMMYSTART");
                L(sb, "BREAK");
                L(sb, "");
            }
            L(sb, "}");
            return sb.ToString();
        }

        private static string BuildRecycle()
        {
            StringBuilder sb = new StringBuilder();
            L(sb, "[@假人回收]"); L(sb, "{");
            L(sb, "#IF"); L(sb, "ISDUMMY"); L(sb, "#ACT");
            L(sb, "GAMEGOLD + 50");
            L(sb, "GMEXECUTE ClearBag <$USERNAME>");
            L(sb, "BREAK");
            L(sb, "}");
            return sb.ToString();
        }

        private static string BuildSaveEquip()
        {
            StringBuilder sb = new StringBuilder();
            string cfgRel = "..\\QuestDiary\\" + FolderName + "\\假人配置\\<$USERNAME>.txt";
            L(sb, "[@保存装备]"); L(sb, "{");
            L(sb, "#IF"); L(sb, "ISDUMMY"); L(sb, "#ACT");
            string[] vars = new string[] { "<$DRESS>","<$WEAPON>","<$RIGHTHAND>","<$NECKLACE>","<$HELMET>",
                "<$ARMRING_L>","<$ARMRING_R>","<$RING_L>","<$RING_R>","<$BUJUK>","<$BELT>","<$BOOTS>","<$CHARM>","<$HAT>" };
            for (int i = 0; i < vars.Length; i++)
            {
                int line = 53 + i;
                L(sb, "GetRandomText " + cfgRel + " S12 " + line);
                L(sb, "DelTextList " + cfgRel + " <$STR(S12)>");
                L(sb, "AddTextListEx " + cfgRel + " UseItems" + i + "=" + vars[i] + " " + line);
            }
            L(sb, "}");
            return sb.ToString();
        }

        // =====================================================================
        public static string Uninstall(string versionDir)
        {
            string envir = ResolveEnvir(versionDir);
            if (envir == null) throw new Exception("找不到 Mir200\\Envir 目录。");
            string idir = InstallDir(envir);
            string[] files = new string[] { GetQManagePath(envir), GetQFunctionPath(envir),
                Path.Combine(envir, "Robot_def", "AutoRunRobot.txt"), Path.Combine(envir, "Robot_def", "RobotManage.txt") };

            // 先整目录备份再动手：备份失败就中止卸载，绝不先删后悔。
            string backupRoot = Path.Combine(envir, "_假人控制台备份");
            Directory.CreateDirectory(backupRoot);
            string uninstallBackup = NewBackupDir(backupRoot, "卸载备份_");
            try
            {
                if (Directory.Exists(idir))
                    CopyDirectory(idir, Path.Combine(uninstallBackup, FolderName));
                foreach (string f in files)
                {
                    if (!File.Exists(f)) continue;
                    string dst = Path.Combine(uninstallBackup, RelativeToEnvir(envir, f));
                    Directory.CreateDirectory(Path.GetDirectoryName(dst));
                    File.Copy(f, dst, true);
                }
                string dnlNow = Path.Combine(envir, "DummyNameList.txt");
                if (File.Exists(dnlNow))
                    File.Copy(dnlNow, Path.Combine(uninstallBackup, "DummyNameList.txt"), true);
            }
            catch (Exception ex)
            {
                throw new Exception("卸载前备份失败，已中止卸载（没有删除任何文件）。\n原因：" + ex.Message +
                    "\n备份目录: " + uninstallBackup, ex);
            }

            try
            {
                foreach (string p in files)
                {
                    if (!File.Exists(p)) continue;
                    string text = StripMarkers(Normalize(ReadText(p)));
                    WriteGbk(p, text);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("卸载清理脚本片段失败，假人控制台目录还没有删除。\n原因：" + ex.Message +
                    "\n卸载前备份: " + uninstallBackup, ex);
            }
            string origDnl = Path.Combine(backupRoot, "DummyNameList_原始.txt");
            string noDnl = Path.Combine(backupRoot, "DummyNameList_原本不存在.txt");
            string dnlPath = Path.Combine(envir, "DummyNameList.txt");
            string dnlNote = "";
            try
            {
                if (File.Exists(origDnl)) WriteBytesAtomic(dnlPath, File.ReadAllBytes(origDnl));
                else if (File.Exists(noDnl) && File.Exists(dnlPath)) File.Delete(dnlPath);
            }
            catch (Exception ex)
            {
                dnlNote = "\n⚠ DummyNameList 恢复失败：" + ex.Message + "（卸载前的名字库在备份目录里）";
            }
            if (Directory.Exists(idir)) Directory.Delete(idir, true);
            return "已完成卸载：已清理 QManage/QFunction/Robot 里的假人片段，恢复 DummyNameList，并删除 QuestDiary\\" + FolderName + "。" +
                "\n卸载前备份（假人控制台整目录 + 相关原文件）: " + uninstallBackup + dnlNote;
        }
    }
}
