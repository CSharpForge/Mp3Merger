using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Mp3Merger.Controls
{
    /// <summary>
    /// The empty state of the file list: a dashed box to drop files on, which
    /// also opens the file picker when clicked or when Enter or Space is pressed.
    /// </summary>
    internal sealed class DropZone : Control
    {
        private bool hot;
        private bool dragOver;
        private string title = "Drag MP3 files or a folder here";
        private string subtitle = "or click to choose files";

        public DropZone()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                | ControlStyles.ResizeRedraw | ControlStyles.UserPaint | ControlStyles.Selectable
                | ControlStyles.StandardClick, true);
            Cursor = Cursors.Hand;
            TabStop = true;
            AccessibleRole = AccessibleRole.PushButton;
            AccessibleName = "Add files";
            AccessibleDescription = title + " " + subtitle;
        }

        public string Title
        {
            get { return title; }
            set { title = value; Invalidate(); }
        }

        public string Subtitle
        {
            get { return subtitle; }
            set { subtitle = value; Invalidate(); }
        }

        /// <summary>True while files are being dragged over it.</summary>
        public bool IsDragTarget
        {
            get { return dragOver; }
            set
            {
                if (dragOver == value) return;
                dragOver = value;
                Invalidate();
            }
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            hot = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            hot = false;
            Invalidate();
        }

        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            Invalidate();
        }

        protected override void OnLostFocus(EventArgs e)
        {
            base.OnLostFocus(e);
            Invalidate();
        }

        protected override void OnDragLeave(EventArgs e)
        {
            base.OnDragLeave(e);
            IsDragTarget = false;
        }

        protected override void OnDragDrop(DragEventArgs drgevent)
        {
            IsDragTarget = false;
            base.OnDragDrop(drgevent);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space)
            {
                OnClick(EventArgs.Empty);
                e.Handled = true;
            }
        }

        protected override bool IsInputKey(Keys keyData)
        {
            return keyData == Keys.Enter || base.IsInputKey(keyData);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Parent != null ? Parent.BackColor : Theme.Background);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            bool active = dragOver || hot || Focused;
            float scale = DeviceScale(g);
            var box = new RectangleF(1, 1, Width - 3, Height - 3);

            using (var path = Theme.RoundedRectangle(box, 10 * scale))
            {
                using (var fill = new SolidBrush(dragOver ? Theme.AccentTint : Theme.Surface))
                {
                    g.FillPath(fill, path);
                }

                using (var pen = new Pen(active ? Theme.Accent : Theme.Border, (dragOver ? 2 : 1.5f) * scale))
                {
                    pen.DashStyle = DashStyle.Dash;
                    g.DrawPath(pen, path);
                }
            }

            g.SmoothingMode = SmoothingMode.Default;

            // A round badge with a music note, then the two lines of text.
            float badge = 52 * scale;
            float gap = 12 * scale;
            using (var titleFont = new Font(Font.FontFamily, Font.Size * 1.2f, FontStyle.Bold))
            {
                Size titleSize = TextRenderer.MeasureText(g, title, titleFont);
                Size subtitleSize = TextRenderer.MeasureText(g, subtitle, Font);
                float total = badge + gap + titleSize.Height + 2 * scale + subtitleSize.Height;
                float top = Math.Max(4, (Height - total) / 2);

                var badgeBounds = new RectangleF((Width - badge) / 2, top, badge, badge);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (var fill = new SolidBrush(dragOver ? Theme.Background : Theme.AccentTint))
                {
                    g.FillEllipse(fill, badgeBounds);
                }

                g.SmoothingMode = SmoothingMode.Default;
                using (var noteFont = new Font("Segoe UI Symbol", 20f * scale, FontStyle.Regular, GraphicsUnit.Pixel))
                {
                    TextRenderer.DrawText(g, "\u266B", noteFont, Rectangle.Round(badgeBounds), Theme.Accent,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                }

                var titleBounds = new Rectangle(0, (int)(top + badge + gap), Width, titleSize.Height);
                TextRenderer.DrawText(g, title, titleFont, titleBounds, Theme.Text,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);

                var subtitleBounds = new Rectangle(0, titleBounds.Bottom + (int)(2 * scale), Width, subtitleSize.Height);
                TextRenderer.DrawText(g, subtitle, Font, subtitleBounds, Theme.MutedText,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
            }

            if (Focused && ShowFocusCues)
            {
                var focus = Rectangle.Inflate(ClientRectangle, -(int)(6 * scale), -(int)(6 * scale));
                ControlPaint.DrawFocusRectangle(g, focus);
            }
        }

        private static float DeviceScale(Graphics g)
        {
            return g.DpiY / 96f;
        }
    }
}
