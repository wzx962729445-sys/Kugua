using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace FakeConsole
{
    /// <summary>暗金典藏版：黑曜石底色、古金描边、羊皮纸文字。</summary>
    public static class UiTheme
    {
        // 页面与卡片
        public static readonly Color Background = Color.FromArgb(10, 11, 14);
        public static readonly Color Surface = Color.FromArgb(20, 22, 27);
        public static readonly Color SurfaceDeep = Color.FromArgb(14, 16, 20);
        public static readonly Color Text = Color.FromArgb(231, 223, 207);
        public static readonly Color Muted = Color.FromArgb(164, 151, 128);
        public static readonly Color Border = Color.FromArgb(60, 48, 31);
        public static readonly Color BorderStrong = Color.FromArgb(112, 86, 52);

        // 古金色系
        public static readonly Color Gold = Color.FromArgb(214, 168, 92);
        public static readonly Color GoldBright = Color.FromArgb(245, 214, 150);
        public static readonly Color GoldPale = Color.FromArgb(236, 211, 161);
        public static readonly Color GoldDark = Color.FromArgb(156, 113, 56);
        public static readonly Color GoldDeep = Color.FromArgb(92, 67, 35);

        // 输入框与列表
        public static readonly Color InputBackground = Color.FromArgb(12, 14, 18);
        public static readonly Color InputDisabled = Color.FromArgb(23, 25, 29);
        public static readonly Color InputBorder = Color.FromArgb(61, 50, 34);
        public static readonly Color DisabledText = Color.FromArgb(94, 88, 77);
        public static readonly Color RowAlt = Color.FromArgb(16, 18, 22);
        public static readonly Color SelectionBack = Color.FromArgb(62, 46, 24);
        public static readonly Color SelectionText = Color.FromArgb(255, 230, 174);
        public static readonly Color Divider = Color.FromArgb(41, 34, 24);

        // 语义色
        public static readonly Color Primary = Color.FromArgb(211, 170, 96);
        public static readonly Color PrimaryHover = Color.FromArgb(232, 195, 128);
        public static readonly Color PrimaryPressed = Color.FromArgb(170, 129, 65);
        public static readonly Color PrimarySoft = Color.FromArgb(43, 33, 19);
        public static readonly Color PrimarySoftBorder = Color.FromArgb(117, 90, 49);
        public static readonly Color PrimarySoftText = Color.FromArgb(236, 201, 132);

        public static readonly Color DangerText = Color.FromArgb(228, 146, 134);
        public static readonly Color DangerBack = Color.FromArgb(43, 22, 20);
        public static readonly Color DangerBorder = Color.FromArgb(98, 49, 43);
        public static readonly Color SuccessText = Color.FromArgb(145, 185, 122);

        public static readonly Color HeaderStart = Color.FromArgb(7, 8, 10);
        public static readonly Color HeaderEnd = Color.FromArgb(31, 22, 11);
        public static readonly Color HeaderSubtitle = Color.FromArgb(181, 167, 143);
        public static readonly Color HeaderBadge = Color.FromArgb(24, 18, 11);
        public static readonly Color HeaderBadgeBorder = Color.FromArgb(142, 108, 60);

        // 字体
        public static readonly Font BodyFont = new Font("Microsoft YaHei UI", 9F);
        public static readonly Font BodyBoldFont = new Font("Microsoft YaHei UI", 9F, FontStyle.Bold);
        public static readonly Font SmallFont = new Font("Microsoft YaHei UI", 8F);
        public static readonly Font SectionFont = new Font("Microsoft YaHei UI", 9F, FontStyle.Bold);
        public static readonly Font HeaderTitleFont = new Font("Microsoft YaHei UI", 15F, FontStyle.Bold);
        public static readonly Font HeaderLatinFont = new Font("Palatino Linotype", 17F, FontStyle.Bold);
        public static readonly Font HeaderSubtitleFont = new Font("Microsoft YaHei UI", 8.5F);
        public static readonly Font HeaderBadgeFont = new Font("Palatino Linotype", 9.5F, FontStyle.Bold);
        public static readonly Font NavFont = new Font("Microsoft YaHei UI", 10F);
        public static readonly Font NavActiveFont = new Font("Microsoft YaHei UI", 10F, FontStyle.Bold);
        public static readonly Font CategoryFont = new Font("Microsoft YaHei UI", 8F);
        public static readonly Font CategoryActiveFont = new Font("Microsoft YaHei UI", 8F, FontStyle.Bold);

        public static GraphicsPath RoundedRect(RectangleF rect, float radius)
        {
            GraphicsPath path = new GraphicsPath();
            if (radius <= 0)
            {
                path.AddRectangle(rect);
                return path;
            }
            float d = radius * 2f;
            if (d > rect.Width) d = rect.Width;
            if (d > rect.Height) d = rect.Height;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        public static void DrawDiamond(Graphics g, float cx, float cy, float radius, Color color)
        {
            PointF[] pts = new PointF[]
            {
                new PointF(cx, cy - radius), new PointF(cx + radius, cy),
                new PointF(cx, cy + radius), new PointF(cx - radius, cy)
            };
            using (SolidBrush b = new SolidBrush(color)) g.FillPolygon(b, pts);
        }

        public static void DrawCheckGlyph(Graphics g, Rectangle rect, bool isChecked, bool enabled, bool highlight)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            RectangleF r = new RectangleF(rect.X + 0.5f, rect.Y + 0.5f, rect.Width - 1f, rect.Height - 1f);
            using (GraphicsPath p = RoundedRect(r, 3f))
            {
                if (isChecked)
                {
                    Color top = enabled ? (highlight ? Color.FromArgb(255, 232, 166) : GoldBright) : Color.FromArgb(112, 103, 85);
                    Color bottom = enabled ? GoldDark : Color.FromArgb(73, 66, 54);
                    using (LinearGradientBrush br = new LinearGradientBrush(r, top, bottom, 90f))
                        g.FillPath(br, p);
                }
                else
                {
                    using (SolidBrush br = new SolidBrush(InputBackground)) g.FillPath(br, p);
                }
                Color border = !enabled ? Color.FromArgb(52, 47, 40)
                    : (isChecked ? GoldPale : (highlight ? Gold : BorderStrong));
                using (Pen pen = new Pen(border, 1f)) g.DrawPath(pen, p);
            }
            if (isChecked)
            {
                using (Pen tick = new Pen(enabled ? Color.FromArgb(28, 19, 9) : Color.FromArgb(42, 38, 32), 2f))
                {
                    tick.StartCap = LineCap.Round;
                    tick.EndCap = LineCap.Round;
                    tick.LineJoin = LineJoin.Round;
                    float s = rect.Width / 15f;
                    g.DrawLines(tick, new PointF[]
                    {
                        new PointF(rect.X + 3.5f * s, rect.Y + 7.6f * s),
                        new PointF(rect.X + 6.3f * s, rect.Y + 10.4f * s),
                        new PointF(rect.X + 11.4f * s, rect.Y + 4.6f * s)
                    });
                }
            }
        }

        public static void ApplyDarkTitleBar(Form form)
        {
            if (form == null) return;
            form.HandleCreated += delegate(object sender, EventArgs e)
            {
                SetDarkTitleBarAttributes(form.Handle);
            };
            form.Shown += delegate { SetDarkTitleBarAttributes(form.Handle); };
            if (form.IsHandleCreated)
                SetDarkTitleBarAttributes(form.Handle);
        }

        private static void SetDarkTitleBarAttributes(IntPtr handle)
        {
            try
            {
                int on = 1;
                // Windows 10 20H1+ / Windows 11；旧版 Windows 10 使用 19。
                DwmSetWindowAttribute(handle, 20, ref on, sizeof(int));
                DwmSetWindowAttribute(handle, 19, ref on, sizeof(int));
            }
            catch { }
        }

        /// <summary>输入框：去掉系统灰边，改为黑曜石底和金色描边。</summary>
        public static void FrameInput(Control host, TextBox tb)
        {
            if (host == null || tb == null) return;
            int w = tb.Width, h = tb.Height;
            tb.BorderStyle = BorderStyle.None;
            tb.BackColor = InputBackground;
            tb.ForeColor = Text;
            tb.Font = BodyFont;
            tb.AutoSize = false;
            tb.SetBounds(tb.Left, tb.Top, w, h);
            tb.HandleCreated += delegate { ApplyInputMargins(tb); };
            if (tb.IsHandleCreated) ApplyInputMargins(tb);
            tb.SizeChanged += delegate { if (tb.Multiline && tb.IsHandleCreated) ApplyInputMargins(tb); };
            tb.Enter += delegate { if (host.IsHandleCreated) host.Invalidate(); };
            tb.Leave += delegate { if (host.IsHandleCreated) host.Invalidate(); };
            tb.EnabledChanged += delegate { if (host.IsHandleCreated) host.Invalidate(); };
            host.Paint += delegate(object sender, PaintEventArgs e)
            {
                if (tb.IsDisposed) return;
                Rectangle r = tb.Bounds;
                r.Inflate(1, 1);
                Color c = !tb.Enabled ? Color.FromArgb(42, 38, 32) : (tb.Focused ? Gold : InputBorder);
                using (Pen pen = new Pen(c, 1f))
                    e.Graphics.DrawRectangle(pen, r.X, r.Y, Math.Max(1, r.Width - 1), Math.Max(1, r.Height - 1));
            };
        }

        private static void ApplyInputMargins(TextBox tb)
        {
            try
            {
                if (tb.Multiline)
                {
                    RECT rc = new RECT();
                    rc.Left = 7;
                    rc.Top = 6;
                    rc.Right = Math.Max(8, tb.ClientSize.Width - 7);
                    rc.Bottom = Math.Max(7, tb.ClientSize.Height - 6);
                    SendMessageRect(tb.Handle, 0xB3, IntPtr.Zero, ref rc);
                }
                else
                {
                    int margins = (6 & 0xFFFF) | (6 << 16);
                    SendMessageValue(tb.Handle, 0xD3, (IntPtr)3, (IntPtr)margins);
                }
            }
            catch { }
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct RECT { public int Left, Top, Right, Bottom; }

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        [DllImport("user32.dll", EntryPoint = "SendMessageW")]
        private static extern IntPtr SendMessageRect(IntPtr hwnd, int msg, IntPtr wParam, ref RECT lParam);

        [DllImport("user32.dll", EntryPoint = "SendMessageW")]
        private static extern IntPtr SendMessageValue(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam);
    }

    public enum UiButtonKind
    {
        Primary,
        Secondary,
        Danger,
        Nav,
        Category
    }

    /// <summary>开启双缓冲的 Panel，减少重绘时的闪烁。</summary>
    public class BufferedPanel : Panel
    {
        public BufferedPanel()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
        }
    }

    /// <summary>暗金卡片：圆角、古金描边和菱形标题标记。</summary>
    public class GoldCard : Panel
    {
        public GoldCard()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = UiTheme.Surface;
            ForeColor = UiTheme.Text;
            Font = UiTheme.SectionFont;
            TabStop = false;
        }

        protected override void OnResize(EventArgs eventargs)
        {
            base.OnResize(eventargs);
            if (Width > 2 && Height > 2)
            {
                using (GraphicsPath path = UiTheme.RoundedRect(new RectangleF(0, 0, Width, Height), 10f))
                {
                    Region old = Region;
                    Region = new Region(path);
                    if (old != null) old.Dispose();
                }
            }
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            e.Graphics.Clear(BackColor);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            RectangleF full = new RectangleF(0, 0, Width, Height);
            using (GraphicsPath path = UiTheme.RoundedRect(new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f), 9.5f))
            {
                using (LinearGradientBrush bg = new LinearGradientBrush(full,
                    Color.FromArgb(24, 27, 32), Color.FromArgb(17, 19, 23), 90f))
                    g.FillPath(bg, path);
                using (Pen border = new Pen(UiTheme.Border, 1f))
                    g.DrawPath(border, path);
            }
            using (LinearGradientBrush topLine = new LinearGradientBrush(new RectangleF(0, 0, Math.Max(1, Width), 3f),
                Color.FromArgb(90, 211, 172, 104), Color.FromArgb(0, 211, 172, 104), 0f))
            {
                using (Pen pen = new Pen(topLine, 1f))
                    g.DrawLine(pen, 14, 1.2f, Math.Max(15, Width - 14), 1.2f);
            }

            if (!string.IsNullOrEmpty(Text))
            {
                UiTheme.DrawDiamond(g, 13.5f, 11f, 3.2f, Color.FromArgb(220, 222, 180, 107));
                TextRenderer.DrawText(g, Text, Font, new Point(24, 2), UiTheme.GoldPale,
                    TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);
                Size ts = TextRenderer.MeasureText(Text, Font, new Size(2000, 40),
                    TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
                int lineX = 24 + ts.Width + 12;
                if (lineX < Width - 28)
                {
                    using (LinearGradientBrush lineBrush = new LinearGradientBrush(
                        new Point(lineX, 0), new Point(Width - 14, 0),
                        Color.FromArgb(120, 151, 117, 66), Color.FromArgb(0, 151, 117, 66)))
                    using (Pen pen = new Pen(lineBrush, 1f))
                        g.DrawLine(pen, lineX, 11, Width - 14, 11);
                }
            }
            base.OnPaint(e);
        }
    }

    /// <summary>暗金按钮：金箔主按钮、黑金次按钮、暗红危险按钮和导航/分类按钮。</summary>
    public class UiButton : Button
    {
        private UiButtonKind _kind = UiButtonKind.Secondary;
        private bool _active;
        private bool _hover;
        private bool _down;
        private int _corner = 8;

        public UiButtonKind Kind
        {
            get { return _kind; }
            set { if (_kind != value) { _kind = value; Invalidate(); } }
        }

        public bool Active
        {
            get { return _active; }
            set { if (_active != value) { _active = value; Invalidate(); } }
        }

        public int CornerRadius
        {
            get { return _corner; }
            set { _corner = Math.Max(0, value); Invalidate(); }
        }

        public UiButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            UseVisualStyleBackColor = false;
            Font = UiTheme.BodyFont;
            Cursor = Cursors.Hand;
            TabStop = true;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Color parent = Parent != null ? Parent.BackColor : UiTheme.Background;
            if (parent.A == 0) parent = UiTheme.Background;
            g.Clear(parent);

            Color back, back2, fore, border;
            bool gradient;
            ResolveColors(parent, out back, out back2, out fore, out border, out gradient);
            RectangleF rect = new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f);
            using (GraphicsPath path = UiTheme.RoundedRect(rect, _corner))
            {
                if (gradient)
                {
                    using (LinearGradientBrush brush = new LinearGradientBrush(
                        new RectangleF(0, 0, Math.Max(1, Width), Math.Max(1, Height)), back, back2, 90f))
                        g.FillPath(brush, path);
                }
                else
                {
                    using (SolidBrush brush = new SolidBrush(back)) g.FillPath(brush, path);
                }
                if (border.A > 0)
                {
                    using (Pen pen = new Pen(border, 1f)) g.DrawPath(pen, path);
                }
                if (_kind == UiButtonKind.Nav && _active && Enabled)
                {
                    using (Pen line = new Pen(Color.FromArgb(190, UiTheme.Gold), 1.4f))
                        g.DrawLine(line, 16, Height - 4, Math.Max(17, Width - 16), Height - 4);
                }
            }

            TextFormatFlags flags = TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                                    TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix;
            int textTop = (_kind == UiButtonKind.Nav && _active) ? -1 : 0;
            TextRenderer.DrawText(g, Text, Font, new Rectangle(3, textTop, Width - 6, Height), fore, flags);

            if (Focused && ShowFocusCues)
            {
                using (Pen fp = new Pen(Color.FromArgb(180, 188, 154, 97), 1f))
                {
                    fp.DashStyle = DashStyle.Dot;
                    g.DrawRectangle(fp, 4, 4, Math.Max(1, Width - 9), Math.Max(1, Height - 9));
                }
            }
        }

        private void ResolveColors(Color parent, out Color back, out Color back2, out Color fore, out Color border, out bool gradient)
        {
            gradient = false;
            if (!Enabled)
            {
                back = Color.FromArgb(24, 26, 30);
                back2 = back;
                fore = UiTheme.DisabledText;
                border = Color.FromArgb(42, 37, 30);
                return;
            }

            switch (_kind)
            {
                case UiButtonKind.Primary:
                    gradient = true;
                    if (_down) { back = Color.FromArgb(196, 153, 83); back2 = Color.FromArgb(142, 102, 45); }
                    else if (_hover) { back = Color.FromArgb(249, 225, 174); back2 = Color.FromArgb(190, 140, 69); }
                    else { back = Color.FromArgb(236, 202, 138); back2 = Color.FromArgb(162, 116, 53); }
                    fore = Color.FromArgb(25, 17, 8);
                    border = Color.FromArgb(248, 222, 167);
                    return;
                case UiButtonKind.Danger:
                    gradient = true;
                    if (_down) { back = Color.FromArgb(30, 16, 15); back2 = Color.FromArgb(20, 11, 11); }
                    else if (_hover) { back = Color.FromArgb(70, 36, 32); back2 = Color.FromArgb(45, 23, 21); }
                    else { back = Color.FromArgb(53, 28, 25); back2 = Color.FromArgb(33, 18, 17); }
                    fore = UiTheme.DangerText;
                    border = _hover ? Color.FromArgb(168, 95, 85) : UiTheme.DangerBorder;
                    return;
                case UiButtonKind.Nav:
                    if (_active)
                    {
                        gradient = true;
                        if (_down) { back = Color.FromArgb(52, 40, 22); back2 = Color.FromArgb(35, 27, 14); }
                        else if (_hover) { back = Color.FromArgb(78, 59, 32); back2 = Color.FromArgb(50, 38, 20); }
                        else { back = Color.FromArgb(62, 47, 25); back2 = Color.FromArgb(39, 29, 14); }
                        fore = UiTheme.GoldBright;
                        border = _hover ? Color.FromArgb(190, 151, 91) : Color.FromArgb(142, 109, 59);
                    }
                    else if (_down || _hover)
                    {
                        gradient = true;
                        back = _down ? Color.FromArgb(28, 24, 18) : Color.FromArgb(36, 30, 22);
                        back2 = Color.FromArgb(20, 17, 13);
                        fore = UiTheme.GoldPale;
                        border = Color.FromArgb(67, 52, 31);
                    }
                    else
                    {
                        back = parent; back2 = parent; fore = UiTheme.Muted; border = Color.Transparent;
                    }
                    return;
                case UiButtonKind.Category:
                    gradient = true;
                    if (_active)
                    {
                        if (_down) { back = Color.FromArgb(204, 165, 96); back2 = Color.FromArgb(150, 108, 51); }
                        else if (_hover) { back = Color.FromArgb(249, 223, 167); back2 = Color.FromArgb(184, 135, 66); }
                        else { back = Color.FromArgb(234, 199, 132); back2 = Color.FromArgb(173, 125, 60); }
                        fore = Color.FromArgb(31, 20, 8);
                        border = Color.FromArgb(243, 215, 159);
                    }
                    else if (_down || _hover)
                    {
                        back = _down ? Color.FromArgb(27, 22, 16) : Color.FromArgb(42, 35, 24);
                        back2 = _down ? Color.FromArgb(18, 16, 12) : Color.FromArgb(27, 22, 16);
                        fore = UiTheme.GoldPale;
                        border = _hover ? Color.FromArgb(132, 101, 57) : Color.FromArgb(86, 68, 43);
                    }
                    else
                    {
                        back = Color.FromArgb(27, 30, 35); back2 = Color.FromArgb(20, 22, 26);
                        fore = Color.FromArgb(214, 203, 184);
                        border = Color.FromArgb(55, 45, 31);
                    }
                    return;
                default:
                    gradient = true;
                    if (_down) { back = Color.FromArgb(28, 25, 20); back2 = Color.FromArgb(18, 16, 13); }
                    else if (_hover) { back = Color.FromArgb(50, 43, 30); back2 = Color.FromArgb(33, 27, 18); }
                    else { back = Color.FromArgb(35, 38, 44); back2 = Color.FromArgb(24, 27, 32); }
                    fore = _hover ? UiTheme.GoldBright : Color.FromArgb(227, 217, 199);
                    border = _hover ? Color.FromArgb(143, 108, 58) : Color.FromArgb(71, 57, 37);
                    return;
            }
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; _down = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs mevent) { _down = true; Invalidate(); base.OnMouseDown(mevent); }
        protected override void OnMouseUp(MouseEventArgs mevent) { _down = false; Invalidate(); base.OnMouseUp(mevent); }
        protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }
        protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
        protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }
    }

    /// <summary>黑金复选框。</summary>
    public class GoldCheckBox : CheckBox
    {
        private bool _hover;

        public GoldCheckBox()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            ForeColor = UiTheme.Text;
            Font = UiTheme.BodyFont;
            Cursor = Cursors.Hand;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaintBackground(e);
            Graphics g = e.Graphics;
            int box = 15;
            Rectangle glyph = new Rectangle(1, (Height - box) / 2, box, box);
            UiTheme.DrawCheckGlyph(g, glyph, Checked, Enabled, _hover);
            Rectangle textRect = new Rectangle(22, 0, Math.Max(0, Width - 22), Height);
            Color fore = Enabled ? ForeColor : UiTheme.DisabledText;
            TextRenderer.DrawText(g, Text, Font, textRect, fore,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine |
                TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
            if (Focused && ShowFocusCues)
            {
                using (Pen p = new Pen(Color.FromArgb(150, 184, 147, 90), 1f))
                {
                    p.DashStyle = DashStyle.Dot;
                    g.DrawRectangle(p, textRect.X + 1, 3, Math.Max(1, textRect.Width - 3), Math.Max(1, Height - 7));
                }
            }
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnCheckedChanged(EventArgs e) { Invalidate(); base.OnCheckedChanged(e); }
        protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }
    }

    /// <summary>黑金单选框。</summary>
    public class GoldRadioButton : RadioButton
    {
        private bool _hover;

        public GoldRadioButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            ForeColor = UiTheme.Text;
            Font = UiTheme.BodyFont;
            Cursor = Cursors.Hand;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaintBackground(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int size = 15;
            RectangleF r = new RectangleF(1.5f, (Height - size) / 2f + 0.5f, size - 1f, size - 1f);
            using (SolidBrush bg = new SolidBrush(UiTheme.InputBackground)) g.FillEllipse(bg, r);
            Color ring = !Enabled ? Color.FromArgb(52, 47, 40) : (Checked ? UiTheme.GoldPale : (_hover ? UiTheme.Gold : UiTheme.BorderStrong));
            using (Pen pen = new Pen(ring, 1.2f)) g.DrawEllipse(pen, r);
            if (Checked)
            {
                RectangleF dot = new RectangleF(r.X + 4f, r.Y + 4f, r.Width - 8f, r.Height - 8f);
                using (LinearGradientBrush br = new LinearGradientBrush(dot,
                    Enabled ? UiTheme.GoldBright : Color.FromArgb(108, 99, 82),
                    Enabled ? UiTheme.GoldDark : Color.FromArgb(75, 68, 56), 90f))
                    g.FillEllipse(br, dot);
            }
            Rectangle textRect = new Rectangle(22, 0, Math.Max(0, Width - 22), Height);
            Color fore = Enabled ? ForeColor : UiTheme.DisabledText;
            TextRenderer.DrawText(g, Text, Font, textRect, fore,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
            if (Focused && ShowFocusCues)
            {
                using (Pen p = new Pen(Color.FromArgb(150, 184, 147, 90), 1f))
                {
                    p.DashStyle = DashStyle.Dot;
                    g.DrawRectangle(p, textRect.X + 1, 3, Math.Max(1, textRect.Width - 3), Math.Max(1, Height - 7));
                }
            }
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnCheckedChanged(EventArgs e) { Invalidate(); base.OnCheckedChanged(e); }
        protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }
    }

    /// <summary>黑金下拉列表，选中项使用古金高亮。</summary>
    public class DarkListBox : ListBox
    {
        public DarkListBox()
        {
            DrawMode = DrawMode.OwnerDrawFixed;
            BorderStyle = BorderStyle.None;
            BackColor = UiTheme.InputBackground;
            ForeColor = UiTheme.Text;
            Font = UiTheme.BodyFont;
            ItemHeight = 22;
            IntegralHeight = false;
        }

        protected override void OnDrawItem(DrawItemEventArgs e)
        {
            Graphics g = e.Graphics;
            if (e.Index < 0)
            {
                using (SolidBrush b = new SolidBrush(BackColor)) g.FillRectangle(b, e.Bounds);
                return;
            }
            bool selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            Rectangle r = e.Bounds;
            if (selected)
            {
                using (LinearGradientBrush br = new LinearGradientBrush(r,
                    Color.FromArgb(80, 59, 29), Color.FromArgb(46, 35, 20), 0f))
                    g.FillRectangle(br, r);
                using (SolidBrush edge = new SolidBrush(UiTheme.Gold)) g.FillRectangle(edge, r.X, r.Y, 2, r.Height);
            }
            else
            {
                using (SolidBrush b = new SolidBrush((e.Index % 2 == 0) ? UiTheme.InputBackground : UiTheme.RowAlt))
                    g.FillRectangle(b, r);
            }
            TextRenderer.DrawText(g, Items[e.Index].ToString(), Font,
                new Rectangle(r.X + 10, r.Y, Math.Max(0, r.Width - 14), r.Height),
                selected ? UiTheme.SelectionText : ForeColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine |
                TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }
    }

    /// <summary>暗金表格：自绘深色表头、隔行底色、古金选中行和复选框。</summary>
    public class DarkListView : ListView
    {
        private bool _fitLastColumn;
        private bool _refitting;

        /// <summary>让最后一列自动填满剩余宽度，避免出现横向滚动条。</summary>
        public bool FitLastColumn
        {
            get { return _fitLastColumn; }
            set
            {
                _fitLastColumn = value;
                if (value) RefitLastColumn();
            }
        }

        public DarkListView()
        {
            OwnerDraw = true;
            View = System.Windows.Forms.View.Details;
            FullRowSelect = true;
            HideSelection = false;
            BorderStyle = BorderStyle.None;
            BackColor = UiTheme.InputBackground;
            ForeColor = UiTheme.Text;
            Font = UiTheme.BodyFont;
            GridLines = false;
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);
            DoubleBuffered = true;
            DrawColumnHeader += OnDrawColumnHeader;
            DrawItem += OnDrawItem;
            DrawSubItem += OnDrawSubItem;
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            RefitLastColumn();
        }

        protected override void OnClientSizeChanged(EventArgs e)
        {
            base.OnClientSizeChanged(e);
            RefitLastColumn();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            RefitLastColumn();
        }

        private void RefitLastColumn()
        {
            if (!_fitLastColumn || _refitting || !IsHandleCreated || Columns.Count == 0) return;
            _refitting = true;
            try
            {
                int total = 0;
                for (int i = 0; i < Columns.Count - 1; i++) total += Columns[i].Width;
                int available = ClientSize.Width - total;
                if (available < 40) available = 40;
                if (Columns[Columns.Count - 1].Width != available)
                    Columns[Columns.Count - 1].Width = available;
            }
            finally { _refitting = false; }
        }

        private void OnDrawColumnHeader(object sender, DrawListViewColumnHeaderEventArgs e)
        {
            Graphics g = e.Graphics;
            Rectangle b = e.Bounds;
            using (LinearGradientBrush bg = new LinearGradientBrush(b,
                Color.FromArgb(37, 31, 22), Color.FromArgb(22, 20, 16), 90f))
                g.FillRectangle(bg, b);
            using (Pen line = new Pen(UiTheme.Divider, 1f))
            {
                if (e.ColumnIndex > 0) g.DrawLine(line, b.X, b.Y + 5, b.X, b.Bottom - 6);
                g.DrawLine(line, b.Left, b.Bottom - 1, b.Right, b.Bottom - 1);
            }
            using (Pen glow = new Pen(Color.FromArgb(95, 155, 120, 69), 1f))
                g.DrawLine(glow, b.Left, b.Bottom - 2, b.Right, b.Bottom - 2);
            TextRenderer.DrawText(g, e.Header.Text, UiTheme.BodyBoldFont,
                new Rectangle(b.X + 8, b.Y, Math.Max(0, b.Width - 14), b.Height),
                UiTheme.GoldPale, TextFormatFlags.Left | TextFormatFlags.VerticalCenter |
                TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }

        private void OnDrawItem(object sender, DrawListViewItemEventArgs e)
        {
            Graphics g = e.Graphics;
            Rectangle row = new Rectangle(0, e.Bounds.Top, ClientSize.Width, e.Bounds.Height);
            if (e.Item.Selected)
            {
                using (LinearGradientBrush br = new LinearGradientBrush(row,
                    Color.FromArgb(83, 61, 30), Color.FromArgb(45, 34, 19), 0f))
                    g.FillRectangle(br, row);
                using (SolidBrush edge = new SolidBrush(UiTheme.Gold))
                    g.FillRectangle(edge, row.X, row.Y, 2, row.Height);
            }
            else
            {
                Color back = (e.Item.Index % 2 == 0) ? UiTheme.InputBackground : UiTheme.RowAlt;
                using (SolidBrush b = new SolidBrush(back)) g.FillRectangle(b, row);
            }
            using (Pen line = new Pen(UiTheme.Divider, 1f))
                g.DrawLine(line, row.Left, row.Bottom - 1, row.Right, row.Bottom - 1);
        }

        private void OnDrawSubItem(object sender, DrawListViewSubItemEventArgs e)
        {
            if (e.ColumnIndex < 0 || e.SubItem == null) return;
            Graphics g = e.Graphics;
            Rectangle b = e.Bounds;
            bool selected = e.Item.Selected;
            int textX = b.X + 6;
            if (CheckBoxes && e.ColumnIndex == 0)
            {
                int box = 14;
                // 复选框画在 ListView 原生状态图标区域，点击热区与画面位置保持一致。
                Rectangle glyph = new Rectangle(3, b.Y + (b.Height - box) / 2, box, box);
                UiTheme.DrawCheckGlyph(g, glyph, e.Item.Checked, true, false);
                textX = b.X + 24;
            }
            else if (e.ColumnIndex == 0 && !CheckBoxes)
            {
                textX = b.X + 8;
            }
            Color fore = selected ? UiTheme.SelectionText : (e.ColumnIndex == 0 ? UiTheme.GoldPale : UiTheme.Text);
            TextRenderer.DrawText(g, e.SubItem.Text, Font,
                new Rectangle(textX, b.Y, Math.Max(0, b.Right - textX - 5), b.Height), fore,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine |
                TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }
    }
}
