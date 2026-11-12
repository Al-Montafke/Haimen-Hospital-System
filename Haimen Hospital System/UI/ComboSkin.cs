using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Runtime.InteropServices;

namespace Haimen_Hospital_System
{
    /// <summary>
    /// Re-skins a stock ComboBox so it reads like a RoundedInput field: no system border, no grey arrow button,
    /// a quiet Segoe Fluent chevron in TextMuted and owner-drawn list items in the palette. The control stays a
    /// plain ComboBox (same Name, Items, SelectedIndex and events), so the Designer and the code behind do not change.
    /// </summary>
    internal sealed class ComboSkin : NativeWindow
    {
        private const int WM_ERASEBKGND = 0x0014, WM_NCPAINT = 0x0085, WM_PAINT = 0x000F, WM_PRINT = 0x0317, WM_PRINTCLIENT = 0x0318;

        private readonly ComboBox _combo;
        private readonly string _placeholder;

        public static void Attach(ComboBox combo)
        {
            if (combo.Tag is ComboSkin) return;
            string placeholder = combo.SelectedIndex < 0 ? combo.Text : "";
            combo.Tag = new ComboSkin(combo, placeholder);
        }

        private ComboSkin(ComboBox combo, string placeholder)
        {
            _combo = combo;
            _placeholder = placeholder;

            // A list-only combo has no inner edit box to fight with; the placeholder text is painted by us.
            combo.DropDownStyle = ComboBoxStyle.DropDownList;
            combo.FlatStyle = FlatStyle.Flat;
            combo.DrawMode = DrawMode.OwnerDrawFixed;
            combo.ItemHeight = 26;
            combo.DrawItem += DrawItem;
            combo.SelectedIndexChanged += (_, _) => combo.Invalidate();
            combo.GotFocus += (_, _) => combo.Invalidate();
            combo.LostFocus += (_, _) => combo.Invalidate();
            combo.TextChanged += (_, _) => combo.Invalidate();
            combo.HandleCreated += (_, _) => { AssignHandle(combo.Handle); };
            combo.HandleDestroyed += (_, _) => ReleaseHandle();
            if (combo.IsHandleCreated) AssignHandle(combo.Handle);
        }

        // The face of the combo is painted entirely here and the system's own painting is skipped, so the
        // system border and grey arrow button can never show.
        protected override void WndProc(ref Message m)
        {
            switch (m.Msg)
            {
                case WM_ERASEBKGND:
                    m.Result = (IntPtr)1;
                    return;
                case WM_NCPAINT:
                    m.Result = IntPtr.Zero;
                    return;
                case WM_PAINT:
                    {
                        IntPtr hdc = BeginPaint(m.HWnd, out var ps);
                        try
                        {
                            using var g = Graphics.FromHdc(hdc);
                            Paint(g, _combo.ClientRectangle);
                        }
                        finally { EndPaint(m.HWnd, ref ps); }
                        m.Result = IntPtr.Zero;
                        return;
                    }
                case WM_PRINT when m.WParam != IntPtr.Zero:
                case WM_PRINTCLIENT when m.WParam != IntPtr.Zero:
                    {
                        using var g = Graphics.FromHdc(m.WParam);
                        Paint(g, new Rectangle(0, 0, _combo.Width, _combo.Height));
                        m.Result = IntPtr.Zero;
                        return;
                    }
            }
            base.WndProc(ref m);
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct PAINTSTRUCT
        {
            public IntPtr hdc;
            public bool fErase;
            public int left, top, right, bottom;
            public bool fRestore;
            public bool fIncUpdate;
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)] public byte[] rgbReserved;
        }

        [DllImport("user32.dll")] private static extern IntPtr BeginPaint(IntPtr hWnd, out PAINTSTRUCT ps);
        [DllImport("user32.dll")] private static extern bool EndPaint(IntPtr hWnd, ref PAINTSTRUCT ps);

        private void Paint(Graphics g, Rectangle rc)
        {
            if (rc.Width <= 0 || rc.Height <= 0) return;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            Color back = _combo.BackColor;
            using (var brush = new SolidBrush(back)) g.FillRectangle(brush, rc);

            string text = _combo.SelectedIndex >= 0 ? (_combo.GetItemText(_combo.SelectedItem!) ?? "") : _placeholder;
            Color fore = _combo.SelectedIndex >= 0 ? Theme.Text : Theme.TextMuted;
            var flags = TextFormatFlags.NoPadding | TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine;
            TextRenderer.DrawText(g, text, _combo.Font, new Rectangle(rc.X + 4, rc.Y, rc.Width - 30, rc.Height), fore, flags);

            using var iconFont = new Font(Theme.IconFamily, 9f);
            Color chevron = _combo.Focused ? Theme.PrimaryDark : Theme.TextMuted;
            TextRenderer.DrawText(g, "", iconFont, new Rectangle(rc.Right - 24, rc.Y, 22, rc.Height), chevron,
                TextFormatFlags.NoPadding | TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter);
        }

        private void DrawItem(object? sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;
            bool hot = (e.State & DrawItemState.Selected) != 0 && (e.State & DrawItemState.ComboBoxEdit) == 0;
            Color back = hot ? Theme.PrimarySoft : Theme.Surface;
            using (var brush = new SolidBrush(back)) e.Graphics.FillRectangle(brush, e.Bounds);
            TextRenderer.DrawText(e.Graphics, _combo.GetItemText(_combo.Items[e.Index]), _combo.Font,
                new Rectangle(e.Bounds.X + 8, e.Bounds.Y, e.Bounds.Width - 12, e.Bounds.Height), Theme.Text,
                TextFormatFlags.NoPadding | TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
        }
    }
}
