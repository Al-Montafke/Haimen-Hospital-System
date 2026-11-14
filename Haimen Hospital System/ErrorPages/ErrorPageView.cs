using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Diagnostics;
using System.Drawing.Drawing2D;

namespace Haimen_Hospital_System
{
    /// <summary>The kinds of failure a full-page error view knows how to describe.</summary>
    public enum ErrorKind { NotFound, NoConnection, Unexpected, AccessDenied }

    /// <summary>
    /// A full-page, centred error composition: a rounded icon tile, a title, a message, an optional collapsible
    /// "Technical details" box and a Go back / Try again button row. Setting Kind fills in that kind's glyph, title,
    /// message and colour; anything set explicitly afterwards (Title, Message, IconGlyph, AccentColor) wins.
    /// It does no navigation itself: it raises BackRequested and RetryRequested for the host (the Dashboard).
    /// Everything painted here arrives with motion: the tile scales in, then each piece rises 14 px with a 60 ms
    /// stagger; the tile then floats gently while the page is visible.
    /// </summary>
    public partial class ErrorPageView : UserControl
    {
        private static readonly Font Mono = new("Consolas", 9f);
        private const TextFormatFlags Wrap = TextFormatFlags.NoPadding | TextFormatFlags.WordBreak | TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPrefix;

        private ErrorKind _kind = ErrorKind.Unexpected;
        private string? _title, _message, _glyph;
        private Color? _accent;
        private string _details = "";
        private bool _showDetails;
        private string _primaryText = "Go back";
        private string _secondaryText = "Try again";
        private bool _showSecondary = true;

        private readonly StaggerRise _rise = new(5);          // 0 tile, 1 title, 2 message, 3 details, 4 buttons
        private readonly Tween _detailsOpen = new(0f);
        private readonly Tween _toggleHover = new(0f);
        private readonly System.Windows.Forms.Timer _floatTimer = new() { Interval = 30 };
        private readonly Stopwatch _floatClock = Stopwatch.StartNew();

        // laid-out geometry (before rise offsets and float)
        private Rectangle _tile, _titleRect, _msgRect, _toggleRect, _boxRect;
        private int _boxFullHeight, _afterDetailsY;

        // ---- Designer-visible properties ----

        /// <summary>Which failure this page describes. Applies that kind's default glyph, title, message and colour.</summary>
        [Category("Error Page")]
        [Description("Which failure this page describes. Applies that kind's default icon, title, message and colour unless they are set explicitly.")]
        [DefaultValue(ErrorKind.Unexpected)]
        public ErrorKind Kind
        {
            get => _kind;
            set { _kind = value; Relayout(); }
        }

        /// <summary>The heading. Empty or unset uses the Kind's default.</summary>
        [Category("Error Page")]
        [Description("The heading. Leave unset to use the default for the Kind.")]
        [AllowNull]
        public string Title
        {
            get => _title ?? Defaults(_kind).title;
            set { _title = string.IsNullOrEmpty(value) ? null : value; Relayout(); }
        }
        private bool ShouldSerializeTitle() => _title != null;
        private void ResetTitle() { _title = null; Relayout(); }

        /// <summary>The explanation under the title. Empty or unset uses the Kind's default.</summary>
        [Category("Error Page")]
        [Description("The explanation under the title. Leave unset to use the default for the Kind.")]
        [AllowNull]
        public string Message
        {
            get => _message ?? Defaults(_kind).message;
            set { _message = string.IsNullOrEmpty(value) ? null : value; Relayout(); }
        }
        private bool ShouldSerializeMessage() => _message != null;
        private void ResetMessage() { _message = null; Relayout(); }

        /// <summary>Technical text (an exception, a status code) for the collapsible box. Empty hides the box.</summary>
        [Category("Error Page")]
        [Description("Technical text for the collapsible details box (for example an exception). Empty hides the box.")]
        [DefaultValue("")]
        [AllowNull]
        public string Details
        {
            get => _details;
            set { _details = value ?? ""; Relayout(); }
        }

        /// <summary>Whether the technical details box is expanded. Changing it animates the box open or closed.</summary>
        [Category("Error Page")]
        [Description("Whether the technical details box is expanded.")]
        [DefaultValue(false)]
        public bool ShowDetails
        {
            get => _showDetails;
            set
            {
                if (_showDetails == value) return;
                _showDetails = value;
                if (Motion.IsDesign(this) || !IsHandleCreated) _detailsOpen.Snap(value ? 1f : 0f);
                else _detailsOpen.To(value ? 1f : 0f, 280);
            }
        }

