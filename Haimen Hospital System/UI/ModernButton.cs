using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace Haimen_Hospital_System
{
    public enum ButtonVariant { Primary, Soft, Ghost, Danger }

    /// <summary>
    /// Rounded, self-painted button. The fill eases between its resting and hover colour,
    /// pressing nudges it in, and a disabled button goes flat grey.
    /// </summary>
    public class ModernButton : Button
    {
        private readonly Tween _hover = new(0f);
        private readonly Tween _press = new(0f);
        private readonly Tween _recolour = new(1f);   // 0 = the colours before a variant change, 1 = the new ones
        private Color _oldFill, _oldFore;
        private ButtonVariant _variant = ButtonVariant.Primary;
        private int _radius = 11;
        private string _iconGlyph = "";

        [DefaultValue(ButtonVariant.Primary)]
        public ButtonVariant Variant
        {
            get => _variant;
            set
            {
                if (_variant == value) return;
                var (rest, hot, text, textHot, _) = Palette();
                _oldFill = Theme.Lerp(rest, hot, _hover.Value);
                _oldFore = Theme.Lerp(text, textHot, _hover.Value);
                _variant = value;
                if (IsHandleCreated && Visible && !Motion.IsDesign(this))
                {
                    _recolour.Snap(0f);
                    _recolour.To(1f, 200);
                }
                Invalidate();
            }
        }

        [DefaultValue(11)]
        public int Radius { get => _radius; set { _radius = value; Invalidate(); } }

        /// <summary>Optional Segoe Fluent Icons glyph drawn before the text.</summary>
        [DefaultValue("")]
        public string IconGlyph { get => _iconGlyph; set { _iconGlyph = value ?? ""; Invalidate(); } }

        public ModernButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                     | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Font = Theme.BodyBold;
            Cursor = Cursors.Hand;
            Size = new Size(120, 40);
            _hover.Changed += (_, _) => Invalidate();
            _press.Changed += (_, _) => Invalidate();
            _recolour.Changed += (_, _) => Invalidate();
        }

        // Colours for the current variant: resting fill, hover fill, text, text on hover.
        private (Color rest, Color hot, Color text, Color textHot, Color? border) Palette() => _variant switch
        {
            ButtonVariant.Soft => (Theme.PrimarySoft, Color.FromArgb(247, 214, 202), Theme.PrimaryDark, Theme.PrimaryDark, null),
            ButtonVariant.Ghost => (Theme.Surface, Theme.Background, Theme.Text, Theme.Text, Theme.Border),
            ButtonVariant.Danger => (Theme.DangerSoft, Theme.Danger, Theme.Danger, Color.White, null),
            _ => (Theme.Primary, Theme.PrimaryDark, Color.White, Color.White, null),
        };

        protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); if (!Motion.IsDesign(this)) _hover.To(1f, 160); }
        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); _hover.To(0f, 220); _press.To(0f, 120); }
        protected override void OnMouseDown(MouseEventArgs mevent) { base.OnMouseDown(mevent); if (mevent.Button == MouseButtons.Left) _press.To(1f, 80); }
        protected override void OnMouseUp(MouseEventArgs mevent) { base.OnMouseUp(mevent); _press.To(0f, 140); }
        protected override void OnEnabledChanged(EventArgs e) { base.OnEnabledChanged(e); Invalidate(); }
        protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); Invalidate(); }
        protected override void OnLostFocus(EventArgs e) { base.OnLostFocus(e); Invalidate(); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Theme.BackgroundOf(Parent));

            var (rest, hot, text, textHot, border) = Palette();
            Color fill = Theme.Lerp(rest, hot, _hover.Value);
            Color fore = Theme.Lerp(text, textHot, _hover.Value);
            if (_recolour.Value < 1f)
            {
                fill = Theme.Lerp(_oldFill, fill, _recolour.Value);
                fore = Theme.Lerp(_oldFore, fore, _recolour.Value);
            }

            if (!Enabled)
            {
                fill = Color.FromArgb(240, 235, 228);
                fore = Color.FromArgb(160, 160, 172);
                border = null;
            }

            // Pressing shrinks the face by a pixel or two.
            int inset = (int)Math.Round(_press.Value * 1.5f);
            var rect = new Rectangle(inset, inset, Width - 1 - inset * 2, Height - 1 - inset * 2);
            using var path = Shapes.RoundedRect(rect, _radius);
            using var brush = new SolidBrush(fill);
            g.FillPath(brush, path);
            if (border != null)
            {
                using var pen = new Pen(Theme.Lerp(border.Value, Theme.Primary, _hover.Value * 0.5f));
                g.DrawPath(pen, path);
            }
            if (Focused && ShowFocusCues)
            {
                var ring = rect; ring.Inflate(-3, -3);
                using var ringPath = Shapes.RoundedRect(ring, Math.Max(2, _radius - 3));
                using var ringPen = new Pen(Color.FromArgb(120, fore), 1.25f);
                g.DrawPath(ringPen, ringPath);
            }

            DrawContent(g, rect, fore);
        }

        private void DrawContent(Graphics g, Rectangle rect, Color fore)
        {
            var flags = TextFormatFlags.NoPadding | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine;
            if (string.IsNullOrEmpty(_iconGlyph))
            {
                TextRenderer.DrawText(g, Text, Font, rect, fore, flags | TextFormatFlags.HorizontalCenter);
                return;
            }

            using var iconFont = new Font(Theme.IconFamily, Font.Size + 1f);
            Size iconSize = TextRenderer.MeasureText(g, _iconGlyph, iconFont, new Size(200, 100), TextFormatFlags.NoPadding);
            Size textSize = string.IsNullOrEmpty(Text) ? Size.Empty : TextRenderer.MeasureText(g, Text, Font, new Size(1000, 100), TextFormatFlags.NoPadding);
            int gap = textSize.Width > 0 ? 9 : 0;
            int total = iconSize.Width + gap + textSize.Width;
            int x = rect.X + (rect.Width - total) / 2;
            var iconRect = new Rectangle(x, rect.Y, iconSize.Width, rect.Height);
            TextRenderer.DrawText(g, _iconGlyph, iconFont, iconRect, fore, flags);
            if (textSize.Width > 0)
                TextRenderer.DrawText(g, Text, Font, new Rectangle(x + iconSize.Width + gap, rect.Y, textSize.Width + 2, rect.Height), fore, flags);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) { _hover.Dispose(); _press.Dispose(); _recolour.Dispose(); }
            base.Dispose(disposing);
        }
    }
}
