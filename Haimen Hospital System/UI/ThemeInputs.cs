using System.Reflection;

namespace Haimen_Hospital_System
{
    public static partial class Theme
    {
        /// <summary>Flat combo box in the palette. It blends into whatever surface it sits on.</summary>
        private static void StyleCombo(ComboBox cb)
        {
            cb.BackColor = BackgroundOf(cb.Parent);
            cb.ForeColor = Text;
            ComboSkin.Attach(cb);   // owner-draw, no system border, chevron in TextMuted
        }

        /// <summary>
        /// Draws a Segoe Fluent glyph into a bitmap in the given colour, for PictureBoxes that used to hold a
        /// heavy black PNG icon. Rendered large so SizeMode.Zoom scales it down cleanly.
        /// </summary>
        public static Bitmap GlyphImage(string glyph, Color color, int pixels = 96)
        {
            var bmp = new Bitmap(pixels, pixels);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
            using var font = new Font(IconFamily, pixels * 0.62f, FontStyle.Regular, GraphicsUnit.Pixel);
            using var brush = new SolidBrush(color);
            using var fmt = new StringFormat(StringFormat.GenericTypographic)
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center,
                FormatFlags = StringFormatFlags.NoWrap,
            };
            g.DrawString(glyph, font, brush, new RectangleF(0, 0, pixels, pixels), fmt);
            return bmp;
        }

        private static void StyleDatePicker(DateTimePicker dtp)
        {
            dtp.CalendarForeColor = Text;
            dtp.CalendarMonthBackground = Surface;
            dtp.CalendarTitleBackColor = Primary;
            dtp.CalendarTitleForeColor = Color.White;
            dtp.CalendarTrailingForeColor = TextMuted;
            dtp.BackColor = BackgroundOf(dtp.Parent);
            dtp.ForeColor = Text;
            DateSkin.Attach(dtp);   // no system border, calendar glyph in TextMuted
        }

        /// <summary>
        /// Details-view ListView drawn in the palette: borderless, quiet capitals for the header, tall rows with a
        /// hairline between them, a soft coral selection. The columns share the width in proportion to the
        /// widths they were designed with, so nothing scrolls sideways.
        /// </summary>
        private static void StyleListView(ListView lv)
        {
            if (lv.View != View.Details || lv.OwnerDraw) return;

            lv.BorderStyle = BorderStyle.None;
            lv.BackColor = Surface;
            lv.ForeColor = Text;
            lv.FullRowSelect = true;
            lv.HideSelection = false;
            lv.GridLines = false;
            lv.OwnerDraw = true;
            lv.Scrollable = true;
            if (lv.SmallImageList == null) lv.SmallImageList = new ImageList { ImageSize = new Size(1, 38) };
            typeof(Control).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic)?.SetValue(lv, true);

            var weights = lv.Columns.Cast<ColumnHeader>().Select(c => Math.Max(40, c.Width)).ToArray();
            void Fit()
            {
                if (lv.Columns.Count == 0 || lv.ClientSize.Width <= 0) return;
                int total = weights.Sum();
                int width = lv.ClientSize.Width, used = 0;
                for (int i = 0; i < lv.Columns.Count; i++)
                {
                    int w = i == lv.Columns.Count - 1 ? width - used : width * weights[Math.Min(i, weights.Length - 1)] / total;
                    lv.Columns[i].Width = Math.Max(30, w);
                    used += w;
                }
            }
            lv.Resize += (_, _) => Fit();
            lv.HandleCreated += (_, _) => Fit();

            lv.DrawColumnHeader += (_, e) =>
            {
                using (var back = new SolidBrush(Background)) e.Graphics.FillRectangle(back, e.Bounds);
                using (var line = new Pen(Border)) e.Graphics.DrawLine(line, e.Bounds.Left, e.Bounds.Bottom - 1, e.Bounds.Right, e.Bounds.Bottom - 1);
                TextRenderer.DrawText(e.Graphics, (e.Header?.Text ?? "").ToUpperInvariant(), Caption,
                    new Rectangle(e.Bounds.X + 12, e.Bounds.Y, e.Bounds.Width - 16, e.Bounds.Height), TextMuted,
                    TextFormatFlags.NoPadding | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            };
            lv.DrawItem += (_, e) => { };
            lv.DrawSubItem += (_, e) =>
            {
                var g = e.Graphics;
                var row = new Rectangle(e.Bounds.X, e.Bounds.Y, e.Bounds.Width, e.Bounds.Height);
                bool selected = e.Item != null && e.Item.Selected;
                using (var back = new SolidBrush(selected ? PrimarySoft : Surface)) g.FillRectangle(back, row);
                using (var line = new Pen(Border)) g.DrawLine(line, row.Left, row.Bottom - 1, row.Right, row.Bottom - 1);
                TextRenderer.DrawText(g, e.SubItem?.Text ?? "", lv.Font, new Rectangle(row.X + 12, row.Y, row.Width - 16, row.Height),
                    e.ColumnIndex == 0 ? Text : (selected ? Text : TextMuted),
                    TextFormatFlags.NoPadding | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            };
        }
    }
}
