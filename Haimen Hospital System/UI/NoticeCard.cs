using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace Haimen_Hospital_System
{
    /// <summary>
    /// A soft teal banner with a Segoe Fluent icon and a short message. Used under a list to say something
    /// useful (a reminder, a hint) instead of leaving the column empty.
    /// </summary>
    public class NoticeCard : Control
    {
        private string _iconGlyph = "";
        private string _message = "";

        [DefaultValue("")]
        public string IconGlyph { get => _iconGlyph; set { _iconGlyph = value ?? ""; Invalidate(); } }

        [DefaultValue("")]
        public string Message { get => _message; set { _message = value ?? ""; Invalidate(); } }

        public NoticeCard()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw
                     | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Size = new Size(440, 84);
            Font = Theme.Body;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Theme.BackgroundOf(Parent));

            var body = new Rectangle(6, 3, Width - 13, Height - 8);
            using (var path = Shapes.RoundedRect(body, 14))
            {
                using var fill = new SolidBrush(Theme.AccentSoft);
                g.FillPath(fill, path);
            }

            using var iconFont = new Font(Theme.IconFamily, 16f);
            TextRenderer.DrawText(g, _iconGlyph, iconFont, new Rectangle(body.X + 18, body.Y, 36, body.Height), Theme.Accent,
                TextFormatFlags.NoPadding | TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
            TextRenderer.DrawText(g, _message, Font, new Rectangle(body.X + 62, body.Y + 6, body.Width - 80, body.Height - 12), Theme.Text,
                TextFormatFlags.NoPadding | TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.WordBreak);
        }
    }
}
