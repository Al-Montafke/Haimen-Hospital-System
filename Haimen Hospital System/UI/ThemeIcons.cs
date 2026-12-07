using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace Haimen_Hospital_System
{
    public static partial class Theme
    {
        /// <summary>Amber used for "degraded" and "no connection" states (between teal and danger).</summary>
        public static readonly Color Amber = Color.FromArgb(183, 121, 31);

        private static System.Drawing.Icon? _errorIcon;

        /// <summary>
        /// The small danger-coloured icon every ErrorProvider in the app shows beside an invalid input.
        /// Built once from a Segoe Fluent glyph and shared, so assign it to ErrorProvider.Icon at runtime.
        /// </summary>
        public static System.Drawing.Icon ErrorIcon()
        {
            if (_errorIcon != null) return _errorIcon;
            const int size = 16;
            using var bmp = new Bitmap(size, size);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = TextRenderingHint.AntiAlias;
                using var font = new Font(IconFamily, 13f, FontStyle.Regular, GraphicsUnit.Pixel);
                using var brush = new SolidBrush(Danger);
                using var fmt = new StringFormat(StringFormat.GenericTypographic)
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center,
                    FormatFlags = StringFormatFlags.NoWrap,
                };
                g.DrawString(Glyph.Warning, font, brush, new RectangleF(0, 0, size, size + 1), fmt);
            }
            _errorIcon = System.Drawing.Icon.FromHandle(bmp.GetHicon());
            return _errorIcon;
        }
    }
}