        /// <summary>Segoe Fluent Icons glyph in the tile. Unset uses the Kind's default.</summary>
        [Category("Error Page")]
        [Description("Segoe Fluent Icons glyph shown in the tile. Leave unset to use the default for the Kind.")]
        [AllowNull]
        public string IconGlyph
        {
            get => _glyph ?? Defaults(_kind).glyph;
            set { _glyph = string.IsNullOrEmpty(value) ? null : value; Invalidate(); }
        }
        private bool ShouldSerializeIconGlyph() => _glyph != null;
        private void ResetIconGlyph() { _glyph = null; Invalidate(); }

        /// <summary>Colour of the icon and the soft tile behind it. Unset uses the Kind's default.</summary>
        [Category("Error Page")]
        [Description("Colour of the icon and its soft tile. Leave unset to use the default for the Kind.")]
        public Color AccentColor
        {
            get => _accent ?? Defaults(_kind).accent;
            set { _accent = value; Invalidate(); }
        }
        private bool ShouldSerializeAccentColor() => _accent != null;
        private void ResetAccentColor() { _accent = null; Invalidate(); }

        /// <summary>Text of the primary button (raises BackRequested).</summary>
        [Category("Error Page")]
        [Description("Text of the primary button, which raises BackRequested.")]
        [DefaultValue("Go back")]
        [AllowNull]
        public string PrimaryActionText
        {
            get => _primaryText;
            set { _primaryText = value ?? ""; btnBack.Text = _primaryText; Relayout(); }
        }

        /// <summary>Text of the secondary button (raises RetryRequested).</summary>
        [Category("Error Page")]
        [Description("Text of the secondary button, which raises RetryRequested.")]
        [DefaultValue("Try again")]
        [AllowNull]
        public string SecondaryActionText
        {
            get => _secondaryText;
            set { _secondaryText = value ?? ""; btnRetry.Text = _secondaryText; Relayout(); }
        }

        /// <summary>Shows or hides the secondary "Try again" button.</summary>
        [Category("Error Page")]
        [Description("Shows or hides the secondary button.")]
        [DefaultValue(true)]
        public bool ShowSecondaryAction
        {
            get => _showSecondary;
            set { _showSecondary = value; Relayout(); }
        }

        /// <summary>Raised when the primary button ("Go back") is pressed. The host decides where back goes.</summary>
        [Category("Error Page")]
        [Description("Raised when the primary button is pressed.")]
        public event EventHandler? BackRequested;

        /// <summary>Raised when the secondary button ("Try again") is pressed. The host decides what to rebuild.</summary>
        [Category("Error Page")]
        [Description("Raised when the secondary button is pressed.")]
        public event EventHandler? RetryRequested;

        public ErrorPageView()
        {
            InitializeComponent();
            DoubleBuffered = true;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Theme.Background;
            Size = new Size(900, 560);

            btnBack.IconGlyph = Theme.Glyph.Back;
            btnRetry.IconGlyph = Theme.Glyph.Refresh;
            btnBack.Click += (_, _) => BackRequested?.Invoke(this, EventArgs.Empty);
            btnRetry.Click += (_, _) => RetryRequested?.Invoke(this, EventArgs.Empty);

            _rise.Changed += (_, _) => { PositionButtons(); Invalidate(); };
            _detailsOpen.Changed += (_, _) => { PositionButtons(); Invalidate(); };
            _toggleHover.Changed += (_, _) => Invalidate(_toggleRect);
            _floatTimer.Tick += (_, _) => { if (!IsDisposed) Invalidate(Rectangle.Inflate(_tile, 20, 24)); };

            if (Motion.IsDesign(this)) _rise.Complete();
        }

        /// <summary>Jumps the entrance to its finished state (previews, screenshots, reduced motion).</summary>
        public void SkipEntrance() => _rise.Complete();

        // ---- Defaults per kind ----

        private static (string glyph, string title, string message, Color accent) Defaults(ErrorKind kind) => kind switch
        {
            ErrorKind.NotFound => (Theme.Glyph.Search, "Page not found",
                "We couldn't find the page you were looking for. It may have been moved, renamed or no longer exists.", Theme.Primary),
            ErrorKind.NoConnection => (Theme.Glyph.WifiOff, "No connection",
                "We can't reach the hospital system right now. Check your network connection and try again.", Theme.Amber),
            ErrorKind.AccessDenied => (Theme.Glyph.Lock, "Access denied",
                "You don't have permission to open this page. If you think this is a mistake, please contact an administrator.", Theme.Accent),
            _ => (Theme.Glyph.Warning, "Something went wrong",
                "An unexpected error occurred. Your data is safe. Please try again, and report the problem if it keeps happening.", Theme.Danger),
        };

        // ---- Layout ----

