using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;

namespace Mp3Merger.Controls
{
    /// <summary>A thin, rounded progress bar in the accent color.</summary>
    internal sealed class SlimProgressBar : Control
    {
        private int value;
        private int maximum = 100;

        public SlimProgressBar()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            SetStyle(ControlStyles.Selectable, false);
            TabStop = false;
            AccessibleRole = AccessibleRole.ProgressBar;
        }

        public int Minimum
        {
            get { return 0; }
        }

        public int Maximum
        {
            get { return maximum; }
            set
            {
                maximum = Math.Max(1, value);
                Value = Math.Min(this.value, maximum);
                Invalidate();
            }
        }

        public int Value
        {
            get { return value; }
            set
            {
                int clamped = Math.Max(0, Math.Min(maximum, value));
                if (clamped == this.value) return;
                this.value = clamped;
                AccessibilityNotifyClients(AccessibleEvents.ValueChange, -1);
                Invalidate();
            }
        }

        protected override Size DefaultSize
        {
            get { return new Size(200, 6); }
        }

        protected override AccessibleObject CreateAccessibilityInstance()
        {
            return new ProgressAccessibleObject(this);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Parent != null ? Parent.BackColor : Theme.Background);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            var track = new RectangleF(0, 0, Width - 1, Height - 1);
            float radius = track.Height / 2;
            using (var path = Theme.RoundedRectangle(track, radius))
            using (var brush = new SolidBrush(Theme.Border))
            {
                g.FillPath(brush, path);
            }

            if (value > 0)
            {
                float width = Math.Max(track.Height, track.Width * value / maximum);
                var fill = new RectangleF(track.X, track.Y, width, track.Height);
                using (var path = Theme.RoundedRectangle(fill, radius))
                using (var brush = new SolidBrush(Theme.Accent))
                {
                    g.FillPath(brush, path);
                }
            }
        }

        private sealed class ProgressAccessibleObject : ControlAccessibleObject
        {
            private readonly SlimProgressBar owner;

            public ProgressAccessibleObject(SlimProgressBar owner)
                : base(owner)
            {
                this.owner = owner;
            }

            public override AccessibleRole Role
            {
                get { return AccessibleRole.ProgressBar; }
            }

            public override string Value
            {
                get { return (owner.value * 100 / owner.maximum).ToString(CultureInfo.CurrentCulture) + "%"; }
                set { }
            }
        }
    }
}
