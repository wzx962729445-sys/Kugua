using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace FakeConsole
{
    public class MainForm : Form
    {
        private const string VersionLabel = "v1.9";
        private AppSettings settings;
        private string currentEnvir;

        private Panel headerPanel, navPanel, contentHost;
        private Panel pageBasic, pageMaps, pageExt, pageHelp, pageAbout;
        private UiButton[] navButtons;
        private int pageIndex;
        private Bitmap brandIcon;
        private TextBox txtVersionDir;
        private Label lblStatus, lblInstalled, lblHint, lblDirty;
        // 有未写入版本的修改时为 true；载入设置/切换版本时抑制置位。
        private bool dirty = false;
        private bool suppressDirty = false;
        private Button btnChooseDir;
        private UiButton btnSave, btnUninstall;

        // 基本配置
        private RadioButton rbLoginOn, rbLoginOff;
        private TextBox txtSpawnMap, txtSpawnX1, txtSpawnX2, txtSpawnY1, txtSpawnY2;
        private TextBox txtCityMap, txtCityX1, txtCityX2, txtCityY1, txtCityY2;
        private TextBox txtCount, txtSpawnInterval, txtStartLevel, txtStartRebirth, txtMapChance;
        private TextBox txtRunMin, txtRunMax, txtMapMin, txtMapMax, txtClearBag;
        private CheckBox chkMale, chkFemale, chkWarrior, chkWizard, chkTaoist;
        private CheckBox chkWelfare, chkRandomMove, chkAutoRevive, chkMapGrind;
        private Button btnWelfareText;

        // 职业、装备与技能切换
        private UiButton[] jobButtons = new UiButton[3];
        private UiButton[,] viewButtons = new UiButton[3, 2];
        private Panel[] jobPanels = new Panel[3];
        private Panel[,] viewPanels = new Panel[3, 2];
        private int selectedJobIndex = 0;
        private int[] selectedView = new int[3];
        private ListView[] lvEquip = new ListView[3];
        private ListView[] lvSkill = new ListView[3];

        // 数据库
        private TextBox txtSearch, txtManual;
        private ListBox lstDb;
        private CheckBox chkItemMode, chkSkillMode;
        private Button btnLoadDb, btnAddManual;
        private UiButton btnAllItems;
        private Label lblDbSource;
        private FlowLayoutPanel catPanel;
        private List<string> dbItems = new List<string>();
        private Dictionary<string, int> dbItemModes = new Dictionary<string, int>(StringComparer.Ordinal);
        private List<string> dbSkills = new List<string>();
        private List<Button> categoryButtons = new List<Button>();
        private int selectedCategory = -1;
        private bool categoryFilterReady = false;
        private string dbSummaryText = "未加载";
        private Color dbSummaryColor = UiTheme.Muted;
        private string lastDbError = "";

        // 下图打怪
        private DarkListView lvMaps;
        private Button btnMapAdd, btnMapEdit, btnMapDel;

        // 扩展功能
        private CheckBox chkAutoRecycle, chkAutoEquip, chkAutoRecharge, chkRandomChat;
        private TextBox txtRecycleTimer;
        private TextBox txtPersonalFlag;
        private TextBox txtRechargeFlag;
        private TextBox txtRechargeGlobalVar;
        private TextBox txtChat;
        private UiButton btnWearList;

        public MainForm()
        {
            settings = AppSettings.LoadXml(AppSettings.ConfigPath);
            if (settings == null) settings = AppSettings.CreateDefault();
            AppSettings.Normalize(settings);
            try
            {
                Icon appIcon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
                if (appIcon != null)
                {
                    this.Icon = appIcon;
                    try
                    {
                        using (Icon sized = new Icon(appIcon, new Size(64, 64)))
                            brandIcon = sized.ToBitmap();
                    }
                    catch { brandIcon = appIcon.ToBitmap(); }
                }
            }
            catch { }
            InitializeComponent();
            HookDirtyHandlers(this);
            this.DoubleBuffered = true;
            UiTheme.ApplyDarkTitleBar(this);
            LoadUiFromSettings();
            if (!string.IsNullOrEmpty(settings.VersionPath) && Directory.Exists(settings.VersionPath))
                SetVersion(settings.VersionPath, true);
            else
                UpdateStatus();
        }

        private static Label AddLabel(Control p, string text, int x, int y, int w)
        {
            Label l = new Label();
            l.Text = text;
            l.AutoSize = false;
            l.SetBounds(x, y, w, 20);
            l.TextAlign = ContentAlignment.MiddleLeft;
            l.ForeColor = UiTheme.Text;
            l.BackColor = Color.Transparent;
            p.Controls.Add(l);
            return l;
        }

        private static TextBox AddText(Control p, int x, int y, int w, string val)
        {
            TextBox t = new TextBox();
            t.SetBounds(x, y, w, 23);
            t.Text = val ?? "";
            p.Controls.Add(t);
            UiTheme.FrameInput(p, t);
            return t;
        }

        private static UiButton AddButton(Control p, string text, int x, int y, int w, int h, EventHandler click)
        {
            UiButton b = new UiButton();
            b.Text = text;
            b.SetBounds(x, y, w, h);
            b.Kind = UiButtonKind.Secondary;
            b.Font = UiTheme.BodyFont;
            if (click != null) b.Click += click;
            p.Controls.Add(b);
            return b;
        }

        private static GoldCard AddCard(Control p, string title, int x, int y, int w, int h)
        {
            GoldCard card = new GoldCard();
            card.Text = title;
            card.SetBounds(x, y, w, h);
            p.Controls.Add(card);
            return card;
        }

        private void InitializeComponent()
        {
            this.Text = "GOM · 假人控制台 " + VersionLabel + " · 暗金典藏版";
            this.ClientSize = new Size(1240, 828);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(1256, 800);
            this.Font = UiTheme.BodyFont;
            this.BackColor = UiTheme.Background;
            this.ForeColor = UiTheme.Text;
            this.AutoScaleMode = AutoScaleMode.Dpi;

            headerPanel = new BufferedPanel();
            headerPanel.SetBounds(0, 0, 1240, 64);
            headerPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            headerPanel.BackColor = UiTheme.HeaderStart;
            headerPanel.Paint += OnHeaderPaint;
            this.Controls.Add(headerPanel);

            navPanel = new BufferedPanel();
            navPanel.SetBounds(0, 64, 1240, 44);
            navPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            navPanel.BackColor = UiTheme.SurfaceDeep;
            navPanel.Paint += delegate(object sender, PaintEventArgs e)
            {
                using (Pen p = new Pen(Color.FromArgb(70, 54, 32), 1f))
                    e.Graphics.DrawLine(p, 0, navPanel.Height - 1, navPanel.Width, navPanel.Height - 1);
            };
            this.Controls.Add(navPanel);

            string[] navText = new string[] { "基本配置", "下图打怪", "扩展功能", "设置说明", "关于我们" };
            navButtons = new UiButton[navText.Length];
            for (int i = 0; i < navText.Length; i++)
            {
                int index = i;
                UiButton nb = new UiButton();
                nb.Text = navText[i];
                nb.Kind = UiButtonKind.Nav;
                nb.CornerRadius = 9;
                nb.Font = UiTheme.NavFont;
                nb.SetBounds(16 + i * 112, 6, 104, 32);
                nb.Click += delegate(object sender, EventArgs e) { ShowPage(index); };
                navPanel.Controls.Add(nb);
                navButtons[i] = nb;
            }

            contentHost = new BufferedPanel();
            contentHost.SetBounds(8, 116, 1224, 624);
            contentHost.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            contentHost.BackColor = UiTheme.Background;
            this.Controls.Add(contentHost);

            pageBasic = NewPage();
            pageMaps = NewPage();
            pageExt = NewPage();
            pageHelp = NewPage();
            pageAbout = NewPage();
            pageBasic.AutoScroll = true;
            pageHelp.AutoScroll = true;
            contentHost.Controls.Add(pageAbout);
            contentHost.Controls.Add(pageHelp);
            contentHost.Controls.Add(pageExt);
            contentHost.Controls.Add(pageMaps);
            contentHost.Controls.Add(pageBasic);

            BuildBasicPage();
            BuildMapsPage();
            BuildExtPage();
            BuildHelpPage();
            BuildAboutPage();

            Panel bottom = new BufferedPanel();
            bottom.SetBounds(0, 748, 1240, 80);
            bottom.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            bottom.BackColor = UiTheme.SurfaceDeep;
            bottom.Paint += delegate(object sender, PaintEventArgs e)
            {
                using (LinearGradientBrush line = new LinearGradientBrush(new Point(0, 0), new Point(bottom.Width, 0),
                    Color.FromArgb(0, 214, 168, 92), Color.FromArgb(130, 181, 141, 77)))
                    e.Graphics.DrawLine(new Pen(line, 1f), 0, 0, bottom.Width, 0);
            };
            this.Controls.Add(bottom);
            Label dirLabel = AddLabel(bottom, "版本目录:", 10, 14, 60);
            dirLabel.ForeColor = UiTheme.Muted;
            txtVersionDir = AddText(bottom, 76, 10, 360, "");
            btnChooseDir = AddButton(bottom, "选择版本目录", 442, 8, 110, 28, OnChooseDir);
            // 保存/卸载常驻底部栏，四个页面都能点，不用切回基本配置。
            btnSave = AddButton(bottom, "保存并写入版本", 560, 8, 136, 28, OnSave);
            btnSave.Kind = UiButtonKind.Primary;
            btnSave.Font = UiTheme.BodyBoldFont;
            btnSave.CornerRadius = 9;
            btnUninstall = AddButton(bottom, "卸载假人", 702, 8, 96, 28, OnUninstall);
            btnUninstall.Kind = UiButtonKind.Danger;
            btnUninstall.CornerRadius = 9;
            lblStatus = AddLabel(bottom, "状态: 未选择版本", 806, 14, 420);
            lblStatus.ForeColor = UiTheme.DangerText;
            lblHint = AddLabel(bottom, "提示：保存并写入版本会先备份原文件，再写入假人脚本；卸载假人会移除假人模块和 QManage/QFunction/Robot 里的假人片段。", 10, 46, 900);
            lblHint.ForeColor = UiTheme.Muted;
            lblDirty = AddLabel(bottom, "", 920, 46, 300);
            lblDirty.TextAlign = ContentAlignment.MiddleRight;
            lblDirty.ForeColor = UiTheme.DangerText;
            lblDirty.Font = UiTheme.BodyBoldFont;
            ShowPage(0);
            this.FormClosing += OnFormClosing;
        }

        private Panel NewPage()
        {
            Panel p = new BufferedPanel();
            p.Dock = DockStyle.Fill;
            p.BackColor = UiTheme.Background;
            p.AutoScroll = true;
            p.Visible = false;
            return p;
        }

        private void ShowPage(int index)
        {
            if (index < 0 || index > 4) return;
            pageIndex = index;
            Panel[] pages = new Panel[] { pageBasic, pageMaps, pageExt, pageHelp, pageAbout };
            for (int i = 0; i < pages.Length; i++) pages[i].Visible = (i == index);
            for (int i = 0; i < navButtons.Length; i++)
            {
                bool active = (i == index);
                navButtons[i].Active = active;
                navButtons[i].Font = active ? UiTheme.NavActiveFont : UiTheme.NavFont;
            }
        }

        private void OnHeaderPaint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle rect = headerPanel.ClientRectangle;
            using (LinearGradientBrush bg = new LinearGradientBrush(rect, UiTheme.HeaderStart, UiTheme.HeaderEnd, 8f))
                g.FillRectangle(bg, rect);

            // 右侧暗金余晖和星环，增加暗黑游戏质感。
            using (SolidBrush glow = new SolidBrush(Color.FromArgb(22, 236, 184, 102)))
            {
                g.FillEllipse(glow, rect.Width - 310, -150, 370, 260);
                g.FillEllipse(glow, rect.Width - 202, 28, 160, 120);
            }
            using (Pen ring = new Pen(Color.FromArgb(30, 225, 183, 112), 1f))
            {
                g.DrawEllipse(ring, headerPanel.Width - 288, -146, 272, 272);
                g.DrawEllipse(ring, headerPanel.Width - 247, -105, 190, 190);
            }
            using (Pen underGlow = new Pen(Color.FromArgb(28, 211, 172, 104), 1f))
                g.DrawLine(underGlow, headerPanel.Width - 460, 63, headerPanel.Width, 63);

            using (SolidBrush iconGlow = new SolidBrush(Color.FromArgb(34, 245, 193, 108)))
                g.FillEllipse(iconGlow, 7, -5, 62, 72);
            if (brandIcon != null)
            {
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.DrawImage(brandIcon, new Rectangle(16, 10, 44, 44));
            }
            else
            {
                RectangleF badge = new RectangleF(16, 10, 44, 44);
                using (GraphicsPath badgePath = UiTheme.RoundedRect(badge, 10))
                {
                    using (LinearGradientBrush badgeBrush = new LinearGradientBrush(badge,
                        Color.FromArgb(44, 34, 20), Color.FromArgb(10, 11, 14), 90f))
                        g.FillPath(badgeBrush, badgePath);
                    using (Pen pen = new Pen(UiTheme.HeaderBadgeBorder, 1f))
                        g.DrawPath(pen, badgePath);
                }
                TextRenderer.DrawText(g, "假", UiTheme.HeaderTitleFont,
                    new Rectangle(16, 10, 44, 44), UiTheme.GoldPale,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
            }

            Size gomSize = TextRenderer.MeasureText(g, "GOM", UiTheme.HeaderLatinFont,
                new Size(300, 60), TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
            TextRenderer.DrawText(g, "GOM", UiTheme.HeaderLatinFont, new Point(72, 0),
                UiTheme.GoldBright, TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
            float diamondX = 72 + gomSize.Width + 13;
            UiTheme.DrawDiamond(g, diamondX, 19f, 3.4f, Color.FromArgb(205, 224, 184, 114));
            TextRenderer.DrawText(g, "假人控制台", UiTheme.HeaderTitleFont, new Point((int)(diamondX + 11), 5),
                UiTheme.Text, TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
            TextRenderer.DrawText(g, "创始人：苦瓜 · 版本化配置与一键写入", UiTheme.HeaderSubtitleFont, new Point(74, 37),
                UiTheme.HeaderSubtitle, TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);

            Size labelSize = TextRenderer.MeasureText(g, "暗金典藏", UiTheme.HeaderSubtitleFont,
                new Size(200, 40), TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
            Size vSize = TextRenderer.MeasureText(g, VersionLabel, UiTheme.HeaderBadgeFont,
                new Size(200, 40), TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
            int badgeW = vSize.Width + 32;
            Rectangle pill = new Rectangle(headerPanel.Width - 18 - badgeW, 18, badgeW, 28);
            TextRenderer.DrawText(g, "暗金典藏", UiTheme.HeaderSubtitleFont,
                new Rectangle(pill.Left - labelSize.Width - 14, 20, labelSize.Width, 24),
                Color.FromArgb(183, 160, 122), TextFormatFlags.Right | TextFormatFlags.VerticalCenter |
                TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
            using (GraphicsPath pillPath = UiTheme.RoundedRect(pill, 8))
            {
                using (LinearGradientBrush pillBrush = new LinearGradientBrush(pill,
                    Color.FromArgb(43, 32, 18), Color.FromArgb(19, 15, 10), 90f))
                    g.FillPath(pillBrush, pillPath);
                using (Pen pen = new Pen(UiTheme.HeaderBadgeBorder, 1f)) g.DrawPath(pen, pillPath);
                using (Pen inner = new Pen(Color.FromArgb(70, 179, 137, 79), 1f))
                    g.DrawRectangle(inner, pill.X + 3, pill.Y + 3, pill.Width - 7, pill.Height - 7);
            }
            TextRenderer.DrawText(g, VersionLabel, UiTheme.HeaderBadgeFont, pill, UiTheme.GoldBright,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);

            using (LinearGradientBrush accent = new LinearGradientBrush(
                new Point(0, headerPanel.Height - 2), new Point(headerPanel.Width, headerPanel.Height - 2),
                Color.FromArgb(65, 143, 108, 58), Color.FromArgb(175, 218, 172, 99)))
            using (Pen accentPen = new Pen(accent, 1.5f))
                g.DrawLine(accentPen, 0, headerPanel.Height - 2, headerPanel.Width, headerPanel.Height - 2);
        }

        private void BuildBasicPage()
        {
            // 左列
            GoldCard gbLogin = AddCard(pageBasic, "假人登录", 10, 8, 290, 52);
            rbLoginOn = new GoldRadioButton(); rbLoginOn.Text = "开启"; rbLoginOn.SetBounds(76, 20, 60, 22); rbLoginOn.Checked = true;
            rbLoginOff = new GoldRadioButton(); rbLoginOff.Text = "关闭"; rbLoginOff.SetBounds(160, 20, 60, 22);
            gbLogin.Controls.Add(rbLoginOn); gbLogin.Controls.Add(rbLoginOff);

            GoldCard gbSpawn = AddCard(pageBasic, "假人出生地图", 10, 68, 290, 108);
            AddLabel(gbSpawn, "地图:", 14, 24, 40);
            txtSpawnMap = AddText(gbSpawn, 56, 22, 70, "3");
            AddLabel(gbSpawn, "坐标X1", 14, 50, 54);
            txtSpawnX1 = AddText(gbSpawn, 68, 48, 52, "324");
            AddLabel(gbSpawn, "—", 122, 50, 14);
            AddLabel(gbSpawn, "X2", 136, 50, 24);
            txtSpawnX2 = AddText(gbSpawn, 160, 48, 52, "340");
            AddLabel(gbSpawn, "坐标Y1", 14, 76, 54);
            txtSpawnY1 = AddText(gbSpawn, 68, 74, 52, "323");
            AddLabel(gbSpawn, "—", 122, 76, 14);
            AddLabel(gbSpawn, "Y2", 136, 76, 24);
            txtSpawnY2 = AddText(gbSpawn, 160, 74, 52, "339");

            GoldCard gbCity = AddCard(pageBasic, "假人活动主城", 10, 184, 290, 108);
            AddLabel(gbCity, "地图:", 14, 24, 40);
            txtCityMap = AddText(gbCity, 56, 22, 70, "3");
            AddLabel(gbCity, "坐标X1", 14, 50, 54);
            txtCityX1 = AddText(gbCity, 68, 48, 52, "324");
            AddLabel(gbCity, "—", 122, 50, 14);
            AddLabel(gbCity, "X2", 136, 50, 24);
            txtCityX2 = AddText(gbCity, 160, 48, 52, "340");
            AddLabel(gbCity, "坐标Y1", 14, 76, 54);
            txtCityY1 = AddText(gbCity, 68, 74, 52, "323");
            AddLabel(gbCity, "—", 122, 76, 14);
            AddLabel(gbCity, "Y2", 136, 76, 24);
            txtCityY2 = AddText(gbCity, 160, 74, 52, "339");

            GoldCard gbRun = AddCard(pageBasic, "运行参数", 10, 300, 290, 252);
            int y = 28;
            AddLabel(gbRun, "假人数量:", 12, y, 80);
            txtCount = AddText(gbRun, 94, y - 2, 70, "30");
            AddLabel(gbRun, "上线间隔:", 12, y + 27, 80);
            txtSpawnInterval = AddText(gbRun, 94, y + 25, 70, "3");
            AddLabel(gbRun, "秒", 170, y + 27, 20);
            AddLabel(gbRun, "初始等级:", 12, y + 54, 80);
            txtStartLevel = AddText(gbRun, 94, y + 52, 70, "50");
            AddLabel(gbRun, "初始转生:", 12, y + 81, 80);
            txtStartRebirth = AddText(gbRun, 94, y + 79, 70, "0");
            AddLabel(gbRun, "下图几率:", 12, y + 108, 80);
            txtMapChance = AddText(gbRun, 94, y + 106, 70, "10");
            AddLabel(gbRun, "%", 170, y + 108, 20);
            AddLabel(gbRun, "跑动间隔:", 12, y + 135, 80);
            txtRunMin = AddText(gbRun, 94, y + 133, 70, "10000");
            AddLabel(gbRun, "—", 170, y + 135, 14);
            txtRunMax = AddText(gbRun, 186, y + 133, 70, "50000");
            AddLabel(gbRun, "下图间隔:", 12, y + 162, 80);
            txtMapMin = AddText(gbRun, 94, y + 160, 70, "100000");
            AddLabel(gbRun, "—", 170, y + 162, 14);
            txtMapMax = AddText(gbRun, 186, y + 160, 70, "300000");
            AddLabel(gbRun, "清理包裹:", 12, y + 189, 80);
            txtClearBag = AddText(gbRun, 94, y + 187, 70, "10");

            // 中列：职业、装备与技能（圆角切换，不再使用系统页签）
            GoldCard jobHost = AddCard(pageBasic, "职业装备与技能", 312, 8, 520, 430);
            Label jobLabel = AddLabel(jobHost, "职业", 16, 34, 40);
            jobLabel.ForeColor = UiTheme.Muted;
            jobLabel.Font = UiTheme.SmallFont;
            Label viewLabel = AddLabel(jobHost, "查看", 16, 68, 40);
            viewLabel.ForeColor = UiTheme.Muted;
            viewLabel.Font = UiTheme.SmallFont;
            for (int j = 0; j < 3; j++)
            {
                int ji = j;
                UiButton jb = new UiButton();
                jb.Text = AppSettings.JobNames[j];
                jb.Kind = UiButtonKind.Category;
                jb.CornerRadius = 8;
                jb.SetBounds(56 + j * 100, 28, 92, 30);
                jb.Click += delegate(object sender, EventArgs e) { SelectJob(ji); };
                jobHost.Controls.Add(jb);
                jobButtons[j] = jb;

                Panel jp = new Panel();
                jp.SetBounds(12, 98, 496, 286);
                jp.BackColor = UiTheme.Surface;
                jp.Visible = false;
                jobHost.Controls.Add(jp);
                jobPanels[j] = jp;

                Panel pe = new Panel();
                pe.SetBounds(0, 0, 496, 286);
                pe.BackColor = UiTheme.Surface;
                jp.Controls.Add(pe);
                Label hint = AddLabel(pe, "选中装备位置，再到右侧数据库双击物品填入", 6, 4, 480);
                hint.ForeColor = UiTheme.Muted;
                DarkListView lv = new DarkListView();
                lv.SetBounds(2, 28, 486, 252);
                lv.MultiSelect = false;
                lv.Columns.Add("装备位置", 100);
                lv.Columns.Add("状态", 60);
                lv.Columns.Add("装备名称", 322);
                lv.FitLastColumn = true;
                for (int i = 0; i < AppSettings.SlotNames.Length; i++)
                {
                    ListViewItem it = new ListViewItem(AppSettings.SlotNames[i]);
                    it.SubItems.Add("");
                    it.SubItems.Add("");
                    lv.Items.Add(it);
                }
                pe.Controls.Add(lv);
                lvEquip[j] = lv;
                viewPanels[j, 0] = pe;

                Panel ps = new Panel();
                ps.SetBounds(0, 0, 496, 286);
                ps.BackColor = UiTheme.Surface;
                ps.Visible = false;
                jp.Controls.Add(ps);
                Label hint2 = AddLabel(ps, "双击右侧技能填入；选中一行后点“清除所选”可删除", 6, 4, 480);
                hint2.ForeColor = UiTheme.Muted;
                DarkListView ls = new DarkListView();
                ls.SetBounds(2, 28, 486, 252);
                ls.MultiSelect = false;
                ls.Columns.Add("技能名称", 482);
                ls.FitLastColumn = true;
                ps.Controls.Add(ls);
                lvSkill[j] = ls;
                viewPanels[j, 1] = ps;

                for (int s = 0; s < 2; s++)
                {
                    int ss = s;
                    UiButton vb = new UiButton();
                    vb.Text = s == 0 ? "装备" : "技能";
                    vb.Kind = UiButtonKind.Category;
                    vb.CornerRadius = 8;
                    vb.SetBounds(56 + s * 100, 64, 92, 26);
                    vb.Font = UiTheme.BodyFont;
                    vb.Visible = false;
                    vb.Click += delegate(object sender, EventArgs e) { SelectView(ji, ss); };
                    jobHost.Controls.Add(vb);
                    viewButtons[j, s] = vb;
                }
            }
            AddButton(jobHost, "清除所选", 12, 392, 96, 28, delegate(object sender, EventArgs e) { ClearSelected(selectedJobIndex); });
            Label selectHint = AddLabel(jobHost, "在右侧数据库双击物品或技能，填入当前职业", 120, 396, 370);
            selectHint.ForeColor = UiTheme.Muted;
            selectHint.Font = UiTheme.SmallFont;
            SelectJob(0);

            // 功能开关
            chkWelfare = new GoldCheckBox(); chkWelfare.Text = "假人领取福利"; chkWelfare.SetBounds(312, 446, 112, 22);
            chkWelfare.BackColor = Color.Transparent;
            pageBasic.Controls.Add(chkWelfare);
            btnWelfareText = AddButton(pageBasic, "文本设置", 428, 443, 84, 26, OnWelfareText);
            chkRandomMove = new GoldCheckBox(); chkRandomMove.Text = "假人随机跑动"; chkRandomMove.SetBounds(530, 446, 112, 22);
            chkRandomMove.BackColor = Color.Transparent;
            pageBasic.Controls.Add(chkRandomMove);
            chkAutoRevive = new GoldCheckBox(); chkAutoRevive.Text = "假人自动复活"; chkAutoRevive.SetBounds(312, 474, 112, 22);
            chkAutoRevive.Enabled = false;
            chkAutoRevive.BackColor = Color.Transparent;
            pageBasic.Controls.Add(chkAutoRevive);
            chkMapGrind = new GoldCheckBox(); chkMapGrind.Text = "假人下图打怪"; chkMapGrind.SetBounds(530, 474, 112, 22);
            chkMapGrind.BackColor = Color.Transparent;
            pageBasic.Controls.Add(chkMapGrind);

            Label gl = AddLabel(pageBasic, "开放性别:", 312, 506, 62);
            chkMale = new GoldCheckBox(); chkMale.Text = "男"; chkMale.SetBounds(380, 504, 44, 22); chkMale.BackColor = Color.Transparent; pageBasic.Controls.Add(chkMale);
            chkFemale = new GoldCheckBox(); chkFemale.Text = "女"; chkFemale.SetBounds(430, 504, 44, 22); chkFemale.BackColor = Color.Transparent; pageBasic.Controls.Add(chkFemale);
            Label jl = AddLabel(pageBasic, "开放职业:", 490, 506, 62);
            chkWarrior = new GoldCheckBox(); chkWarrior.Text = "战士"; chkWarrior.SetBounds(552, 504, 62, 22); chkWarrior.BackColor = Color.Transparent; pageBasic.Controls.Add(chkWarrior);
            chkWizard = new GoldCheckBox(); chkWizard.Text = "法师"; chkWizard.SetBounds(616, 504, 62, 22); chkWizard.BackColor = Color.Transparent; pageBasic.Controls.Add(chkWizard);
            chkTaoist = new GoldCheckBox(); chkTaoist.Text = "道士"; chkTaoist.SetBounds(680, 504, 62, 22); chkTaoist.BackColor = Color.Transparent; pageBasic.Controls.Add(chkTaoist);

            lblInstalled = AddLabel(pageBasic, "未安装", 448, 580, 120);
            lblInstalled.ForeColor = UiTheme.DangerText;
            lblInstalled.Font = UiTheme.BodyBoldFont;

            // 右列：数据库
            GoldCard gbDb = AddCard(pageBasic, "版本数据库（Mud2\\DB\\HeroDB.MDB）", 845, 8, 370, 600);
            AddLabel(gbDb, "游戏数据库", 10, 22, 100);
            txtSearch = AddText(gbDb, 10, 44, 196, "");
            txtSearch.TextChanged += delegate(object sender, EventArgs e) { RefreshDbList(); };
            txtSearch.KeyDown += delegate(object sender, KeyEventArgs e)
            {
                if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; RefreshDbList(); }
            };
            Button btnFind = AddButton(gbDb, "查找", 212, 42, 58, 26, OnFindDb);
            lstDb = new DarkListBox();
            lstDb.SetBounds(10, 72, 212, 312);
            gbDb.Controls.Add(lstDb);
            lstDb.DoubleClick += OnDbDoubleClick;
            chkItemMode = new GoldCheckBox(); chkItemMode.Text = "物品"; chkItemMode.SetBounds(10, 390, 58, 22); chkItemMode.Checked = true; chkItemMode.BackColor = Color.Transparent; gbDb.Controls.Add(chkItemMode);
            chkSkillMode = new GoldCheckBox(); chkSkillMode.Text = "技能"; chkSkillMode.SetBounds(72, 390, 58, 22); chkSkillMode.BackColor = Color.Transparent; gbDb.Controls.Add(chkSkillMode);
            chkItemMode.Click += OnDbModeClick;
            chkSkillMode.Click += OnDbModeClick;
            btnLoadDb = AddButton(gbDb, "加载", 136, 388, 60, 26, OnLoadDb);
            txtManual = AddText(gbDb, 10, 426, 150, "");
            btnAddManual = AddButton(gbDb, "添加", 166, 424, 56, 26, OnAddManual);
            lblDbSource = AddLabel(gbDb, "未加载", 10, 458, 350);
            lblDbSource.ForeColor = UiTheme.Muted;
            Label catLabel = AddLabel(gbDb, "物品分类（点分类筛选，同时选中装备位）", 10, 480, 345);
            catLabel.ForeColor = UiTheme.Muted;
            catPanel = new FlowLayoutPanel();
            catPanel.SetBounds(10, 502, 352, 96);
            catPanel.FlowDirection = FlowDirection.LeftToRight;
            catPanel.WrapContents = true;
            catPanel.BackColor = UiTheme.Surface;
            gbDb.Controls.Add(catPanel);
            btnAllItems = new UiButton();
            btnAllItems.Text = "全部";
            btnAllItems.SetBounds(0, 0, 66, 22);
            btnAllItems.Margin = new Padding(1);
            btnAllItems.Kind = UiButtonKind.Category;
            btnAllItems.CornerRadius = 6;
            StyleCategoryButton(btnAllItems, false);
            btnAllItems.Click += delegate(object sender, EventArgs e) { OnAllCategory(); };
            catPanel.Controls.Add(btnAllItems);
            for (int i = 0; i < AppSettings.SlotNames.Length; i++)
            {
                int si = i;
                UiButton b = new UiButton();
                b.Text = AppSettings.SlotNames[i];
                b.SetBounds(0, 0, 66, 22);
                b.Margin = new Padding(1);
                b.Kind = UiButtonKind.Category;
                b.CornerRadius = 6;
                StyleCategoryButton(b, false);
                b.Click += delegate(object sender, EventArgs e) { OnCategoryClick(si); };
                categoryButtons.Add(b);
                catPanel.Controls.Add(b);
            }
        }

        private void BuildMapsPage()
        {
            GoldCard card = AddCard(pageMaps, "下图打怪地图", 12, 10, 1192, 530);
            Label l = AddLabel(card, "勾选=启用；双击或选中后点“修改选中”编辑；地图号、等级、数量按你的版本改，填 0 表示该条件不限制。", 22, 28, 1140);
            l.ForeColor = UiTheme.Muted;
            lvMaps = new DarkListView();
            lvMaps.SetBounds(16, 54, 1158, 414);
            lvMaps.CheckBoxes = true;
            lvMaps.MultiSelect = false;
            lvMaps.Columns.Add("启用 / 地图", 300);
            lvMaps.Columns.Add("等级下限", 260);
            lvMaps.Columns.Add("最多假人", 280);
            lvMaps.Columns.Add("最少怪数", 318);
            lvMaps.FitLastColumn = true;
            card.Controls.Add(lvMaps);
            lvMaps.DoubleClick += OnMapEdit;
            btnMapAdd = AddButton(card, "添加地图", 16, 482, 92, 30, OnMapAdd);
            btnMapEdit = AddButton(card, "修改选中", 116, 482, 92, 30, OnMapEdit);
            btnMapDel = AddButton(card, "删除选中", 216, 482, 92, 30, OnMapDel);
            Label note = AddLabel(card, "说明：下图几率、跑动间隔、下图间隔、清理包裹在“基本配置”设置；这里填 0 表示该条件不限制。", 328, 488, 850);
            note.ForeColor = UiTheme.Muted;
        }

        private void BuildExtPage()
        {
            GoldCard autoCard = AddCard(pageExt, "自动功能", 12, 10, 1192, 166);
            chkAutoRecycle = new GoldCheckBox(); chkAutoRecycle.Text = "假人自动回收（定时检查背包，满则清理）"; chkAutoRecycle.SetBounds(22, 30, 360, 24);
            chkAutoRecycle.BackColor = Color.Transparent;
            autoCard.Controls.Add(chkAutoRecycle);
            AddLabel(autoCard, "回收定时器编号:", 404, 34, 116);
            txtRecycleTimer = AddText(autoCard, 518, 31, 52, "240");
            Label timerHint = AddLabel(autoCard, "1~255（自己填写）", 578, 34, 220);
            timerHint.ForeColor = UiTheme.Muted;
            AddLabel(autoCard, "个人标识编号:", 824, 34, 116);
            txtPersonalFlag = AddText(autoCard, 946, 31, 52, "555");
            Label flagHint = AddLabel(autoCard, "1~1024（自己填写）", 1006, 34, 170);
            flagHint.ForeColor = UiTheme.Muted;
            chkAutoRecycle.CheckedChanged += delegate(object sender, EventArgs e)
            {
                if (txtRecycleTimer != null) txtRecycleTimer.Enabled = chkAutoRecycle.Checked;
            };
            chkAutoEquip = new GoldCheckBox(); chkAutoEquip.Text = "假人自动换装（拾取触发，按穿戴列表判断）"; chkAutoEquip.SetBounds(22, 61, 360, 24);
            chkAutoEquip.BackColor = Color.Transparent;
            autoCard.Controls.Add(chkAutoEquip);
            btnWearList = AddButton(autoCard, "自动换装列表", 396, 58, 126, 28, OnWearList);
            chkAutoRecharge = new GoldCheckBox(); chkAutoRecharge.Text = "假人自动充值（调用原假人充值脚本，只对假人生效）"; chkAutoRecharge.SetBounds(22, 92, 460, 24);
            chkAutoRecharge.BackColor = Color.Transparent;
            autoCard.Controls.Add(chkAutoRecharge);
            AddLabel(autoCard, "充值标识编号:", 500, 96, 116);
            txtRechargeFlag = AddText(autoCard, 618, 93, 52, "37");
            Label rechargeFlagHint = AddLabel(autoCard, "1~1024（自己填写）", 678, 96, 150);
            rechargeFlagHint.ForeColor = UiTheme.Muted;
            AddLabel(autoCard, "充值全局变量: G", 840, 96, 116);
            txtRechargeGlobalVar = AddText(autoCard, 962, 93, 52, "259");
            Label rechargeGHint = AddLabel(autoCard, "0~999（自己填写）", 1022, 96, 150);
            rechargeGHint.ForeColor = UiTheme.Muted;
            chkAutoRecharge.CheckedChanged += delegate(object sender, EventArgs e)
            {
                if (txtRechargeFlag != null) txtRechargeFlag.Enabled = chkAutoRecharge.Checked;
                if (txtRechargeGlobalVar != null) txtRechargeGlobalVar.Enabled = chkAutoRecharge.Checked;
            };
            chkRandomChat = new GoldCheckBox(); chkRandomChat.Text = "假人随机喊话（从下面内容里随机取一行，全服发送）"; chkRandomChat.SetBounds(22, 123, 460, 24);
            chkRandomChat.BackColor = Color.Transparent;
            autoCard.Controls.Add(chkRandomChat);

            GoldCard chatCard = AddCard(pageExt, "随机喊话内容", 12, 184, 1192, 390);
            Label l = AddLabel(chatCard, "每行一条；启用“假人随机喊话”后随机取一行发送：", 22, 30, 700);
            l.ForeColor = UiTheme.Muted;
            l.Font = UiTheme.SmallFont;
            txtChat = new TextBox();
            txtChat.SetBounds(22, 54, 1148, 278);
            txtChat.Multiline = true;
            txtChat.ScrollBars = ScrollBars.Vertical;
            chatCard.Controls.Add(txtChat);
            UiTheme.FrameInput(chatCard, txtChat);
            Label note = AddLabel(chatCard, "说明：自动换装已启用战士、法师、道士三职业分支；在“自动换装列表”中可按职业勾选装备。假人充值沿用原充值脚本，只在假人身上触发。", 22, 346, 1140);
            note.ForeColor = UiTheme.Muted;
        }

        private void BuildHelpPage()
        {
            GoldCard card = AddCard(pageHelp, "使用说明", 12, 10, 1192, 600);
            TextBox t = new TextBox();
            t.SetBounds(18, 34, 1150, 548);
            t.Multiline = true;
            t.ReadOnly = true;
            t.TabStop = false;
            t.ScrollBars = ScrollBars.Vertical;
            card.Controls.Add(t);
            UiTheme.FrameInput(card, t);
            t.Text =
                "GOM 假人控制台（暗金典藏版）使用说明\r\n\r\n" +
                "1. 选择版本目录：选你的传奇服务端根目录（如 D:\\MirServer），工具会自动找 Mir200\\Envir。\r\n" +
                "2. 基本配置：设置假人登录开关、出生地图/坐标、活动主城/坐标、数量、上线间隔、初始等级/转生、下图几率、跑动/下图间隔、清理包裹，以及开放性别、开放职业。\r\n" +
                "3. 职业装备与技能：点“战士/法师/道士”切换职业，点“装备/技能”切换内容；选中装备位置后到右侧数据库双击物品填入；在“技能”里双击技能添加。\r\n" +
                "4. 右侧数据库：自动读取所选版本目录下的 Mud2\\DB\\HeroDB.MDB（物品表 StdItems、技能表 Magic）。点下方分类按钮会按物品 StdMode 筛选，同时选中对应装备位；点“全部”恢复完整列表。搜索和分类可以一起用，输入搜索词就会立即筛选。读取失败时点“加载”可看原因，也可手动输入名称 + 添加。\r\n" +
                "   分类对应：武器5/6，男衣服10，女衣服11，斗笠16，头盔15，项链19/20/21，勋章30，手镯24/26，戒指22/23，腰带64，靴子62，宝石53/63，护符25/51，马牌28，军鼓65，盾牌48；其它类型（药品、技能书、时装等）在“全部”里显示。\r\n" +
                "   同名物品只显示一次；数据库中用 ====== 做分段标题的记录会自动过滤，不进入候选列表。\r\n" +
                "5. 下图打怪：设置可去的打怪地图、等级门槛、每图最多假人数、最少怪数；勾选=启用。\r\n" +
                "6. 扩展功能：自动回收、自动换装、假人充值、随机喊话（每行一条内容）。自动回收的“回收定时器编号”由你自己填写 1~255（默认 240）；假人登录脚本里的“个人标识编号”由你自己填写 1~1024（默认 555）；假人充值的“充值标识编号”默认 37、“充值全局变量”默认 G259，也可自己填写。保存写入前软件会扫描 QManage/QFunction/Robot 里已占用的编号，冲突会中止安装并建议空闲编号，不会硬写。\r\n" +
                "   自动换装列表：点“自动换装列表”按钮，可按战士/法师/道士勾选允许拾取后自动穿戴的装备。首次使用（或点“从 HeroDB 读取”）会按当前 HeroDB 的 StdMode 自动分部位读取；软件会按数据库的 Need/DC/MC/SC 字段推断职业生成默认勾选，未能推断的装备三职业都勾选，请重点检查；男/女衣服三职业都保留，性别由脚本处理。确定后点“保存并写入版本”，会同时写入部位穿戴名单、三职业佩戴名单，并启用战士/法师/道士的自动换装分支。\r\n" +
                "   时间单位：上线间隔是秒；跑动间隔、下图间隔是毫秒（10000 = 10 秒）。\r\n" +
                "7. 保存并写入版本（底部栏常驻，任何页面都能点；改过配置时右下角会显示“有未写入的修改”）：先备份目标版本的原文件和已有假人控制台目录（Envir\\_假人控制台备份\\时间戳），再写入假人脚本；写入中途失败会自动回滚到安装前状态。\r\n" +
                "   - QuestDiary\\假人控制台\\  （假人脚本、穿戴、数据）\r\n" +
                "   - QManage 里加假人登录和假人回收定时器（常见位置：MapQuest_def\\QManage.txt，或 Envir 根目录里的 QManage.txt；都带 ;===== 假人控制台 BEGIN/END ===== 标记）\r\n" +
                "   - QFunction 里加拾取换装触发（常见位置：Market_Def\\QFunction-0.txt，或 Envir 根目录里的 QFunction-0.txt）\r\n" +
                "   - Robot_def\\AutoRunRobot.txt 和 RobotManage.txt 里加上线机器人\r\n" +
                "   - DummyNameList.txt 合并假人名字\r\n" +
                "8. 卸载假人：先把假人控制台整目录备份到 Envir\\_假人控制台备份\\卸载备份_时间戳，再移除上述标记片段、恢复 DummyNameList、删除 QuestDiary\\假人控制台。\r\n\r\n" +
                "注意：\r\n" +
                "· 初始转生用 GOM 的 RENEWLEVEL 命令设置；默认 0 表示不转生。\r\n" +
                "· 假人自动复活暂未接入（勾选框为灰色不可用）。\r\n" +
                "· 假人数量不要超过 DummyNameList.txt 里的名字数量（本工具合并后约 265 个名字）。\r\n" +
                "· 数据库只读取版本目录的 Mud2\\DB\\HeroDB.MDB，不会修改它；读取需要电脑有 32 位 Jet 4.0 / ACE 数据库组件。\r\n" +
                "· 换装、充值等扩展脚本沿用原假人脚本，依赖的穿戴列表/物品名需与你的版本数据库一致。\r\n" +
                "· 如果所选版本里已经有一套别的假人系统，本工具不会删除旧入口；直接写入会同时运行两套假人。请先停用旧假人，或选择没有旧假人的版本。\r\n" +
                "· 写回前建议先手动备份整个 Mir200 文件夹；工具也会自动备份它改动的文件。\r\n" +
                "· 如果版本里没有 QuestDiary / Robot_def，请确认选的是 GOM 服务端根目录（含 Mir200\\Envir）。";
        }

        private void BuildAboutPage()
        {
            GoldCard card = AddCard(pageAbout, "关于本软件", 16, 12, 1190, 580);
            card.Paint += delegate(object sender, PaintEventArgs e) { DrawAboutOrnament(e.Graphics, card.ClientSize); };
            Label l1 = AddLabel(card, "GOM · 假人控制台", 28, 26, 760);
            l1.SetBounds(28, 26, 760, 46);
            l1.Font = new Font("Microsoft YaHei UI", 22F, FontStyle.Bold);
            l1.ForeColor = UiTheme.GoldPale;
            Label l2 = AddLabel(card, "暗金典藏版 · 创始人：苦瓜", 30, 82, 760);
            l2.Font = new Font("Microsoft YaHei UI", 10F);
            l2.ForeColor = UiTheme.Muted;
            Label edition = AddLabel(card, "版本：" + VersionLabel + "  ·  GOM 引擎  ·  暗金典藏版", 30, 124, 720);
            edition.ForeColor = UiTheme.Gold;
            edition.Font = UiTheme.BodyBoldFont;
            AddLabel(card, "用可视化窗口管理假人脚本：基本配置、下图打怪、扩展功能、一键写入与卸载。", 30, 176, 760);
            AddLabel(card, "假人脚本来源：你提供的 Mir200\\Mir200\\Envir。", 30, 210, 760);
            AddLabel(card, "只有点击“保存并写入版本”时才会写入所选版本，写入前自动备份；", 30, 244, 760);
            AddLabel(card, "关闭窗口不会改动任何假人脚本。", 30, 270, 760);
            AddLabel(card, "数据库读取：所选版本目录的 Mud2\\DB\\HeroDB.MDB（只读，不修改）。", 30, 308, 760);
            Label themeLine = AddLabel(card, "界面主题：暗金典藏（DARK GOLD EDITION）", 30, 342, 760);
            themeLine.ForeColor = UiTheme.Muted;
        }

        private static void DrawAboutOrnament(Graphics g, Size size)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (LinearGradientBrush rule = new LinearGradientBrush(new Point(30, 0), new Point(650, 0),
                Color.FromArgb(150, 189, 147, 81), Color.FromArgb(0, 189, 147, 81)))
            using (Pen rulePen = new Pen(rule, 1f))
                g.DrawLine(rulePen, 30, 156, 650, 156);

            int cx = size.Width - 220;
            int cy = 310;
            float outer = 156f;
            float inner = 132f;
            using (Pen ring = new Pen(Color.FromArgb(44, 224, 181, 110), 1f))
            {
                g.DrawEllipse(ring, cx - outer, cy - outer, outer * 2, outer * 2);
                g.DrawEllipse(ring, cx - inner, cy - inner, inner * 2, inner * 2);
            }
            using (Pen thin = new Pen(Color.FromArgb(28, 224, 181, 110), 1f))
            {
                g.DrawLine(thin, cx - outer - 18, cy, cx - inner + 24, cy);
                g.DrawLine(thin, cx + inner - 24, cy, cx + outer + 18, cy);
                g.DrawLine(thin, cx, cy - outer - 18, cx, cy - inner + 24);
                g.DrawLine(thin, cx, cy + inner - 24, cx, cy + outer + 18);
            }
            UiTheme.DrawDiamond(g, cx, cy - outer, 5f, Color.FromArgb(90, 224, 181, 110));
            UiTheme.DrawDiamond(g, cx, cy + outer, 5f, Color.FromArgb(90, 224, 181, 110));
            UiTheme.DrawDiamond(g, cx - outer, cy, 5f, Color.FromArgb(90, 224, 181, 110));
            UiTheme.DrawDiamond(g, cx + outer, cy, 5f, Color.FromArgb(90, 224, 181, 110));

            using (Font glyph = new Font("Microsoft YaHei UI", 88F, FontStyle.Bold))
            using (SolidBrush brush = new SolidBrush(Color.FromArgb(30, 235, 199, 139)))
            using (StringFormat sf = new StringFormat())
            {
                sf.Alignment = StringAlignment.Center;
                sf.LineAlignment = StringAlignment.Center;
                g.DrawString("假", glyph, brush, new RectangleF(cx - 110, cy - 112, 220, 224), sf);
            }
            using (SolidBrush dot = new SolidBrush(Color.FromArgb(18, 232, 194, 130)))
                g.FillEllipse(dot, cx - 6, cy - 123, 12, 12);

            using (Font footer = new Font("Palatino Linotype", 9F, FontStyle.Bold))
            using (SolidBrush footerBrush = new SolidBrush(Color.FromArgb(130, 164, 128, 79)))
            {
                g.DrawString("DARK GOLD EDITION  ·  GOM MIR2", footer, footerBrush, 30, size.Height - 54);
            }
        }

        // =================== 设置 <-> 界面 ===================
        private static int ParseInt(TextBox tb, int def)
        {
            int v;
            if (tb != null && int.TryParse(tb.Text.Trim(), out v)) return v;
            return def;
        }

        // =================== 未写入状态 ===================
        private void MarkDirty()
        {
            if (suppressDirty) return;
            dirty = true;
            UpdateDirtyUi();
        }

        private void ClearDirty()
        {
            dirty = false;
            UpdateDirtyUi();
        }

        private void UpdateDirtyUi()
        {
            if (lblDirty == null) return;
            lblDirty.Text = dirty ? "● 有未写入的修改" : "";
        }

        // 给所有配置控件挂变化事件。搜索框、手动添加框、版本目录、物品/技能切换不算配置修改。
        private void HookDirtyHandlers(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                TextBox tb = c as TextBox;
                if (tb != null && tb != txtSearch && tb != txtManual && tb != txtVersionDir && !tb.ReadOnly)
                    tb.TextChanged += delegate(object s, EventArgs e) { MarkDirty(); };
                CheckBox chk = c as CheckBox;
                if (chk != null && chk != chkItemMode && chk != chkSkillMode)
                    chk.CheckedChanged += delegate(object s, EventArgs e) { MarkDirty(); };
                RadioButton rb = c as RadioButton;
                if (rb != null)
                    rb.CheckedChanged += delegate(object s, EventArgs e) { MarkDirty(); };
                ListView lv = c as ListView;
                if (lv != null)
                    lv.ItemChecked += delegate(object s, ItemCheckedEventArgs e) { MarkDirty(); };
                if (c.HasChildren) HookDirtyHandlers(c);
            }
        }

        private void LoadUiFromSettings()
        {
            // 载入设置触发的控件变化不算用户修改。
            suppressDirty = true;
            try
            {
            rbLoginOn.Checked = settings.LoginEnabled;
            rbLoginOff.Checked = !settings.LoginEnabled;
            txtSpawnMap.Text = settings.SpawnMap;
            txtSpawnX1.Text = settings.SpawnX1.ToString(); txtSpawnX2.Text = settings.SpawnX2.ToString();
            txtSpawnY1.Text = settings.SpawnY1.ToString(); txtSpawnY2.Text = settings.SpawnY2.ToString();
            txtCityMap.Text = settings.CityMap;
            txtCityX1.Text = settings.CityX1.ToString(); txtCityX2.Text = settings.CityX2.ToString();
            txtCityY1.Text = settings.CityY1.ToString(); txtCityY2.Text = settings.CityY2.ToString();
            txtCount.Text = settings.Count.ToString();
            txtSpawnInterval.Text = settings.SpawnInterval.ToString();
            txtStartLevel.Text = settings.StartLevel.ToString();
            txtStartRebirth.Text = settings.StartRebirth.ToString();
            txtMapChance.Text = settings.MapChance.ToString();
            txtRunMin.Text = settings.RunMin.ToString(); txtRunMax.Text = settings.RunMax.ToString();
            txtMapMin.Text = settings.MapMin.ToString(); txtMapMax.Text = settings.MapMax.ToString();
            txtClearBag.Text = settings.ClearBag.ToString();
            chkMale.Checked = settings.GenderMale; chkFemale.Checked = settings.GenderFemale;
            chkWarrior.Checked = settings.JobWarrior; chkWizard.Checked = settings.JobWizard; chkTaoist.Checked = settings.JobTaoist;
            chkWelfare.Checked = settings.WelfareEnabled;
            chkRandomMove.Checked = settings.RandomMove;
            chkMapGrind.Checked = settings.MapGrind;
            chkAutoRecycle.Checked = settings.AutoRecycle;
            chkAutoEquip.Checked = settings.AutoEquip;
            chkAutoRecharge.Checked = settings.AutoRecharge;
            chkRandomChat.Checked = settings.RandomChat;
            txtRecycleTimer.Text = settings.RecycleTimerId.ToString();
            txtRecycleTimer.Enabled = chkAutoRecycle.Checked;
            txtPersonalFlag.Text = settings.PersonalFlagId.ToString();
            txtRechargeFlag.Text = settings.RechargeFlag.ToString();
            txtRechargeFlag.Enabled = chkAutoRecharge.Checked;
            txtRechargeGlobalVar.Text = settings.RechargeGlobalVar.ToString();
            txtRechargeGlobalVar.Enabled = chkAutoRecharge.Checked;
            txtChat.Text = settings.ChatText;
            txtVersionDir.Text = settings.VersionPath;

            for (int j = 0; j < 3; j++)
            {
                ListView lv = lvEquip[j];
                for (int i = 0; i < AppSettings.SlotNames.Length && i < lv.Items.Count; i++)
                {
                    string item = AppSettings.GetEquip(settings, j, AppSettings.SlotNames[i]);
                    lv.Items[i].SubItems[2].Text = item;
                    lv.Items[i].SubItems[1].Text = string.IsNullOrEmpty(item) ? "" : "已配置";
                }
                lvSkill[j].Items.Clear();
                foreach (string sk in settings.Jobs[j].Skills)
                {
                    if (string.IsNullOrEmpty(sk)) continue;
                    lvSkill[j].Items.Add(new ListViewItem(sk));
                }
            }
            lvMaps.Items.Clear();
            foreach (MapSetting m in settings.Maps)
            {
                ListViewItem it = new ListViewItem(new string[] { m.Map, m.MinLevel.ToString(), m.MaxDummies.ToString(), m.MinMonsters.ToString() });
                it.Checked = m.Enabled;
                lvMaps.Items.Add(it);
            }
            chkItemMode.Checked = true; chkSkillMode.Checked = false;
            selectedCategory = -1;
            UpdateCategoryHighlight();
            }
            finally { suppressDirty = false; }
            ClearDirty();
        }

        private bool SaveUiToSettings(bool showError)
        {
            int tmp;
            if (!int.TryParse(txtSpawnX1.Text.Trim(), out tmp) || !int.TryParse(txtSpawnX2.Text.Trim(), out tmp) ||
                !int.TryParse(txtSpawnY1.Text.Trim(), out tmp) || !int.TryParse(txtSpawnY2.Text.Trim(), out tmp) ||
                !int.TryParse(txtCityX1.Text.Trim(), out tmp) || !int.TryParse(txtCityX2.Text.Trim(), out tmp) ||
                !int.TryParse(txtCityY1.Text.Trim(), out tmp) || !int.TryParse(txtCityY2.Text.Trim(), out tmp) ||
                !int.TryParse(txtCount.Text.Trim(), out tmp) || !int.TryParse(txtSpawnInterval.Text.Trim(), out tmp) ||
                !int.TryParse(txtStartLevel.Text.Trim(), out tmp) || !int.TryParse(txtStartRebirth.Text.Trim(), out tmp) ||
                !int.TryParse(txtMapChance.Text.Trim(), out tmp) || !int.TryParse(txtRunMin.Text.Trim(), out tmp) ||
                !int.TryParse(txtRunMax.Text.Trim(), out tmp) || !int.TryParse(txtMapMin.Text.Trim(), out tmp) ||
                !int.TryParse(txtMapMax.Text.Trim(), out tmp) || !int.TryParse(txtClearBag.Text.Trim(), out tmp) ||
                !int.TryParse(txtRecycleTimer.Text.Trim(), out tmp) || !int.TryParse(txtPersonalFlag.Text.Trim(), out tmp) ||
                !int.TryParse(txtRechargeFlag.Text.Trim(), out tmp) || !int.TryParse(txtRechargeGlobalVar.Text.Trim(), out tmp))
            {
                if (showError) MessageBox.Show("数字格式不对，请检查地图坐标、数量、间隔等输入框。", "提示");
                return false;
            }
            settings.VersionPath = txtVersionDir.Text.Trim();
            settings.LoginEnabled = rbLoginOn.Checked;
            settings.SpawnMap = txtSpawnMap.Text.Trim();
            settings.SpawnX1 = ParseInt(txtSpawnX1, 324); settings.SpawnX2 = ParseInt(txtSpawnX2, 340);
            settings.SpawnY1 = ParseInt(txtSpawnY1, 323); settings.SpawnY2 = ParseInt(txtSpawnY2, 339);
            settings.CityMap = txtCityMap.Text.Trim();
            settings.CityX1 = ParseInt(txtCityX1, 324); settings.CityX2 = ParseInt(txtCityX2, 340);
            settings.CityY1 = ParseInt(txtCityY1, 323); settings.CityY2 = ParseInt(txtCityY2, 339);
            settings.Count = ParseInt(txtCount, 30);
            settings.SpawnInterval = ParseInt(txtSpawnInterval, 3);
            settings.StartLevel = ParseInt(txtStartLevel, 50);
            settings.StartRebirth = ParseInt(txtStartRebirth, 0);
            settings.MapChance = ParseInt(txtMapChance, 10);
            settings.RunMin = ParseInt(txtRunMin, 10000); settings.RunMax = ParseInt(txtRunMax, 50000);
            settings.MapMin = ParseInt(txtMapMin, 100000); settings.MapMax = ParseInt(txtMapMax, 300000);
            settings.ClearBag = ParseInt(txtClearBag, 10);
            settings.GenderMale = chkMale.Checked; settings.GenderFemale = chkFemale.Checked;
            settings.JobWarrior = chkWarrior.Checked; settings.JobWizard = chkWizard.Checked; settings.JobTaoist = chkTaoist.Checked;
            settings.WelfareEnabled = chkWelfare.Checked;
            settings.RandomMove = chkRandomMove.Checked;
            settings.MapGrind = chkMapGrind.Checked;
            settings.AutoRecycle = chkAutoRecycle.Checked;
            settings.AutoEquip = chkAutoEquip.Checked;
            settings.AutoRecharge = chkAutoRecharge.Checked;
            settings.RandomChat = chkRandomChat.Checked;
            settings.RecycleTimerId = ParseInt(txtRecycleTimer, 0);
            settings.PersonalFlagId = ParseInt(txtPersonalFlag, 555);
            settings.RechargeFlag = ParseInt(txtRechargeFlag, 37);
            settings.RechargeGlobalVar = ParseInt(txtRechargeGlobalVar, 259);
            settings.ChatText = txtChat.Text;

            for (int j = 0; j < 3; j++)
            {
                for (int i = 0; i < AppSettings.SlotNames.Length && i < lvEquip[j].Items.Count; i++)
                    AppSettings.SetEquip(settings, j, AppSettings.SlotNames[i], lvEquip[j].Items[i].SubItems[2].Text.Trim());
                settings.Jobs[j].Skills.Clear();
                foreach (ListViewItem it in lvSkill[j].Items)
                    if (!string.IsNullOrEmpty(it.Text.Trim())) settings.Jobs[j].Skills.Add(it.Text.Trim());
            }
            settings.Maps.Clear();
            foreach (ListViewItem it in lvMaps.Items)
            {
                MapSetting m = new MapSetting();
                m.Map = it.SubItems[0].Text.Trim();
                int v;
                if (!int.TryParse(it.SubItems[1].Text, out v)) v = 0; m.MinLevel = v;
                if (!int.TryParse(it.SubItems[2].Text, out v)) v = 2; m.MaxDummies = v;
                if (!int.TryParse(it.SubItems[3].Text, out v)) v = 10; m.MinMonsters = v;
                m.Enabled = it.Checked;
                settings.Maps.Add(m);
            }
            AppSettings.Normalize(settings);
            string error = ValidateSettings();
            if (error != null)
            {
                if (showError) MessageBox.Show(error, "请检查配置");
                return false;
            }
            return true;
        }

        private string ValidateSettings()
        {
            if (settings.Count < 1 || settings.Count > 500) return "假人数量必须在 1 ~ 500 之间。";
            if (settings.SpawnInterval < 1 || settings.SpawnInterval > 3600) return "上线间隔必须在 1 ~ 3600 秒之间。";
            if (settings.StartLevel < 1 || settings.StartLevel > 1000) return "初始等级必须在 1 ~ 1000 之间。";
            if (settings.StartRebirth < 0 || settings.StartRebirth > 100) return "初始转生必须在 0 ~ 100 之间。";
            if (settings.MapChance < 0 || settings.MapChance > 100) return "下图几率必须在 0 ~ 100 之间。";
            if (settings.ClearBag < 1 || settings.ClearBag > 100) return "清理包裹必须在 1 ~ 100 之间。";
            if (settings.RecycleTimerId < 1 || settings.RecycleTimerId > 255) return "回收定时器编号必须填 1 ~ 255。";
            if (settings.PersonalFlagId < 1 || settings.PersonalFlagId > 1024) return "个人标识编号必须填 1 ~ 1024。";
            if (settings.RechargeFlag < 1 || settings.RechargeFlag > 1024) return "充值标识编号必须填 1 ~ 1024。";
            if (settings.RechargeGlobalVar < 0 || settings.RechargeGlobalVar > 999) return "充值全局变量编号必须填 0 ~ 999。";
            if (settings.RunMin < 1000 || settings.RunMax > 3600000 || settings.RunMin > settings.RunMax)
                return "跑动间隔需满足：1000 ≤ 最小间隔 ≤ 最大间隔 ≤ 3600000（毫秒）。";
            if (settings.MapMin < 1000 || settings.MapMax > 7200000 || settings.MapMin > settings.MapMax)
                return "下图间隔需满足：1000 ≤ 最小间隔 ≤ 最大间隔 ≤ 7200000（毫秒）。";
            if (settings.SpawnX1 > settings.SpawnX2 || settings.SpawnY1 > settings.SpawnY2)
                return "假人出生地图的坐标范围不对：X1 不能大于 X2，Y1 不能大于 Y2。";
            if (settings.CityX1 > settings.CityX2 || settings.CityY1 > settings.CityY2)
                return "假人活动主城的坐标范围不对：X1 不能大于 X2，Y1 不能大于 Y2。";
            if (string.IsNullOrEmpty(settings.SpawnMap)) return "出生地图号不能为空。";
            if (string.IsNullOrEmpty(settings.CityMap)) return "活动主城地图号不能为空。";
            if (!settings.GenderMale && !settings.GenderFemale) return "开放性别至少勾选“男”或“女”其中一个。";
            if (!settings.JobWarrior && !settings.JobWizard && !settings.JobTaoist) return "开放职业至少勾选一个。";
            return null;
        }

        // =================== 版本目录/状态 ===================
        private void SetVersion(string path, bool loadInstalledConfig)
        {
            string env = Installer.ResolveEnvir(path);
            if (env == null)
            {
                MessageBox.Show("这个目录下找不到 Mir200\\Envir。\n请选择服务端根目录（例如 D:\\MirServer）或 Mir200\\Envir。", "提示");
                return;
            }
            currentEnvir = env;
            settings.VersionPath = path;
            txtVersionDir.Text = path;
            bool loadedConfig = false;
            if (loadInstalledConfig)
            {
                string conf = Path.Combine(Installer.InstallDir(env), "保存配置.xml");
                AppSettings loaded = AppSettings.LoadXml(conf);
                if (loaded != null)
                {
                    loaded.VersionPath = path;
                    AppSettings.Normalize(loaded);
                    settings = loaded;
                    LoadUiFromSettings();
                    loadedConfig = true;
                }
            }
            // 切换版本时回到“全部”分类并清空搜索，避免上一个版本的筛选条件把物品藏起来。
            selectedCategory = -1;
            txtSearch.Text = "";
            // 载入了该版本配置才算干净；没载入时界面上还是刚才的编辑，保留未写入标记。
            if (loadedConfig) ClearDirty();
            UpdateStatus();
            ReloadDb();
        }

        private void UpdateStatus()
        {
            string env = Installer.ResolveEnvir(txtVersionDir.Text);
            currentEnvir = env;
            bool inst = Installer.IsInstalled(env);
            bool legacy = env != null && Installer.HasLegacyDummy(env);
            if (legacy)
            {
                lblHint.Text = "注意：检测到版本里已有别的假人系统。本工具不会停用它，直接保存可能两套一起运行；请先停用旧假人入口，或换一个没有假人的版本。";
                lblHint.ForeColor = UiTheme.DangerText;
            }
            else
            {
                lblHint.Text = "提示：保存并写入版本会先备份原文件，再写入假人脚本；卸载假人会移除假人模块和 QManage/QFunction/Robot 里的假人片段。";
                lblHint.ForeColor = UiTheme.Muted;
            }
            if (env == null)
            {
                lblStatus.Text = "状态: 未选择版本";
                lblStatus.ForeColor = UiTheme.DangerText;
                lblInstalled.Text = "未安装";
                lblInstalled.ForeColor = UiTheme.DangerText;
                btnUninstall.Enabled = false;
            }
            else if (inst)
            {
                string t = Installer.GetInstallTime(env);
                Match tm = Regex.Match(t, @"安装时间:\s*([0-9\-: ]+)");
                if (tm.Success) t = tm.Groups[1].Value.Trim();
                lblStatus.Text = "状态: 已安装  " + t;
                lblStatus.ForeColor = UiTheme.SuccessText;
                lblInstalled.Text = "已安装";
                lblInstalled.ForeColor = UiTheme.SuccessText;
                btnUninstall.Enabled = true;
            }
            else
            {
                lblStatus.Text = "状态: 未安装";
                lblStatus.ForeColor = UiTheme.DangerText;
                lblInstalled.Text = "未安装";
                lblInstalled.ForeColor = UiTheme.DangerText;
                btnUninstall.Enabled = false;
            }
        }

        private void OnChooseDir(object sender, EventArgs e)
        {
            using (FolderBrowserDialog dlg = new FolderBrowserDialog())
            {
                dlg.Description = "选择传奇服务端根目录（包含 Mir200\\Envir 的目录）";
                if (Directory.Exists(txtVersionDir.Text)) dlg.SelectedPath = txtVersionDir.Text;
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    if (dirty && MessageBox.Show("当前修改还没写入版本。切换版本会载入该版本的配置，未写入的修改将丢失。\n\n确定切换吗？",
                        "有未写入的修改", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                        return;
                    if (!SaveUiToSettings(true)) return;
                    SetVersion(dlg.SelectedPath, true);
                }
            }
        }

        private void OnWearList(object sender, EventArgs e)
        {
            string versionDir = txtVersionDir.Text.Trim();
            using (AutoWearDialog d = new AutoWearDialog(versionDir, settings.AutoWearJobs, settings.AutoWearConfigured))
            {
                if (d.ShowDialog(this) == DialogResult.OK)
                {
                    settings.AutoWearJobs = d.ResultJobs;
                    settings.AutoWearConfigured = true;
                    MarkDirty();
                }
            }
        }

        private void OnSave(object sender, EventArgs e)
        {
            SaveAndWrite();
        }

        // 返回 true 表示已成功写入版本（或已按用户选择处理），关窗流程靠它判断能不能关。
        private bool SaveAndWrite()
        {
            if (!SaveUiToSettings(true)) return false;
            string localError;
            if (!AppSettings.SaveXml(settings, AppSettings.ConfigPath, out localError))
                MessageBox.Show("本机设置保存失败：" + localError + "\n（不影响写入版本，但下次打开可能不是这次的配置）", "提示");
            if (string.IsNullOrEmpty(settings.VersionPath))
            {
                MessageBox.Show("设置已保存在本机。\n要写入脚本，请先在左下角“选择版本目录”。", "已保存");
                return false;
            }
            string env = Installer.ResolveEnvir(settings.VersionPath);
            if (env != null && Installer.HasLegacyDummy(env) && !Installer.IsInstalled(env))
            {
                string warn = "检测到所选版本里已经有一套别的假人系统。\n\n本工具不会删除或停用它，继续写入可能让两套假人同时运行，造成重复上线、装备和AI冲突。\n\n建议先备份并停用旧假人的上线机器人和相关脚本，或换一个没有旧假人的版本。\n\n仍要继续写入吗？";
                if (MessageBox.Show(warn, "发现其它假人系统", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                    return false;
            }
            try
            {
                InstallResult r = Installer.Install(settings.VersionPath, settings);
                AppSettings.SaveXml(settings, AppSettings.ConfigPath);
                ClearDirty();
                UpdateStatus();
                ReloadDb();
                MessageBox.Show(r.Message + "\n\n备份目录: " + r.BackupDir, "保存并写入成功");
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("写入失败: " + ex.Message, "错误");
                return false;
            }
        }

        private void OnUninstall(object sender, EventArgs e)
        {
            // 卸载只需要版本目录，不能因为其它参数暂时填错就卸载不了。
            string versionPath = txtVersionDir.Text.Trim();
            if (string.IsNullOrEmpty(versionPath)) return;
            string env = Installer.ResolveEnvir(versionPath);
            if (env == null) { MessageBox.Show("找不到 Envir 目录。"); return; }
            if (!Installer.IsInstalled(env)) { MessageBox.Show("当前版本没有安装假人。"); return; }
            if (MessageBox.Show("确定要卸载假人吗？\n会移除 QuestDiary\\假人控制台、QManage/QFunction/Robot 里的假人标记片段，并恢复 DummyNameList。\n（原文件备份保留在 Envir\\_假人控制台备份）", "确认卸载", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                string msg = Installer.Uninstall(versionPath);
                UpdateStatus();
                MessageBox.Show(msg, "卸载完成");
            }
            catch (Exception ex)
            {
                MessageBox.Show("卸载失败: " + ex.Message, "错误");
            }
        }

        private void OnFormClosing(object sender, FormClosingEventArgs e)
        {
            if (dirty && !string.IsNullOrEmpty(txtVersionDir.Text.Trim()) &&
                Installer.ResolveEnvir(txtVersionDir.Text.Trim()) != null)
            {
                DialogResult r = MessageBox.Show("修改还没写入版本，要现在写入吗？",
                    "有未写入的修改", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                if (r == DialogResult.Cancel) { e.Cancel = true; return; }
                if (r == DialogResult.Yes && !SaveAndWrite()) { e.Cancel = true; return; }
            }
            if (SaveUiToSettings(false))
                AppSettings.SaveXml(settings, AppSettings.ConfigPath);
        }

        // =================== 功能开关/数据库 ===================
        private void OnWelfareText(object sender, EventArgs e)
        {
            string s = TextEditDialog.Show(this, "假人领取福利 · 文本设置", settings.WelfareText);
            if (s != null && s != settings.WelfareText) { settings.WelfareText = s; MarkDirty(); }
        }

        private void OnFindDb(object sender, EventArgs e) { RefreshDbList(); }
        private void OnDbModeClick(object sender, EventArgs e)
        {
            CheckBox c = sender as CheckBox;
            if (c == chkItemMode && chkItemMode.Checked) chkSkillMode.Checked = false;
            if (c == chkSkillMode && chkSkillMode.Checked) chkItemMode.Checked = false;
            if (!chkItemMode.Checked && !chkSkillMode.Checked) chkItemMode.Checked = true;
            UpdateCategoryHighlight();
            RefreshDbList();
        }
        private void OnLoadDb(object sender, EventArgs e)
        {
            ReloadDb();
            if (!string.IsNullOrEmpty(lastDbError))
                MessageBox.Show(lastDbError, "HeroDB.MDB 读取失败", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        private void OnAddManual(object sender, EventArgs e)
        {
            string name = txtManual.Text.Trim();
            if (name.Length == 0) return;
            if (chkSkillMode.Checked)
            {
                if (!settings.ManualSkills.Contains(name)) settings.ManualSkills.Add(name);
                if (!dbSkills.Contains(name)) dbSkills.Add(name);
            }
            else
            {
                if (!settings.ManualItems.Contains(name)) settings.ManualItems.Add(name);
                AddDbItem(name, -1);
            }
            MarkDirty();
            txtManual.Text = "";
            txtSearch.Text = "";
            if (chkItemMode.Checked) selectedCategory = -1;
            UpdateCategoryHighlight();
            RefreshDbList();
        }

        private void OnDbDoubleClick(object sender, EventArgs e) { AssignFromDb(); }

        private void SelectJob(int job)
        {
            if (job < 0 || job >= 3) return;
            selectedJobIndex = job;
            UpdateJobSwitches();
        }

        private void SelectView(int job, int view)
        {
            if (job < 0 || job >= 3 || view < 0 || view > 1) return;
            selectedJobIndex = job;
            selectedView[job] = view;
            UpdateJobSwitches();
        }

        private void UpdateJobSwitches()
        {
            for (int j = 0; j < 3; j++)
            {
                bool selected = (j == selectedJobIndex);
                if (jobButtons[j] != null)
                {
                    jobButtons[j].Active = selected;
                    jobButtons[j].Font = selected ? UiTheme.BodyBoldFont : UiTheme.BodyFont;
                }
                if (jobPanels[j] != null) jobPanels[j].Visible = selected;
                for (int s = 0; s < 2; s++)
                {
                    UiButton vb = viewButtons[j, s];
                    bool active = selected && selectedView[j] == s;
                    if (vb != null)
                    {
                        vb.Visible = selected;
                        vb.Active = active;
                        vb.Font = active ? UiTheme.BodyBoldFont : UiTheme.BodyFont;
                    }
                    Panel vp = viewPanels[j, s];
                    if (vp != null) vp.Visible = selectedView[j] == s;
                }
            }
        }

        private void AssignFromDb()
        {
            if (lstDb.SelectedItem == null) return;
            string name = lstDb.SelectedItem.ToString();
            int j = selectedJobIndex;
            if (j < 0) j = 0;
            if (chkSkillMode.Checked)
            {
                SelectView(j, 1);
                foreach (ListViewItem it in lvSkill[j].Items) if (it.Text == name) { it.Selected = true; it.EnsureVisible(); return; }
                ListViewItem ni = new ListViewItem(name);
                lvSkill[j].Items.Add(ni);
                ni.Selected = true;
                ni.EnsureVisible();
            }
            else
            {
                SelectView(j, 0);
                int row = lvEquip[j].SelectedItems.Count > 0 ? lvEquip[j].SelectedItems[0].Index : 0;
                if (row < 0) row = 0;
                lvEquip[j].Items[row].SubItems[2].Text = name;
                lvEquip[j].Items[row].SubItems[1].Text = "已配置";
                lvEquip[j].Items[row].Selected = true;
                lvEquip[j].Items[row].EnsureVisible();
            }
            MarkDirty();
        }

        private static void StyleCategoryButton(Button b, bool active)
        {
            UiButton ub = b as UiButton;
            if (ub != null)
            {
                ub.Kind = UiButtonKind.Category;
                ub.Active = active;
                ub.Font = active ? UiTheme.CategoryActiveFont : UiTheme.CategoryFont;
                return;
            }
        }

        private void UpdateCategoryHighlight()
        {
            if (btnAllItems == null) return;
            bool itemMode = chkItemMode.Checked;
            StyleCategoryButton(btnAllItems, itemMode && selectedCategory < 0);
            for (int i = 0; i < categoryButtons.Count; i++)
                StyleCategoryButton(categoryButtons[i], itemMode && selectedCategory == i);
        }

        private void OnCategoryClick(int slot)
        {
            selectedCategory = slot;
            if (!chkItemMode.Checked)
            {
                chkItemMode.Checked = true;
                chkSkillMode.Checked = false;
            }
            SelectSlot(slot);
            UpdateCategoryHighlight();
            RefreshDbList();
        }

        private void OnAllCategory()
        {
            selectedCategory = -1;
            if (!chkItemMode.Checked)
            {
                chkItemMode.Checked = true;
                chkSkillMode.Checked = false;
            }
            UpdateCategoryHighlight();
            RefreshDbList();
        }

        private void SelectSlot(int slotIndex)
        {
            int j = selectedJobIndex; if (j < 0) j = 0;
            SelectView(j, 0);
            if (slotIndex >= 0 && slotIndex < lvEquip[j].Items.Count)
            {
                lvEquip[j].Items[slotIndex].Selected = true;
                lvEquip[j].Items[slotIndex].EnsureVisible();
            }
        }

        private void ClearSelected(int j)
        {
            if (selectedView[j] == 0)
            {
                if (lvEquip[j].SelectedItems.Count > 0)
                {
                    ListViewItem it = lvEquip[j].SelectedItems[0];
                    it.SubItems[2].Text = "";
                    it.SubItems[1].Text = "";
                }
            }
            else
            {
                if (lvSkill[j].SelectedItems.Count > 0)
                    lvSkill[j].Items.Remove(lvSkill[j].SelectedItems[0]);
            }
            MarkDirty();
        }

        private void ReloadDb()
        {
            lastDbError = "";
            dbItems = new List<string>();
            dbItemModes = new Dictionary<string, int>(StringComparer.Ordinal);
            dbSkills = new List<string>();
            categoryFilterReady = false;
            foreach (string s in settings.ManualItems) AddDbItem(s, -1);
            foreach (string s in settings.ManualSkills) if (!string.IsNullOrEmpty(s) && !dbSkills.Contains(s)) dbSkills.Add(s);

            string root = txtVersionDir.Text.Trim();
            string env = Installer.ResolveEnvir(root);
            HeroDbResult db = HeroDbReader.Load(root, env);
            if (db.Found && db.Ok)
            {
                for (int i = 0; i < db.Items.Count; i++)
                {
                    int stdMode = i < db.ItemStdModes.Count ? db.ItemStdModes[i] : -1;
                    AddDbItem(db.Items[i], stdMode);
                    if (stdMode >= 0) categoryFilterReady = true;
                }
                foreach (string n in db.Skills) if (!string.IsNullOrEmpty(n) && !dbSkills.Contains(n)) dbSkills.Add(n);
                dbSummaryText = "HeroDB.MDB：物品 " + db.Items.Count + " 条 / 技能 " + db.Skills.Count + " 条";
                dbSummaryColor = UiTheme.Muted;
            }
            else
            {
                // 没选版本、找不到 HeroDB.MDB 或读取失败时，用内置穿戴列表兜底，
                // 保证数据库面板不是空的，仍可手动输入本服物品名。
                lastDbError = db.Error ?? "";
                AddDbItem("木剑"); AddDbItem("布衣(男)"); AddDbItem("布衣(女)");
                foreach (KeyValuePair<string, string> kv in Embedded.ExtraFiles)
                {
                    if (!kv.Key.StartsWith("假人穿戴\\穿戴列表\\", StringComparison.Ordinal)) continue;
                    foreach (string line in kv.Value.Replace("\r\n", "\n").Replace("\r", "\n").Split('\n'))
                    {
                        string name = line.Trim();
                        if (name.Length > 0) AddDbItem(name);
                    }
                }
                foreach (string n in Embedded.DefaultSkills) if (!dbSkills.Contains(n)) dbSkills.Add(n);
                dbSummaryText = db.Found ? "HeroDB.MDB 读取失败，已显示内置列表" : "未找到 HeroDB.MDB，已显示内置列表";
                dbSummaryColor = UiTheme.DangerText;
            }
            RefreshDbList();
            UpdateCategoryHighlight();
        }

        private void AddDbItem(string name)
        {
            AddDbItem(name, -1);
        }

        private void AddDbItem(string name, int stdMode)
        {
            if (string.IsNullOrEmpty(name)) return;
            if (dbItems.Contains(name))
            {
                int oldMode;
                if (stdMode >= 0 && (!dbItemModes.TryGetValue(name, out oldMode) || oldMode < 0))
                    dbItemModes[name] = stdMode;
                return;
            }
            dbItems.Add(name);
            dbItemModes[name] = stdMode;
        }

        private void RefreshDbList()
        {
            string q = txtSearch.Text.Trim();
            bool skillMode = chkSkillMode.Checked;
            bool filterActive = !skillMode && selectedCategory >= 0 && categoryFilterReady;
            lstDb.BeginUpdate();
            lstDb.Items.Clear();
            if (skillMode)
            {
                foreach (string s in dbSkills)
                {
                    if (q.Length == 0 || s.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0)
                        lstDb.Items.Add(s);
                }
            }
            else
            {
                foreach (string s in dbItems)
                {
                    if (q.Length > 0 && s.IndexOf(q, StringComparison.OrdinalIgnoreCase) < 0) continue;
                    if (filterActive)
                    {
                        int stdMode;
                        if (!dbItemModes.TryGetValue(s, out stdMode) || !ItemCategory.Match(selectedCategory, stdMode)) continue;
                    }
                    lstDb.Items.Add(s);
                }
            }
            lstDb.EndUpdate();
            if (filterActive)
            {
                lblDbSource.Text = "分类：" + AppSettings.SlotNames[selectedCategory] + "  显示 " + lstDb.Items.Count +
                    " 条 / 全部 " + dbItems.Count + " 条";
                lblDbSource.ForeColor = UiTheme.PrimarySoftText;
            }
            else
            {
                lblDbSource.Text = dbSummaryText;
                lblDbSource.ForeColor = dbSummaryColor;
            }
        }

        // =================== 地图 ===================
        private void OnMapAdd(object sender, EventArgs e)
        {
            MapSetting m = MapEditDialog.Show(this, "添加地图", null);
            if (m == null) return;
            ListViewItem it = new ListViewItem(new string[] { m.Map, m.MinLevel.ToString(), m.MaxDummies.ToString(), m.MinMonsters.ToString() });
            it.Checked = m.Enabled;
            lvMaps.Items.Add(it);
            MarkDirty();
        }

        private void OnMapEdit(object sender, EventArgs e)
        {
            if (lvMaps.SelectedItems.Count == 0) return;
            ListViewItem sel = lvMaps.SelectedItems[0];
            MapSetting cur = new MapSetting();
            cur.Map = sel.SubItems[0].Text.Trim();
            int v;
            if (!int.TryParse(sel.SubItems[1].Text, out v)) v = 0; cur.MinLevel = v;
            if (!int.TryParse(sel.SubItems[2].Text, out v)) v = 2; cur.MaxDummies = v;
            if (!int.TryParse(sel.SubItems[3].Text, out v)) v = 10; cur.MinMonsters = v;
            cur.Enabled = sel.Checked;
            MapSetting m = MapEditDialog.Show(this, "修改地图", cur);
            if (m == null) return;
            sel.SubItems[0].Text = m.Map;
            sel.SubItems[1].Text = m.MinLevel.ToString();
            sel.SubItems[2].Text = m.MaxDummies.ToString();
            sel.SubItems[3].Text = m.MinMonsters.ToString();
            sel.Checked = m.Enabled;
            MarkDirty();
        }

        private void OnMapDel(object sender, EventArgs e)
        {
            if (lvMaps.SelectedItems.Count > 0) { lvMaps.Items.Remove(lvMaps.SelectedItems[0]); MarkDirty(); }
        }
    }

    // ======================= 辅助类 =======================
    public class TextEditDialog : Form
    {
        private TextBox tb;
        private string resultText;
        public static string Show(IWin32Window owner, string title, string initial)
        {
            using (TextEditDialog d = new TextEditDialog())
            {
                d.Text = title;
                d.tb.Text = initial ?? "";
                if (d.ShowDialog(owner) == DialogResult.OK) return d.resultText;
                return null;
            }
        }
        public TextEditDialog()
        {
            this.ClientSize = new Size(540, 326);
            this.StartPosition = FormStartPosition.CenterParent;
            this.MinimizeBox = false; this.MaximizeBox = false;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.BackColor = UiTheme.Background;
            this.ForeColor = UiTheme.Text;
            this.Font = UiTheme.BodyFont;
            UiTheme.ApplyDarkTitleBar(this);
            Label hint = new Label();
            hint.Text = "文本内容（每行一条）";
            hint.ForeColor = UiTheme.Muted;
            hint.SetBounds(18, 14, 400, 20);
            this.Controls.Add(hint);
            tb = new TextBox();
            tb.Multiline = true; tb.ScrollBars = ScrollBars.Vertical;
            tb.SetBounds(18, 38, 504, 216);
            this.Controls.Add(tb);
            UiTheme.FrameInput(this, tb);
            UiButton ok = new UiButton(); ok.Text = "确定"; ok.SetBounds(340, 276, 84, 30);
            ok.Kind = UiButtonKind.Primary; ok.CornerRadius = 8;
            ok.Click += delegate(object s, EventArgs e) { resultText = tb.Text; this.DialogResult = DialogResult.OK; this.Close(); };
            UiButton cancel = new UiButton(); cancel.Text = "取消"; cancel.SetBounds(434, 276, 84, 30);
            cancel.Kind = UiButtonKind.Secondary; cancel.CornerRadius = 8;
            cancel.Click += delegate(object s, EventArgs e) { this.DialogResult = DialogResult.Cancel; this.Close(); };
            this.Controls.Add(ok); this.Controls.Add(cancel);
            this.AcceptButton = ok; this.CancelButton = cancel;
        }
    }

    public class MapEditDialog : Form
    {
        private TextBox tMap, tLv, tMax, tMin;
        private CheckBox chk;
        private MapSetting result;
        public static MapSetting Show(IWin32Window owner, string title, MapSetting cur)
        {
            using (MapEditDialog d = new MapEditDialog())
            {
                d.Text = title;
                if (cur != null)
                {
                    d.tMap.Text = cur.Map; d.tLv.Text = cur.MinLevel.ToString();
                    d.tMax.Text = cur.MaxDummies.ToString(); d.tMin.Text = cur.MinMonsters.ToString();
                    d.chk.Checked = cur.Enabled;
                }
                if (d.ShowDialog(owner) == DialogResult.OK) return d.result;
                return null;
            }
        }
        public MapEditDialog()
        {
            this.ClientSize = new Size(380, 244);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MinimizeBox = false; this.MaximizeBox = false;
            this.BackColor = UiTheme.Background;
            this.ForeColor = UiTheme.Text;
            this.Font = UiTheme.BodyFont;
            UiTheme.ApplyDarkTitleBar(this);
            int y = 22;
            Add("地图号:", 20, y, 100); tMap = AddText(128, y, 210, ""); y += 34;
            Add("等级下限:", 20, y, 100); tLv = AddText(128, y, 210, "0"); y += 34;
            Add("每图最多假人:", 20, y, 100); tMax = AddText(128, y, 210, "2"); y += 34;
            Add("至少怪数:", 20, y, 100); tMin = AddText(128, y, 210, "10"); y += 34;
            chk = new GoldCheckBox(); chk.Text = "启用"; chk.SetBounds(128, y, 80, 22); chk.Checked = true; this.Controls.Add(chk);
            UiButton ok = new UiButton(); ok.Text = "确定"; ok.SetBounds(182, 202, 80, 30);
            ok.Kind = UiButtonKind.Primary; ok.CornerRadius = 8;
            ok.Click += delegate(object s, EventArgs e) { OnOk(); };
            UiButton cancel = new UiButton(); cancel.Text = "取消"; cancel.SetBounds(274, 202, 84, 30);
            cancel.Kind = UiButtonKind.Secondary; cancel.CornerRadius = 8;
            cancel.Click += delegate(object s, EventArgs e) { this.DialogResult = DialogResult.Cancel; this.Close(); };
            this.Controls.Add(ok); this.Controls.Add(cancel);
            this.AcceptButton = ok; this.CancelButton = cancel;
        }
        private void Add(string text, int x, int y, int w)
        {
            Label l = new Label();
            l.Text = text;
            l.ForeColor = UiTheme.Text;
            l.SetBounds(x, y + 3, w, 20);
            this.Controls.Add(l);
        }
        private TextBox AddText(int x, int y, int w, string val)
        {
            TextBox t = new TextBox();
            t.SetBounds(x, y, w, 23);
            t.Text = val;
            this.Controls.Add(t);
            UiTheme.FrameInput(this, t);
            return t;
        }
        private void OnOk()
        {
            MapSetting m = new MapSetting();
            m.Map = tMap.Text.Trim();
            if (m.Map.Length == 0) { MessageBox.Show("地图号不能为空。"); return; }
            int v;
            if (!int.TryParse(tLv.Text.Trim(), out v)) v = 0; m.MinLevel = v;
            if (!int.TryParse(tMax.Text.Trim(), out v)) v = 2; m.MaxDummies = v;
            if (!int.TryParse(tMin.Text.Trim(), out v)) v = 10; m.MinMonsters = v;
            m.Enabled = chk.Checked;
            result = m;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