        private void Relayout()
        {
            btnBack.Text = _primaryText;
            btnRetry.Text = _secondaryText;
            PerformLayout();
            Invalidate();
        }

        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);
            ComputeLayout();
            PositionButtons();
        }

        private static int MeasureHeight(string text, Font font, int width) =>
            string.IsNullOrEmpty(text) ? 0 : TextRenderer.MeasureText(text, font, new Size(width, 0), Wrap).Height;

        private void ComputeLayout()
        {
            int w = ClientSize.Width, h = ClientSize.Height;
            if (w <= 0 || h <= 0) return;

            int titleW = Math.Min(w - 48, 560), msgW = Math.Min(460, w - 48);
            int titleH = MeasureHeight(Title, Theme.Heading, titleW);
            int msgH = MeasureHeight(Message, Theme.Body, msgW);
            bool hasDetails = _details.Length > 0;
            int boxW = Math.Min(w - 48, 560);
            _boxFullHeight = hasDetails ? Math.Min(150, MeasureHeight(_details, Mono, boxW - 28) + 24) : 0;

            int total = 96 + 26 + titleH + 8 + msgH + (hasDetails ? 18 + 22 : 0) + 30 + 44;
            int y = Math.Max(20, (h - total) / 2 - 12);

            _tile = new Rectangle((w - 96) / 2, y, 96, 96);
            y += 96 + 26;
            _titleRect = new Rectangle((w - titleW) / 2, y, titleW, titleH);
            y += titleH + 8;
            _msgRect = new Rectangle((w - msgW) / 2, y, msgW, msgH);
            y += msgH;
            if (hasDetails)
            {
                y += 18;
                _toggleRect = new Rectangle(w / 2 - 80, y, 160, 22);
                y += 22 + 10;
                _boxRect = new Rectangle((w - boxW) / 2, y, boxW, _boxFullHeight);
            }
            else
            {
                _toggleRect = Rectangle.Empty;
                _boxRect = Rectangle.Empty;
            }
            _afterDetailsY = y;
        }

        private void PositionButtons()
        {
            if (ClientSize.Width <= 0) return;
            int w = ClientSize.Width;
            int open = _details.Length > 0 ? (int)Math.Round((_boxFullHeight + 4) * _detailsOpen.Value) : 0;
            int y = _afterDetailsY + open + 30 + _rise.Offset(4);

            int w1 = Math.Max(150, TextRenderer.MeasureText(_primaryText, btnBack.Font).Width + 78);
            int w2 = Math.Max(140, TextRenderer.MeasureText(_secondaryText, btnRetry.Font).Width + 78);
            int gap = 12;
            int total = _showSecondary ? w1 + gap + w2 : w1;
            int x = (w - total) / 2;

            bool shown = _rise.Progress(4) > 0.02f;
            btnBack.SetBounds(x, y, w1, 44);
            btnBack.Visible = shown;
            btnRetry.SetBounds(x + w1 + gap, y, w2, 44);
            btnRetry.Visible = shown && _showSecondary;
        }

        // ---- Painting ----

        private Color Faded(Color c, int item) => Theme.Lerp(Theme.Background, c, _rise.Progress(item));

        private int FloatOffset()
        {
            if (!_floatTimer.Enabled) return 0;
            double t = _floatClock.ElapsedMilliseconds % 3000 / 3000.0;
            return (int)Math.Round(Math.Sin(t * Math.PI * 2) * 3);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Theme.Background);
            if (_tile.Width == 0) ComputeLayout();

            PaintTile(g);

            TextRenderer.DrawText(g, Title, Theme.Heading, Shift(_titleRect, 1), Faded(Theme.Text, 1), Wrap);
            TextRenderer.DrawText(g, Message, Theme.Body, Shift(_msgRect, 2), Faded(Theme.TextMuted, 2), Wrap);

            if (_details.Length > 0) PaintDetails(g);
        }

        private Rectangle Shift(Rectangle r, int item) { r.Offset(0, _rise.Offset(item)); return r; }

        private void PaintTile(Graphics g)
        {
            float p = _rise.Progress(0);
            if (p <= 0.001f) return;
            Color accent = AccentColor;
            int alpha = (int)Math.Round(255 * p);
            float scale = 0.8f + 0.2f * p;
            int dy = _rise.Offset(0) + FloatOffset();
            var tile = _tile;
            tile.Offset(0, dy);
            float cx = tile.X + tile.Width / 2f, cy = tile.Y + tile.Height / 2f;

            // A soft shadow that breathes with the float
            int lift = FloatOffset();
            for (int i = 4; i >= 1; i--)
            {
                int sw = tile.Width - 26 + i * 6 - lift * 2, sh = 6 + i * 3;
                var s = new Rectangle(tile.X + (tile.Width - sw) / 2, _tile.Bottom + 8 + 4 - sh / 2 + 4, sw, sh);
                using var sb = new SolidBrush(Color.FromArgb((int)(alpha * 0.035f), accent));
                g.FillEllipse(sb, s);
            }

            var state = g.Save();
            g.TranslateTransform(cx, cy);
            g.ScaleTransform(scale, scale);
            g.TranslateTransform(-cx, -cy);

            using (var path = Shapes.RoundedRect(tile, 28))
            {
                using var fill = new SolidBrush(Color.FromArgb(alpha, Theme.Lerp(Color.White, accent, 0.14f)));
                using var pen = new Pen(Color.FromArgb(alpha, Theme.Lerp(Theme.Border, accent, 0.3f)), 1.5f);
                g.FillPath(fill, path);
                g.DrawPath(pen, path);
            }

            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
            using var font = new Font(Theme.IconFamily, 38f, FontStyle.Regular, GraphicsUnit.Pixel);
            using var brush = new SolidBrush(Color.FromArgb(alpha, accent));
            using var fmt = new StringFormat(StringFormat.GenericTypographic)
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center,
                FormatFlags = StringFormatFlags.NoWrap,
            };
            g.DrawString(IconGlyph, font, brush, new RectangleF(tile.X, tile.Y, tile.Width, tile.Height + 2), fmt);
            g.Restore(state);
        }

        private void PaintDetails(Graphics g)
        {
            float p = _rise.Progress(3);
            if (p <= 0.001f) return;
            var toggle = Shift(_toggleRect, 3);
            Color toggleColor = Theme.Lerp(Theme.Lerp(Theme.Background, Theme.TextMuted, p), Theme.PrimaryDark, _toggleHover.Value * p);

            using (var iconFont = new Font(Theme.IconFamily, 8f))
            {
                string chevron = _detailsOpen.Value > 0.5f ? Theme.Glyph.ChevronUp : Theme.Glyph.ChevronDown;
                var label = TextRenderer.MeasureText("Technical details", Theme.SmallBold, Size.Empty, TextFormatFlags.NoPadding);
                int totalW = label.Width + 8 + 12;
                int x = toggle.X + (toggle.Width - totalW) / 2;
                TextRenderer.DrawText(g, "Technical details", Theme.SmallBold, new Rectangle(x, toggle.Y, label.Width + 2, toggle.Height), toggleColor,
                    TextFormatFlags.NoPadding | TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
                TextRenderer.DrawText(g, chevron, iconFont, new Rectangle(x + label.Width + 8, toggle.Y, 14, toggle.Height), toggleColor,
                    TextFormatFlags.NoPadding | TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
            }

            int boxH = (int)Math.Round(_boxFullHeight * _detailsOpen.Value);
            if (boxH < 4) return;
            var box = new Rectangle(_boxRect.X, _boxRect.Y + _rise.Offset(3), _boxRect.Width, boxH);
            using var path = Shapes.RoundedRect(box, 12);
            using (var fill = new SolidBrush(Theme.Lerp(Theme.Background, Theme.Surface, p)))
                g.FillPath(fill, path);
            using (var pen = new Pen(Theme.Lerp(Theme.Background, Theme.Border, p)))
                g.DrawPath(pen, path);

            var oldClip = g.Clip;
            g.SetClip(path, CombineMode.Intersect);
            TextRenderer.DrawText(g, _details, Mono, new Rectangle(box.X + 14, box.Y + 12, box.Width - 28, _boxFullHeight - 24),
                Theme.Lerp(Theme.Surface, Theme.Text, _detailsOpen.Value * p),
                TextFormatFlags.NoPadding | TextFormatFlags.WordBreak | TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            g.Clip = oldClip;
        }

        // ---- Details toggle ----

        private Rectangle ToggleHit()
        {
            var r = Shift(_toggleRect, 3);
            r.Inflate(6, 4);
            return r;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            bool over = _details.Length > 0 && ToggleHit().Contains(e.Location);
            Cursor = over ? Cursors.Hand : Cursors.Default;
            _toggleHover.To(over ? 1f : 0f, 160);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _toggleHover.To(0f, 220);
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            if (e.Button == MouseButtons.Left && _details.Length > 0 && ToggleHit().Contains(e.Location))
                ShowDetails = !ShowDetails;
        }

        // ---- Life cycle: play the entrance once, float while visible ----

        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            SyncAnimation();
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            SyncAnimation();
        }

        private void SyncAnimation()
        {
            if (IsDisposed) return;
            if (Motion.IsDesign(this)) { _floatTimer.Stop(); return; }
            if (Visible && IsHandleCreated)
            {
                // Waits for the page slide (340 ms) to settle before the content starts to rise
                _rise.Play(260);
                if (SystemInformation.UIEffectsEnabled) _floatTimer.Start();
            }
            else _floatTimer.Stop();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _floatTimer.Dispose();
                _rise.Dispose();
                _detailsOpen.Dispose();
                _toggleHover.Dispose();
                components?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
