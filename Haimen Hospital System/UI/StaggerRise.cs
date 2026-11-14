using System.Diagnostics;

namespace Haimen_Hospital_System
{
    /// <summary>
    /// Drives a "content rises in, one piece after another" entrance for a UserControl's own pieces: it
    /// hands out an eased 0..1 progress per item (60 ms apart by default, ~520 ms each, EaseOutCubic) and the
    /// owner uses it as a fade and a vertical offset when it paints or lays out. One timer serves every item,
    /// and it only runs while the entrance is in flight. Dispose it with the owner.
    /// </summary>
    public sealed class StaggerRise : IDisposable
    {
        private readonly System.Windows.Forms.Timer _timer = new() { Interval = 15 };
        private readonly Stopwatch _clock = new();
        private int _delay;
        private bool _started;
        private bool _done;

        /// <summary>How many items take part.</summary>
        public int Count { get; }

        /// <summary>Distance in pixels each item travels as it arrives.</summary>
        public int Rise { get; }

        /// <summary>Gap between one item starting and the next.</summary>
        public int StepMs { get; }

        /// <summary>How long one item takes to arrive.</summary>
        public int DurationMs { get; }

        public bool Running => _timer.Enabled;
        public event EventHandler? Changed;
        public event EventHandler? Completed;

        public StaggerRise(int count, int rise = 14, int stepMs = 60, int durationMs = 520)
        {
            Count = count; Rise = rise; StepMs = stepMs; DurationMs = durationMs;
            _timer.Tick += (_, _) => Step();
        }

        /// <summary>Eased 0..1 progress of item i. Before Play it is 0; after Complete it is 1.</summary>
        public float Progress(int i)
        {
            if (_done) return 1f;
            if (!_started) return 0f;
            float t = (_clock.ElapsedMilliseconds - _delay - i * StepMs) / (float)DurationMs;
            return Motion.EaseOutCubic(Math.Clamp(t, 0f, 1f));
        }

        /// <summary>How many pixels below its final place item i currently sits.</summary>
        public int Offset(int i) => (int)Math.Round(Rise * (1f - Progress(i)));

        /// <summary>Starts the entrance after an optional delay. With UI effects off it just completes.</summary>
        public void Play(int delayMs = 0)
        {
            if (_started || _done) return;
            if (!SystemInformation.UIEffectsEnabled) { Complete(); return; }
            _delay = delayMs;
            _started = true;
            _clock.Restart();
            _timer.Start();
            Changed?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>Jumps straight to the finished state (design time, previews, reduced motion).</summary>
        public void Complete()
        {
            _timer.Stop();
            _done = true;
            Changed?.Invoke(this, EventArgs.Empty);
            Completed?.Invoke(this, EventArgs.Empty);
        }

        private void Step()
        {
            long total = _delay + (Count - 1) * StepMs + DurationMs;
            bool finished = _clock.ElapsedMilliseconds >= total;
            if (finished) { _timer.Stop(); _done = true; }
            Changed?.Invoke(this, EventArgs.Empty);
            if (finished) Completed?.Invoke(this, EventArgs.Empty);
        }

        public void Dispose() => _timer.Dispose();
    }

    /// <summary>The soft card shadow and rounded body shared by the custom-painted cards (same look as CardPanel).</summary>
    internal static class CardPaint
    {
        public static Rectangle Body(Size size) => new(6, 4, Math.Max(1, size.Width - 13), Math.Max(1, size.Height - 15));

        public static void Draw(Graphics g, Rectangle body, int radius, float lift, Color fill, Color border)
        {
            const int layers = 5;
            for (int i = layers; i >= 1; i--)
            {
                var s = body;
                s.Inflate(i, i);
                s.Offset(0, 2 + (int)Math.Round(lift * 2) + i / 2);
                int alpha = (int)Math.Round((2.2f + lift * 1.6f) * (layers - i + 1) * 0.55f);
                using var path = Shapes.RoundedRect(s, radius + i);
                using var brush = new SolidBrush(Color.FromArgb(Math.Clamp(alpha, 1, 40), 60, 35, 20));
                g.FillPath(brush, path);
            }
            using var bodyPath = Shapes.RoundedRect(body, radius);
            using var fillBrush = new SolidBrush(fill);
            using var pen = new Pen(Theme.Lerp(border, Theme.PrimarySoft, lift));
            g.FillPath(fillBrush, bodyPath);
            g.DrawPath(pen, bodyPath);
        }
    }
}
