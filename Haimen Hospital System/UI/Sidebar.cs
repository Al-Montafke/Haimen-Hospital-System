using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace Haimen_Hospital_System
{
    /// <summary>
    /// One row in the sidebar: an icon glyph and a label. Transparent, so the Sidebar's sliding
    /// selection pill shows through behind it. With IsGroupLabel it becomes a small uppercase heading.
    /// </summary>
    public class NavItem : Control
    {
        private static readonly Font SubFont = new(Theme.TextFamily, 9.75f);
        private static readonly Font SubFontBold = new(Theme.TextFamily, 9.75f, FontStyle.Bold);
        private readonly Tween _hover = new(0f);
        private readonly Tween _select = new(0f);
        private string _iconGlyph = "";
        private int _indent;
        private bool _selected;
        private bool _isGroupLabel;

        [DefaultValue("")]
        public string IconGlyph { get => _iconGlyph; set { _iconGlyph = value ?? ""; Invalidate(); } }

        /// <summary>0 = top level, 1 = sub-item (shifted right, slightly smaller).</summary>
        [DefaultValue(0)]
        public int Indent { get => _indent; set { _indent = value; Invalidate(); } }

        /// <summary>Set by Sidebar.MoveTo. Use MoveTo rather than setting this by hand.</summary>
        [DefaultValue(false)]
        public bool Selected
        {
            get => _selected;
            set { if (_selected == value) return; _selected = value; _select.To(value ? 1f : 0f, 240); }
        }

        /// <summary>A non-clickable heading such as APPOINTMENTS.</summary>
        [DefaultValue(false)]
        public bool IsGroupLabel
        {
            get => _isGroupLabel;
            set { _isGroupLabel = value; TabStop = !value; Cursor = value ? Cursors.Default : Cursors.Hand; Invalidate(); }
        }

        public NavItem()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor
                     | ControlStyles.ResizeRedraw | ControlStyles.Selectable | ControlStyles.StandardClick, true);
            BackColor = Color.Transparent;
            Cursor = Cursors.Hand;
            Size = new Size(208, 42);
            Font = Theme.Body;
            TabStop = true;
            _hover.Changed += (_, _) => Invalidate();
            _select.Changed += (_, _) => Invalidate();
        }

        protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); if (!_isGroupLabel && !Motion.IsDesign(this)) _hover.To(1f, 140); }
        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); _hover.To(0f, 200); }
        protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); Invalidate(); }
        protected override void OnLostFocus(EventArgs e) { base.OnLostFocus(e); Invalidate(); }

        protected override void OnClick(EventArgs e)
        {
            if (_isGroupLabel) return;
            base.OnClick(e);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (!_isGroupLabel && (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space)) { OnClick(EventArgs.Empty); e.Handled = true; }
        }

        protected override bool IsInputKey(Keys keyData) => keyData == Keys.Enter || base.IsInputKey(keyData);

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var flags = TextFormatFlags.NoPadding | TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine;

            if (_isGroupLabel)
            {
                TextRenderer.DrawText(g, Text.ToUpperInvariant(), Theme.Caption, new Rectangle(14, 4, Width - 20, Height - 4), Theme.TextMuted, flags);
                return;
            }

            float h = _hover.Value, s = _select.Value;

            // Faint hover tint (the selected pill is painted by the Sidebar underneath)
            if (h > 0.01f && s < 0.99f)
            {
                using var path = Shapes.RoundedRect(new Rectangle(0, 0, Width - 1, Height - 1), 11);
                using var tint = new SolidBrush(Color.FromArgb((int)(h * (1f - s) * 150), Theme.Background));
                g.FillPath(tint, path);
            }

            Color idle = Theme.Lerp(Theme.TextMuted, Theme.Text, h);
            Color fore = Theme.Lerp(idle, Theme.PrimaryDark, s);
            int x = 12 + _indent * 10;

            if (!string.IsNullOrEmpty(_iconGlyph))
            {
                using var iconFont = new Font(Theme.IconFamily, _indent > 0 ? 11f : 12.5f);
                TextRenderer.DrawText(g, _iconGlyph, iconFont, new Rectangle(x, 0, 26, Height), fore, flags);
                x += _indent > 0 ? 30 : 34;
            }
            else x += 4;

            var font = _indent > 0 ? (s > 0.5f ? SubFontBold : SubFont) : (s > 0.5f ? Theme.BodyBold : Theme.Body);
            TextRenderer.DrawText(g, Text, font, new Rectangle(x, 0, Width - x - 8, Height), fore, flags);

            if (Focused && ShowFocusCues)
            {
                using var pen = new Pen(Color.FromArgb(110, Theme.Primary), 1.25f) { DashStyle = DashStyle.Dot };
                using var path = Shapes.RoundedRect(new Rectangle(1, 1, Width - 3, Height - 3), 10);
                g.DrawPath(pen, path);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) { _hover.Dispose(); _select.Dispose(); }
            base.Dispose(disposing);
        }
    }

    /// <summary>
    /// Replaces the MenuStrip. Holds NavItems, draws a rounded selection pill behind them and
    /// slides it to the chosen item with ease-out.
    /// </summary>
    public class Sidebar : Panel
    {
        private readonly Tween _slide = new(0f);
        private NavItem? _selected;
        private float _pillTop, _pillFrom, _pillTo, _pillHeight = 42;
        private bool _pillPlaced;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public NavItem? SelectedItem => _selected;

        public Sidebar()
        {
            DoubleBuffered = true;
            SetStyle(ControlStyles.ResizeRedraw | ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint, true);
            BackColor = Theme.Surface;
            _slide.Easing = Motion.EaseOutCubic;
            _slide.Changed += (_, _) =>
            {
                _pillTop = _pillFrom + (_pillTo - _pillFrom) * _slide.Value;
                Invalidate();
            };
        }

        /// <summary>Selects the item and slides the pill to it. The first call places the pill without animating.</summary>
        public void MoveTo(NavItem item, bool animate = true)
        {
            if (item.IsGroupLabel) return;
            if (_selected != null && _selected != item) _selected.Selected = false;
            _selected = item;
            item.Selected = true;

            _pillFrom = _pillTop;
            _pillTo = item.Top;
            _pillHeight = item.Height;
            if (!_pillPlaced || !animate || Motion.IsDesign(this) || !IsHandleCreated)
            {
                _pillPlaced = true;
                _slide.Snap(1f);
                _pillTop = _pillTo;
                Invalidate();
            }
            else
            {
                _slide.Snap(0f);
                _slide.To(1f, 380);
            }
        }

        protected override void OnLayout(LayoutEventArgs levent)
        {
            base.OnLayout(levent);
            // Keep the pill glued to the selected item if the layout moves it.
            if (_selected != null && !_slide.Running)
            {
                _pillTop = _selected.Top; _pillTo = _selected.Top; _pillHeight = _selected.Height;
            }
        }

        protected override void OnPaintBackground(PaintEventArgs e) { }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(BackColor);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            if (_selected != null && _pillPlaced)
            {
                var pill = new Rectangle(_selected.Left, (int)Math.Round(_pillTop), _selected.Width - 1, (int)_pillHeight - 1);
                using var path = Shapes.RoundedRect(pill, 11);
                using var fill = new SolidBrush(Theme.PrimarySoft);
                g.FillPath(fill, path);
            }

            using var line = new Pen(Theme.Border);
            g.DrawLine(line, Width - 1, 0, Width - 1, Height);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _slide.Dispose();
            base.Dispose(disposing);
        }
    }
}
