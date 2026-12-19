using System.Reflection;

namespace Haimen_Hospital_System
{
    public static partial class Theme
    {
        /// <summary>
        /// Walks a form or control tree and remaps the OLD blue palette onto the new one, so screens
        /// that are not hand-redesigned yet still look coherent. Safe to call more than once.
        /// Call it in the constructor right after InitializeComponent().
        /// </summary>
        public static void Apply(Control root)
        {
            if (root is Form form)
            {
                var back = Remap(form.BackColor, root, isBack: true);
                if (back != form.BackColor) form.BackColor = back;
            }
            ApplyTo(root, isRoot: true);
        }

        private static void ApplyTo(Control c, bool isRoot)
        {
            bool ours = c is CardPanel or ModernButton or RoundedInput or GradientPanel or NavItem or Sidebar
                or ChipLabel or Avatar or LogoMark or RoundPicture;

            if (!ours)
            {
                if (c is not Form)
                {
                    var back = Remap(c.BackColor, c, isBack: true);
                    if (back != c.BackColor) c.BackColor = back;
                }
                var fore = Remap(c.ForeColor, c, isBack: false);
                if (fore != c.ForeColor) c.ForeColor = fore;
            }

            if (!isRoot || c is not Form) ReplaceFont(c);

            // Panels, cards and labels draw off-screen first, so they never flash while something moves
            if (ours || c is ScrollableControl or Label)
                DoubleBufferedProperty?.SetValue(c, true);

            switch (c)
            {
                case LinkLabel link:
                    link.LinkColor = PrimaryDark;
                    link.ActiveLinkColor = Primary;
                    link.VisitedLinkColor = PrimaryDark;
                    link.LinkBehavior = LinkBehavior.HoverUnderline;
                    break;
                case Button b when b.GetType() == typeof(Button):
                    StyleButton(b);
                    break;
                case ComboBox combo:
                    StyleCombo(combo);
                    break;
                case DateTimePicker picker:
                    StyleDatePicker(picker);
                    break;
                case ListView list:
                    StyleListView(list);
                    break;
                case TextBoxBase:
                    c.ForeColor = Text;
                    break;
                case DataGridView grid:
                    StyleGrid(grid);
                    break;
            }

            if (c is RoundedInput) return; // its inner TextBox is styled by the control itself
            foreach (Control child in c.Controls) ApplyTo(child, isRoot: false);
        }

        private static readonly PropertyInfo? DoubleBufferedProperty =
            typeof(Control).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);

        private static void StyleButton(Button b)
        {
            bool onLight = b.BackColor == Surface || b.BackColor == SystemColors.Control;
            b.FlatStyle = FlatStyle.Flat;
            b.Cursor = Cursors.Hand;
            b.UseVisualStyleBackColor = false;
            if (b.BackColor == Danger)
            {
                b.FlatAppearance.BorderSize = 0;
                b.FlatAppearance.MouseOverBackColor = Color.FromArgb(150, 28, 19);
                b.FlatAppearance.MouseDownBackColor = Color.FromArgb(130, 24, 16);
            }
            else if (onLight)
            {
                b.BackColor = Surface;
                b.ForeColor = Text;
                b.FlatAppearance.BorderSize = 1;
                b.FlatAppearance.BorderColor = Border;
                b.FlatAppearance.MouseOverBackColor = PrimarySoft;
                b.FlatAppearance.MouseDownBackColor = PrimarySoft;
            }
            else
            {
                b.FlatAppearance.BorderSize = 0;
                b.FlatAppearance.MouseOverBackColor = PrimaryDark;
                b.FlatAppearance.MouseDownBackColor = PrimaryDark;
            }
        }

        private static void StyleGrid(DataGridView g)
        {
            g.BackgroundColor = Background;
            g.GridColor = Border;
            g.BorderStyle = BorderStyle.None;
            g.EnableHeadersVisualStyles = false;
            g.ColumnHeadersDefaultCellStyle.BackColor = PrimarySoft;
            g.ColumnHeadersDefaultCellStyle.ForeColor = PrimaryDark;
            g.DefaultCellStyle.SelectionBackColor = PrimarySoft;
            g.DefaultCellStyle.SelectionForeColor = Text;
            g.DefaultCellStyle.ForeColor = Text;
            g.DefaultCellStyle.BackColor = Surface;
        }

        // Old (blue) palette -> new (coral and teal) palette.
        private static Color Remap(Color c, Control owner, bool isBack)
        {
            if (c.IsEmpty) return c;

            // System colours
            if (c == SystemColors.ButtonFace || c == SystemColors.Control) return isBack ? (owner is Form or UserControl ? Background : Surface) : c;
            if (c == SystemColors.ActiveCaption) return isBack ? Surface : PrimaryDark;
            if (c == Color.LightSteelBlue) return Background;

            if (isBack && IsGrey(c) && owner is Panel p)
            {
                // The old grey "design divider" bars: thin ones become the border colour, big ones the surface.
                bool thin = p.Width <= 24 || p.Height <= 24;
                if (c.R != 255) return thin ? Border : Surface;
            }

            if (c.A != 255) return c;
            return (c.R, c.G, c.B) switch
            {
                (243, 246, 249) => Background,
                (15, 108, 189) => Primary,
                (11, 83, 148) or (9, 68, 120) => PrimaryDark,
                (228, 235, 242) => PrimarySoft,
                (200, 209, 218) => Border,
                (31, 41, 51) => Text,
                (82, 96, 109) or (123, 135, 148) => TextMuted,
                (15, 108, 109) => Accent,
                (168, 35, 27) => Danger,
                _ => c,
            };
        }

        private static bool IsGrey(Color c) =>
            c == Color.Gainsboro || c == Color.LightGray || c == Color.Silver || c == Color.DarkGray
            || c == Color.Gray || c == Color.DimGray;

        private static void ReplaceFont(Control c)
        {
            Font f = c.Font;
            string name = f.FontFamily.Name;
            // The designer sometimes stores a truncated family ("Segoe UI Variable Display Semib") that Windows
            // cannot find, so the control silently falls back to Microsoft Sans Serif. Treat that as ours too.
            if (name == "Microsoft Sans Serif")
            {
                c.Font = new Font(f.Size >= 14f ? DisplayFamily : TextFamily, f.Size, f.Style, f.Unit);
                return;
            }
            if (!name.StartsWith("Segoe UI", StringComparison.OrdinalIgnoreCase)) return;
            if (name.Contains("Variable", StringComparison.OrdinalIgnoreCase) && !name.Contains("Semib", StringComparison.OrdinalIgnoreCase)) return;

            bool display = name.Contains("Display", StringComparison.OrdinalIgnoreCase);
            var style = f.Style;
            if (name.Contains("Semib", StringComparison.OrdinalIgnoreCase)) style |= FontStyle.Bold;
            c.Font = new Font(display ? DisplayFamily : TextFamily, f.Size, style, f.Unit);
        }
    }
}
