# GOM 假人控制台

创始人：苦瓜

当前版本 v1.9。源码在 `src/`，推送到 main 后 GitHub Actions 会在 Windows 上用 .NET Framework csc（x86）编译，并在假 MirServer 目录上跑 `--selftest`，编译好的 `假人控制台.exe` 在 Actions 的 Artifacts 里下载。

图标以 base64 文本存放在 `假人控制台.ico.base64.txt`，编译时自动还原。
