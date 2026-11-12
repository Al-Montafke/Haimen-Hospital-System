using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;

namespace Haimen_Hospital_System
{
    /// <summary>
    /// Re-skins a stock DateTimePicker like RoundedInput: no system border, the date in Text colour and a
    /// Segoe Fluent calendar glyph in TextMuted. The control keeps working natively (typing, arrows, the drop-down
    /// calendar); only its face is painted here.
    /// </summary>
    internal sealed class DateSkin : NativeWindow
    {
        private const int WM_ERASEBKGND = 0x0014, WM_NCPAINT = 0x0085, WM_PAINT = 0x000F, WM_PRINT = 0x0317, WM_PRINTCLIENT = 0x0318;
        private readonly DateTimePicker _picker;

        public static void Attach(DateTimePicker picker)
        {
            if (picker.Tag is DateSkin) return;
            picker.Tag = new DateSkin(picker);
        }

        private DateSkin(DateTimePicker picker)
        {
            _picker = picker;
            picker.ValueChanged += (_, _) => picker.Invalidate();
            picker.GotFocus += (_, _) => picker.Invalidate();
            picker.LostFocus += (_, _) => picker.Invalidate();
            picker.HandleCreated += (_, _) => AssignHandle(picker.Handle);
            picker.HandleDestroyed += (_, _) => ReleaseHandle();
            if (picker.IsHandleCreated) AssignHandle(picker.Handle);
        }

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
                            Paint(g, _picker.ClientRectangle);
                        }
                        finally { EndPaint(m.HWnd, ref ps); }
                        m.Result = IntPtr.Zero;
                        return;
                    }
                case WM_PRINT when m.WParam != IntPtr.Zero:
                case WM_PRINTCLIENT when m.WParam != IntPtr.Zero:
                    {
                        using var g = Graphics.FromHdc(m.WParam);
                        Paint(g, new Rectangle(0, 0, _picker.Width, _picker.Height));
                        m.Result = IntPtr.Zero;
                        return;
                    }
            }
            base.WndProc(ref m);
        }

        private void Paint(Graphics g, Rectangle rc)
        {
            if (rc.Width <= 0 || rc.Height <= 0) return;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var brush = new SolidBrush(_picker.BackColor)) g.FillRectangle(brush, rc);

            string text = _picker.Value.ToString(_picker.Format == DateTimePickerFormat.Long ? "D" : "d");
            var flags = TextFormatFlags.NoPadding | TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.SingleLine;
            TextRenderer.DrawText(g, text, _picker.Font, new Rectangle(rc.X + 4, rc.Y, rc.Width - 30, rc.Height), Theme.Text, flags);

            using var iconFont = new Font(Theme.IconFamily, 10f);
            Color icon = _picker.Focused ? Theme.PrimaryDark : Theme.TextMuted;
            TextRenderer.DrawText(g, "\uE787", iconFont, new Rectangle(rc.Right - 26, rc.Y, 24, rc.Height), icon,
                TextFormatFlags.NoPadding | TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter);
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
    }
}
