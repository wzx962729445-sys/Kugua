using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace FakeConsole
{
    internal static class Program
    {
        [STAThread]
        private static int Main(string[] args)
        {
            if (args == null || args.Length == 0)
            {
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new MainForm());
                return 0;
            }

            string cmd = args[0].ToLowerInvariant();
            string logFile = null;
            try
            {
                if (cmd == "--selftest")
                {
                    if (args.Length < 2) throw new Exception("用法: --selftest <版本目录> [结果文件]");
                    if (args.Length > 2) logFile = args[2];
                    string text = SelfTest(args[1]);
                    Emit(text, logFile);
                    return 0;
                }
                if (cmd == "--install-default")
                {
                    if (args.Length < 2) throw new Exception("用法: --install-default <版本目录> [结果文件]");
                    if (args.Length > 2) logFile = args[2];
                    AppSettings s = AppSettings.CreateDefault();
                    s.VersionPath = args[1];
                    InstallResult r = Installer.Install(args[1], s);
                    Emit(r.Message + "\r\n备份目录: " + r.BackupDir + "\r\n安装目录: " + r.InstallDir, logFile);
                    return 0;
                }
                if (cmd == "--install")
                {
                    if (args.Length < 3) throw new Exception("用法: --install <版本目录> <设置文件>");
                    AppSettings s = AppSettings.LoadXml(args[2]);
                    if (s == null) throw new Exception("设置文件不存在或无法读取: " + args[2]);
                    s.VersionPath = args[1];
                    InstallResult r = Installer.Install(args[1], s);
                    Emit(r.Message + "\r\n备份目录: " + r.BackupDir + "\r\n安装目录: " + r.InstallDir, null);
                    return 0;
                }
                if (cmd == "--uninstall")
                {
                    if (args.Length < 2) throw new Exception("用法: --uninstall <版本目录>");
                    if (args.Length > 2) logFile = args[2];
                    string msg = Installer.Uninstall(args[1]);
                    Emit(msg, logFile);
                    return 0;
                }
                if (cmd == "--check")
                {
                    if (args.Length < 2) throw new Exception("用法: --check <版本目录> [结果文件]");
                    if (args.Length > 2) logFile = args[2];
                    string env = Installer.ResolveEnvir(args[1]);
                    StringBuilder sb = new StringBuilder();
                    if (env == null)
                    {
                        sb.AppendLine("未找到 Envir");
                    }
                    else
                    {
                        sb.AppendLine("Envir: " + env);
                        sb.AppendLine("QManage: " + Installer.GetQManagePath(env));
                        sb.AppendLine("QFunction: " + Installer.GetQFunctionPath(env));
                        sb.AppendLine("已安装: " + (Installer.IsInstalled(env) ? "是" : "否"));
                        sb.AppendLine("安装目录: " + Installer.InstallDir(env));
                        sb.AppendLine("标记: " + Installer.GetInstallTime(env));
                        sb.AppendLine("其它假人系统: " + (Installer.HasLegacyDummy(env) ? "检测到" : "未检测到"));
                    }
                    Emit(sb.ToString(), logFile);
                    return 0;
                }
                if (cmd == "--db")
                {
                    if (args.Length < 2) throw new Exception("用法: --db <版本目录> [结果文件]");
                    if (args.Length > 2) logFile = args[2];
                    string env = Installer.ResolveEnvir(args[1]);
                    HeroDbResult db = HeroDbReader.Load(args[1], env);
                    StringBuilder sb = new StringBuilder();
                    sb.AppendLine("版本目录: " + args[1]);
                    sb.AppendLine("Envir: " + (env ?? "未找到"));
                    sb.AppendLine("HeroDB: " + (db.Path ?? "未找到"));
                    sb.AppendLine("物品: " + db.Items.Count + " 条");
                    sb.AppendLine("技能: " + db.Skills.Count + " 条");
                    if (!string.IsNullOrEmpty(db.Error)) sb.AppendLine("错误: " + db.Error);
                    if (db.Ok)
                    {
                        sb.AppendLine();
                        sb.AppendLine("分类统计:");
                        for (int slot = 0; slot < AppSettings.SlotNames.Length; slot++)
                        {
                            int count = 0;
                            for (int i = 0; i < db.ItemStdModes.Count; i++)
                                if (ItemCategory.Match(slot, db.ItemStdModes[i])) count++;
                            sb.AppendLine("  " + AppSettings.SlotNames[slot] + ": " + count);
                        }
                        sb.AppendLine();
                        int[] guess = new int[4];
                        foreach (DbItem it in db.DbItems)
                        {
                            int g = AutoWear.InferJob(it);
                            guess[g < 0 ? 3 : g]++;
                        }
                        sb.AppendLine("职业推断: 战士 " + guess[0] + " / 法师 " + guess[1] + " / 道士 " + guess[2] + " / 未能推断 " + guess[3]);
                        sb.AppendLine("物品示例: " + string.Join(" / ", db.Items.GetRange(0, Math.Min(20, db.Items.Count)).ToArray()));
                        sb.AppendLine("技能示例: " + string.Join(" / ", db.Skills.GetRange(0, Math.Min(20, db.Skills.Count)).ToArray()));
                    }
                    Emit(sb.ToString(), logFile);
                    return db.Ok ? 0 : 1;
                }
                throw new Exception("未知命令: " + args[0]);
            }
            catch (Exception ex)
            {
                Emit("失败: " + ex.Message + "\r\n" + ex.ToString(), logFile);
                return 1;
            }
        }

        private static void Emit(string text, string file)
        {
            try { Console.OutputEncoding = Encoding.UTF8; } catch { }
            try { Console.WriteLine(text); } catch { }
            if (!string.IsNullOrEmpty(file))
            {
                try
                {
                    string dir = Path.GetDirectoryName(file);
                    if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
                    File.WriteAllText(file, text, new UTF8Encoding(false));
                }
                catch { }
            }
        }

        private static string Normalize(string t)
        {
            return t.Replace("\r\n", "\n").Replace("\r", "\n");
        }

        private static string ReadGbk(string path)
        {
            if (!File.Exists(path)) return null;
            return Encoding.GetEncoding(936).GetString(File.ReadAllBytes(path));
        }

        private static string SelfTest(string versionDir)
        {
            StringBuilder log = new StringBuilder();
            List<string> failures = new List<string>();
            string env = Installer.ResolveEnvir(versionDir);
            if (env == null) throw new Exception("找不到 Envir: " + versionDir);
            log.AppendLine("Envir: " + env);

            string qmPath = Installer.GetQManagePath(env);
            string qfPath = Installer.GetQFunctionPath(env);
            string rootQmPath = Path.Combine(env, "QManage.txt");
            string rootQfPath = Path.Combine(env, "QFunction-0.txt");
            bool rootQmBefore = File.Exists(rootQmPath);
            bool rootQfBefore = File.Exists(rootQfPath);
            string dnlPath = Path.Combine(env, "DummyNameList.txt");
            string arPath = Path.Combine(env, "Robot_def", "AutoRunRobot.txt");
            string rmPath = Path.Combine(env, "Robot_def", "RobotManage.txt");
            string origQm = File.Exists(qmPath) ? Normalize(ReadGbk(qmPath)) : "";
            string origQf = File.Exists(qfPath) ? Normalize(ReadGbk(qfPath)) : "";
            string origDnl = File.Exists(dnlPath) ? Normalize(ReadGbk(dnlPath)) : "";
            log.AppendLine("QManage: " + qmPath);
            log.AppendLine("QFunction: " + qfPath);

            // 清掉可能存在的旧安装，保证 selftest 可重复
            if (Installer.IsInstalled(env))
            {
                Installer.Uninstall(versionDir);
                log.AppendLine("已先卸载旧安装");
            }

            AppSettings s = AppSettings.CreateDefault();
            s.VersionPath = versionDir;
            InstallResult r = Installer.Install(versionDir, s);
            log.AppendLine("安装: " + r.Message.Replace("\n", " | "));
            log.AppendLine("定时器: " + r.TimerId.ToString());
            log.AppendLine("个人标识: " + r.PersonalFlagId.ToString());
            log.AppendLine("自动换装列表: " + r.AutoWearInfo);
            log.AppendLine("备份: " + r.BackupDir);

            string idir = r.InstallDir;
            Check(log, failures, Directory.Exists(r.BackupDir), "首次安装备份目录存在");
            string backQm = Path.Combine(r.BackupDir, Installer.RelativeToEnvir(env, qmPath));
            if (File.Exists(backQm))
                Check(log, failures, Normalize(ReadGbk(backQm) ?? "") == origQm, "备份里的 QManage 是安装前原文件");
            else
                Check(log, failures, origQm.Length == 0, "原本没有 QManage 时不伪造备份");
            string backQf = Path.Combine(r.BackupDir, Installer.RelativeToEnvir(env, qfPath));
            if (File.Exists(backQf))
                Check(log, failures, Normalize(ReadGbk(backQf) ?? "") == origQf, "备份里的 QFunction 是安装前原文件");
            else
                Check(log, failures, origQf.Length == 0, "原本没有 QFunction 时不伪造备份");
            if (!string.Equals(Path.GetFullPath(qmPath), Path.GetFullPath(rootQmPath), StringComparison.OrdinalIgnoreCase))
                Check(log, failures, rootQmBefore || !File.Exists(rootQmPath), "真实 QManage 在子目录时没有在根目录误建文件");
            if (!string.Equals(Path.GetFullPath(qfPath), Path.GetFullPath(rootQfPath), StringComparison.OrdinalIgnoreCase))
                Check(log, failures, rootQfBefore || !File.Exists(rootQfPath), "真实 QFunction 在子目录时没有在根目录误建文件");
            string[] expected = new string[] {
                "假人登录.txt", "假人AI.txt", "假人地图.txt", "假人回收.txt", "假人保存装备.txt", "假人职业.txt",
                "喊话内容.txt", "安装标记.txt", "保存配置.xml",
                Path.Combine("假人数据", "个人数据Save.txt"),
                Path.Combine("自定义功能", "捡取触发.txt"), Path.Combine("自定义功能", "假人充值.txt")
            };
            foreach (string rel in expected)
                Check(log, failures, File.Exists(Path.Combine(idir, rel)), "文件存在: " + rel);

            string[] encodedNames = new string[] { "假人登录.txt", "假人AI.txt", "假人地图.txt", "假人回收.txt", "假人保存装备.txt" };
            foreach (string name in encodedNames)
            {
                string p = Path.Combine(idir, name);
                if (!File.Exists(p)) continue;
                byte[] raw = File.ReadAllBytes(p);
                string text = Encoding.GetEncoding(936).GetString(raw);
                Check(log, failures, raw.Length > 0, name + " 非空");
                Check(log, failures, !text.Contains("{{") && !text.Contains("}}"), name + " 无残留占位符");
                Check(log, failures, text.Contains("\r\n"), name + " 使用 CRLF 行尾");
                Check(log, failures, !text.Contains("\uFFFD"), name + " GBK 解码无乱码");
            }

            string login = ReadGbk(Path.Combine(idir, "假人登录.txt")) ?? "";
            Check(log, failures, login.Contains("[@假人登录]"), "登录标签");
            Check(log, failures, login.Contains("[@假人AI]") && login.Contains("[@假人下图触发]"), "登录文件含调度标签");
            Check(log, failures, login.Contains("DELAYGOTO <$STR(P90)> @假人AI") && login.Contains("DELAYGOTO <$STR(P91)> @假人下图触发"), "重新调度");
            Check(log, failures, login.Contains("假人AI执行") && login.Contains("假人地图.txt] @假人选择地图"), "跨文件调用");
            Check(log, failures, login.Contains("CREATEFILE") && login.Contains("SETDUMMYCONFIGFILENAME"), "生成/加载假人配置");
            Check(log, failures, login.Contains("MAPMOVE") && login.Contains("GotoNow"), "回城顺序");
            Check(log, failures, login.Contains("CHECK [555] 0") && login.Contains("SET [555] 1"), "登录初始化个人标识");

            string ai = ReadGbk(Path.Combine(idir, "假人AI.txt")) ?? "";
            Check(log, failures, ai.Contains("[@假人AI执行]") && !ai.Contains("[@假人AI]"), "AI 文件只含执行标签");
            Check(log, failures, !ai.Contains("DELAYGOTO"), "AI 文件不再自行调度");
            string maps = ReadGbk(Path.Combine(idir, "假人地图.txt")) ?? "";
            Check(log, failures, maps.Contains("[@假人选择地图]") && !maps.Contains("[@假人下图触发]"), "地图文件只含选择标签");
            Check(log, failures, !maps.Contains("DELAYGOTO"), "地图文件不再自行调度");
            string recycle = ReadGbk(Path.Combine(idir, "假人回收.txt")) ?? "";
            Check(log, failures, recycle.Contains("ISDUMMY") && recycle.Contains("GMEXECUTE ClearBag"), "回收脚本带 ISDUMMY");
            string save = ReadGbk(Path.Combine(idir, "假人保存装备.txt")) ?? "";
            Check(log, failures, save.Contains("[@保存装备]") && save.Contains("UseItems13="), "保存装备脚本");
            int wearProblems = 0;
            foreach (string wearFile in Directory.GetFiles(Path.Combine(idir, "假人穿戴"), "*.txt", SearchOption.AllDirectories))
            {
                string w = ReadGbk(wearFile) ?? "";
                List<string> miss = MissingLocalGoto(w);
                wearProblems += miss.Count;
            }
            Check(log, failures, wearProblems == 0, "穿戴脚本没有缺失的 @保存xxx数据 标签");
            int wearSeries = 0;
            int activeAllJobs = 0;
            foreach (string wearFile in Directory.GetFiles(Path.Combine(idir, "假人穿戴"), "穿戴*系列.txt", SearchOption.TopDirectoryOnly))
            {
                string w = ReadGbk(wearFile) ?? "";
                wearSeries++;
                if (Regex.IsMatch(w, @"(?m)^\s*;DELAYGOTO\s+\d+\s+@(?:法师|道士)替换")) continue;
                if (Regex.IsMatch(w, @"(?m)^DELAYGOTO\s+\d+\s+@法师替换") &&
                    Regex.IsMatch(w, @"(?m)^DELAYGOTO\s+\d+\s+@道士替换")) activeAllJobs++;
            }
            Check(log, failures, wearSeries >= 15 && activeAllJobs == wearSeries, "战士/法师/道士换装分支均已启用");

            string qm = Normalize(ReadGbk(qmPath) ?? "");
            Check(log, failures, qm.Contains(Installer.BEGIN) && qm.Contains(Installer.END), "QManage 标记");
            Check(log, failures, qm.Contains("#CALL [\\假人控制台\\假人登录.txt] @假人登录"), "QManage 登录调用");
            Check(log, failures, qm.Contains("[@OnTimer" + r.TimerId + "]"), "QManage 回收定时器");
            string qf = Normalize(ReadGbk(qfPath) ?? "");
            Check(log, failures, qf.Contains(Installer.BEGIN) && qf.Contains("自定义功能\\捡取触发.txt"), "QFunction 拾取调用");
            string ar = Normalize(ReadGbk(arPath) ?? "");
            Check(log, failures, ar.Contains("#AutoRun NPC SEC " + s.SpawnInterval + " @" + Installer.RobotLabel), "AutoRunRobot 触发");
            string rm = Normalize(ReadGbk(rmPath) ?? "");
            Check(log, failures, rm.Contains("[@" + Installer.RobotLabel + "]") && rm.Contains("DUMMYLOGON " + s.SpawnMap), "RobotManage 上线");
            string dnl = Normalize(ReadGbk(dnlPath) ?? "");
            Check(log, failures, dnl.Contains(Embedded.DummyNames[0]), "DummyNameList 名称");

            Check(log, failures, login.Contains("AttackMode=5") && !login.Contains("AttatckMode"), "AttackMode 拼写正确");
            string recharge = ReadGbk(Path.Combine(idir, "自定义功能", "假人充值.txt")) ?? "";
            Check(log, failures, recharge.Contains("[37]") && recharge.Contains("G259") &&
                !recharge.Contains("__RECHARGE"), "充值编号占位符已替换为默认值");

            // 重装不清数据：先往个人数据和自定义文件里写标记，重装后应保留
            string personalSave = Path.Combine(idir, "假人数据", "个人数据Save.txt");
            File.AppendAllText(personalSave, "SELFTEST-SENTINEL", Encoding.GetEncoding(936));
            File.AppendAllText(Path.Combine(idir, "自定义功能", "假人充值.txt"), "\r\n;SELFTEST-CUSTOM", Encoding.GetEncoding(936));

            // 再次安装（测试覆盖/幂等、清理旧块）
            InstallResult r2 = Installer.Install(versionDir, s);
            Check(log, failures, (ReadGbk(personalSave) ?? "").Contains("SELFTEST-SENTINEL"), "重装不清个人数据Save");
            Check(log, failures, (ReadGbk(Path.Combine(idir, "自定义功能", "假人充值.txt")) ?? "").Contains("SELFTEST-CUSTOM"), "重装不覆盖自定义功能文件");
            Check(log, failures, Directory.Exists(Path.Combine(r2.BackupDir, "假人控制台_旧版")), "重装备份了旧假人控制台目录");
            Check(log, failures, r2.TimerId == r.TimerId, "重复安装时定时器编号保持稳定");
            string qm2 = Normalize(ReadGbk(qmPath) ?? "");
            // QManage 有两块：@Login 里的登录调用，以及文件末尾的回收定时器。
            Check(log, failures, CountOf(qm2, Installer.BEGIN) == 2 && CountOf(qm2, Installer.END) == 2, "重复安装 QManage 只有登录/定时器两块标记");
            string qf2 = Normalize(ReadGbk(qfPath) ?? "");
            Check(log, failures, CountOf(qf2, Installer.BEGIN) == 1, "重复安装只有一个 QFunction 标记块");
            Check(log, failures, qm2.Contains("#CALL [\\假人控制台\\假人登录.txt] @假人登录"), "重复安装后登录调用");
            string dnl2 = Normalize(ReadGbk(dnlPath) ?? "");
            Check(log, failures, dnl2.Contains(Embedded.DummyNames[0]), "重复安装后名称");

            // 卸载并确认恢复
            string un = Installer.Uninstall(versionDir);
            log.AppendLine("卸载: " + un.Replace("\n", " | "));
            Check(log, failures, !Directory.Exists(idir), "卸载删除模块目录");
            string qm3 = Normalize(ReadGbk(qmPath) ?? "");
            string qf3 = Normalize(ReadGbk(qfPath) ?? "");
            string ar3 = Normalize(ReadGbk(arPath) ?? "");
            string rm3 = Normalize(ReadGbk(rmPath) ?? "");
            string dnl3 = Normalize(ReadGbk(dnlPath) ?? "");
            Check(log, failures, !qm3.Contains(Installer.BEGIN) && !qm3.Contains("假人控制台\\假人登录.txt"), "卸载清理 QManage");
            Check(log, failures, !qf3.Contains(Installer.BEGIN) && !qf3.Contains("假人控制台\\自定义功能"), "卸载清理 QFunction");
            Check(log, failures, !ar3.Contains(Installer.BEGIN), "卸载清理 AutoRunRobot");
            Check(log, failures, !rm3.Contains(Installer.BEGIN), "卸载清理 RobotManage");
            // QManage 原文件是历史遗留的 \r\r\n 混用行尾；工具写回时统一成 CRLF 并去掉纯空行差异，
            // 因此这里比对去掉空行后的有效指令，确认指令没有丢失。
            Check(log, failures, Semantic(qm3) == Semantic(origQm), "QManage 指令内容恢复一致");
            Check(log, failures, qf3 == origQf, "QFunction 内容恢复一致");
            if (origDnl.Length > 0) Check(log, failures, dnl3 == origDnl, "DummyNameList 恢复原始");
            else Check(log, failures, !File.Exists(dnlPath), "DummyNameList 原本不存在则删除");
            Check(log, failures, Directory.Exists(Path.Combine(env, "_假人控制台备份")), "保留备份目录");

            log.AppendLine();
            if (failures.Count == 0)
            {
                log.AppendLine("自测结果: 全部通过");
            }
            else
            {
                log.AppendLine("自测结果: 失败 " + failures.Count + " 项");
                foreach (string f in failures) log.AppendLine("  [失败] " + f);
            }
            return log.ToString();
        }

        private static void Check(StringBuilder log, List<string> failures, bool ok, string name)
        {
            log.AppendLine((ok ? "  [通过] " : "  [失败] ") + name);
            if (!ok) failures.Add(name);
        }

        private static int CountOf(string text, string needle)
        {
            int count = 0, idx = 0;
            while ((idx = text.IndexOf(needle, idx, StringComparison.Ordinal)) >= 0)
            {
                count++;
                idx += needle.Length;
            }
            return count;
        }

        private static string Semantic(string text)
        {
            StringBuilder sb = new StringBuilder();
            foreach (string line in Normalize(text).Split('\n'))
            {
                string t = line.TrimEnd('\r').Trim();
                if (t.Length == 0) continue;
                sb.Append(t).Append('\n');
            }
            return sb.ToString();
        }

        private static List<string> MissingLocalGoto(string text)
        {
            HashSet<string> defined = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (Match m in Regex.Matches(text, @"(?im)^\s*\[@([^\]\r\n]+)\]"))
                defined.Add(m.Groups[1].Value.Trim());
            List<string> missing = new List<string>();
            foreach (string raw in text.Replace("\r\n", "\n").Replace("\r", "\n").Split('\n'))
            {
                if (raw.TrimStart().StartsWith(";")) continue;
                foreach (Match m in Regex.Matches(raw, @"(?i)\b(?:DELAYGOTO|GOTO|DELAYCALL)\b[^\r\n]*?@([^\s;]+)"))
                {
                    string label = m.Groups[1].Value.Trim();
                    if (label.Length == 0 || label.IndexOf('<') >= 0 || label.IndexOf('$') >= 0) continue;
                    if (!defined.Contains(label) && !missing.Contains(label)) missing.Add(label);
                }
            }
            return missing;
        }
    }
}
