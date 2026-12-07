using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace Haimen_Hospital_System
{
    /// <summary>
    /// The one place that knows the app's look: palette, fonts and helpers.
    /// Palette "B" (coral and teal) from the approved concept.
    /// </summary>
    public static partial class Theme
    {
        // ---- Palette ----
        public static readonly Color Primary = Color.FromArgb(212, 97, 63);        // coral
        public static readonly Color PrimaryDark = Color.FromArgb(179, 78, 48);    // hover / pressed / link text
        public static readonly Color PrimarySoft = Color.FromArgb(251, 230, 222);  // highlights
        public static readonly Color Accent = Color.FromArgb(43, 119, 113);        // teal
        public static readonly Color AccentSoft = Color.FromArgb(220, 238, 236);
        public static readonly Color Background = Color.FromArgb(250, 247, 242);   // creamy page
        public static readonly Color Surface = Color.White;                        // cards
        public static readonly Color Text = Color.FromArgb(43, 45, 66);
        public static readonly Color TextMuted = Color.FromArgb(102, 106, 126);
        public static readonly Color Border = Color.FromArgb(236, 229, 220);
        public static readonly Color Danger = Color.FromArgb(180, 35, 24);
        public static readonly Color DangerSoft = Color.FromArgb(253, 231, 228);

        // ---- Font families (fall back on machines without the Windows 11 fonts) ----
        public static readonly string TextFamily = Pick("Segoe UI Variable Text", "Segoe UI");
        public static readonly string DisplayFamily = Pick("Segoe UI Variable Display", "Segoe UI");
        public static readonly string IconFamily = Pick("Segoe Fluent Icons", "Segoe MDL2 Assets");

        // ---- Fonts ----
        public static readonly Font Body = new(TextFamily, 10.5f);
        public static readonly Font BodyBold = new(TextFamily, 10.5f, FontStyle.Bold);
        public static readonly Font Small = new(TextFamily, 9f);
        public static readonly Font SmallBold = new(TextFamily, 9f, FontStyle.Bold);
        public static readonly Font Caption = new(TextFamily, 8.25f, FontStyle.Bold);   // UPPERCASE labels
        public static readonly Font Heading = new(DisplayFamily, 20f, FontStyle.Bold);  // "Sign in"
        public static readonly Font Title = new(DisplayFamily, 15.75f, FontStyle.Bold); // top bar
        public static readonly Font Subheading = new(DisplayFamily, 11.25f, FontStyle.Bold); // card headings
        public static readonly Font Icon = new(IconFamily, 12f);

        // ---- Common icon glyphs (Segoe Fluent Icons) ----
        public static class Glyph
        {
            public const string Home = "", Calendar = "", Document = "", Clock = "",
                Bug = "", People = "", Contact = "", Add = "", Search = "",
                SignOut = "", Mail = "", Lock = "", Warning = "", Edit = "",
                Check = "", Contact2 = "", Info = "", Health = "", Refresh = "", Back = "", Globe = "", Blocked = "",
                ErrorBadge = "", WifiOff = "", Key = "", Drive = "", Library = "", IdCard = "",
                ChevronDown = "", ChevronUp = "";
        }

        private static string Pick(string wanted, string fallback)
        {
            try
            {
                using var fonts = new InstalledFontCollection();
                return fonts.Families.Any(f => f.Name == wanted) ? wanted : fallback;
            }
            catch { return fallback; }
        }

        public static Font MakeFont(string family, float size, FontStyle style = FontStyle.Regular) => new(family, size, style);

        /// <summary>The colour actually showing behind a control, so rounded corners blend in.</summary>
        public static Color BackgroundOf(Control? c)
        {
            while (c != null)
            {
                if (c is CardPanel card) return card.CardColor;
                if (c.BackColor.A == 255 && c.BackColor != SystemColors.Control) return c.BackColor;
                c = c.Parent;
            }
            return Background;
        }

        public static Color Lerp(Color a, Color b, float t)
        {
            t = Math.Clamp(t, 0f, 1f);
            return Color.FromArgb(
                (int)Math.Round(a.A + (b.A - a.A) * t),
                (int)Math.Round(a.R + (b.R - a.R) * t),
                (int)Math.Round(a.G + (b.G - a.G) * t),
                (int)Math.Round(a.B + (b.B - a.B) * t));
        }
    }

    public static class Shapes
    {
        /// <summary>Rectangle with rounded corners.</summary>
        public static GraphicsPath RoundedRect(Rectangle r, int radius)
        {
            var path = new GraphicsPath();
            if (radius <= 0 || r.Width <= 0 || r.Height <= 0) { path.AddRectangle(r); return path; }
            int d = Math.Min(radius * 2, Math.Min(r.Width, r.Height));
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
