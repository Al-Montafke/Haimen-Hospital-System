using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace Haimen_Hospital_System
{
    public enum ChipTone { Teal, Coral, Muted, Danger }

    /// <summary>A Label drawn as a small rounded pill with a status dot. Drop-in replacement for a Label.</summary>
    public class ChipLabel : Label
    {
        private ChipTone _tone = ChipTone.Teal;
        private bool _showDot = true;

        [DefaultValue(ChipTone.Teal)]
        public ChipTone Tone { get => _tone; set { _tone = value; Invalidate(); } }

        [DefaultValue(true)]
        public bool ShowDot { get => _showDot; set { _showDot = value; PerformLayoutAndRefresh(); } }

        public ChipLabel()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            AutoSize = true;
            Font = Theme.SmallBold;
            BackColor = Color.Transparent;
        }

        private void PerformLayoutAndRefresh() { if (AutoSize) { Size = GetPreferredSize(Size.Empty); } Invalidate(); }

        public override Size GetPreferredSize(Size proposedSize)
        {
            var text = TextRenderer.MeasureText(string.IsNullOrEmpty(Text) ? " " : Text, Font, new Size(2000, 100), TextFormatFlags.NoPadding);
            return new Size(text.Width + 22 + (_showDot ? 12 : 0), text.Height + 8);
        }

        protected override void OnTextChanged(EventArgs e) { base.OnTextChanged(e); PerformLayoutAndRefresh(); }
        protected override void OnFontChanged(EventArgs e) { base.OnFontChanged(e); PerformLayoutAndRefresh(); }

        private (Color back, Color fore, Color? line) Colours() => _tone switch
        {
            ChipTone.Coral => (Theme.PrimarySoft, Theme.PrimaryDark, null),
            ChipTone.Muted => (Theme.Background, Theme.TextMuted, Theme.Border),
            ChipTone.Danger => (Theme.DangerSoft, Theme.Danger, null),
            _ => (Theme.AccentSoft, Theme.Accent, null),
        };

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Theme.BackgroundOf(Parent));
            var (back, fore, line) = Colours();
            var pill = new Rectangle(0, 0, Width - 1, Height - 1);
            using var path = Shapes.RoundedRect(pill, Height / 2);
            using (var fill = new SolidBrush(back)) g.FillPath(fill, path);
            if (line != null) { using var pen = new Pen(line.Value); g.DrawPath(pen, path); }

            int textLeft = 11;
            if (_showDot)
            {
                using var dot = new SolidBrush(fore);
                g.FillEllipse(dot, 10, Height / 2f - 3f, 6, 6);
                textLeft = 22;
            }
            TextRenderer.DrawText(g, Text, Font, new Rectangle(textLeft, 0, Width - textLeft - 4, Height), fore,
                TextFormatFlags.NoPadding | TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
        }
    }

    /// <summary>The hospital mark: a rounded square with a plus sign.</summary>
    public class LogoMark : Control
    {
        private bool _onDark = true;

        /// <summary>True: translucent white tile (for the gradient). False: solid coral tile.</summary>
        [DefaultValue(true)]
        public bool OnDark { get => _onDark; set { _onDark = value; Invalidate(); } }

        public LogoMark()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor | ControlStyles.ResizeRedraw, true);
            BackColor = Color.Transparent;
            Size = new Size(40, 40);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var r = new Rectangle(0, 0, Width - 1, Height - 1);
            using var path = Shapes.RoundedRect(r, Math.Max(6, Width * 3 / 10));
            using var fill = new SolidBrush(_onDark ? Color.FromArgb(56, 255, 255, 255) : Theme.Primary);
            g.FillPath(fill, path);

            float cx = Width / 2f, cy = Height / 2f, arm = Width * 0.22f, th = Math.Max(2.5f, Width * 0.1f);
            using var pen = new Pen(Color.White, th) { StartCap = LineCap.Round, EndCap = LineCap.Round };
            g.DrawLine(pen, cx - arm, cy, cx + arm, cy);
            g.DrawLine(pen, cx, cy - arm, cx, cy + arm);
        }
    }

    /// <summary>Circle with initials, used for the signed-in user.</summary>
    public class Avatar : Control
    {
        private string _initials = "";

        [DefaultValue("")]
        public string Initials { get => _initials; set { _initials = value ?? ""; Invalidate(); } }

        public Avatar()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor | ControlStyles.ResizeRedraw, true);
            BackColor = Color.Transparent;
            Size = new Size(40, 40);
        }

        /// <summary>"Elena Rostova" becomes "ER".</summary>
        public static string InitialsOf(string? name)
        {
            var parts = (name ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries).Where(w => w.TrimEnd('.') is not ("Dr" or "dr")).ToArray();
            if (parts.Length == 0) return "";
            if (parts.Length == 1) return parts[0][..1].ToUpperInvariant();
            return (parts[0][..1] + parts[^1][..1]).ToUpperInvariant();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var fill = new SolidBrush(Theme.AccentSoft);
            g.FillEllipse(fill, 0, 0, Width - 1, Height - 1);
            using var font = new Font(Theme.TextFamily, Math.Max(8f, Height * 0.26f), FontStyle.Bold);
            TextRenderer.DrawText(g, _initials, font, new Rectangle(0, 0, Width, Height), Theme.Accent,
                TextFormatFlags.NoPadding | TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }

    /// <summary>
    /// Picture shown in a circle (or rounded square), cropped to fill. Has an Image property like PictureBox;
    /// with no image it draws a coral gradient disc with the initials.
    /// </summary>
    public class RoundPicture : Control
    {
        private Image? _image;
        private string _initials = "";
        private bool _circle = true;
        private int _radius = 14;

        [DefaultValue(null)]
        [Localizable(true)]
        public Image? Image { get => _image; set { _image = value; Invalidate(); } }

        [DefaultValue("")]
        public string Initials { get => _initials; set { _initials = value ?? ""; Invalidate(); } }

        /// <summary>True: a circle. False: a rounded square using Radius.</summary>
        [DefaultValue(true)]
        public bool Circle { get => _circle; set { _circle = value; Invalidate(); } }

        [DefaultValue(14)]
        public int Radius { get => _radius; set { _radius = value; Invalidate(); } }

        public RoundPicture()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor | ControlStyles.ResizeRedraw, true);
            BackColor = Color.Transparent;
            Size = new Size(58, 58);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            var r = new Rectangle(0, 0, Width - 1, Height - 1);
            using var path = _circle ? EllipsePath(r) : Shapes.RoundedRect(r, _radius);

            if (_image != null)
            {
                var state = g.Save();
                g.SetClip(path, CombineMode.Intersect);
                // "Cover": scale so the image fills the shape, crop the overflow, keep the top (faces).
                float scale = Math.Max((float)Width / _image.Width, (float)Height / _image.Height);
                float w = _image.Width * scale, h = _image.Height * scale;
                g.DrawImage(_image, (Width - w) / 2f, Math.Min(0, (Height - h) * 0.2f), w, h);
                g.Restore(state);
            }
            else
            {
                using var brush = new LinearGradientBrush(r, Theme.Primary, Theme.PrimaryDark, 140f);
                g.FillPath(brush, path);
                using var font = new Font(Theme.DisplayFamily, Math.Max(8f, Height * 0.3f), FontStyle.Bold);
                TextRenderer.DrawText(g, _initials, font, new Rectangle(0, 0, Width, Height), Color.White,
                    TextFormatFlags.NoPadding | TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }

        private static GraphicsPath EllipsePath(Rectangle r)
        {
            var p = new GraphicsPath();
            p.AddEllipse(r);
            return p;
        }
    }
}
