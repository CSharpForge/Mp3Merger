using System;
using System.Drawing;
using System.Windows.Forms;

namespace Mp3Merger.Controls
{
    /// <summary>
    /// A details list view without flicker, with a line that shows where
    /// dragged files will land.
    /// </summary>
    internal sealed class FileListView : ListView
    {
        private readonly Panel insertionLine;

        private const int RowHeight = 30;
        private float scale = 1f;

        public FileListView()
        {
            DoubleBuffered = true;
            OwnerDraw = true;
            BorderStyle = BorderStyle.None;
            BackColor = Theme.Background;
            ForeColor = Theme.Text;
            insertionLine = new Panel
            {
                BackColor = Theme.Accent,
                Visible = false,
            };
            Controls.Add(insertionLine);
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            using (var graphics = CreateGraphics())
            {
                FitToScale(graphics.DpiY / 96f);
            }
        }

        /// <summary>Windows Forms scales the control itself, but not its columns or rows.</summary>
        private void FitToScale(float newScale)
        {
            if (SmallImageList != null && newScale == scale) return;

            foreach (ColumnHeader column in Columns)
            {
                column.Width = (int)Math.Round(column.Width * newScale / scale);
            }

            scale = newScale;

            // A details list takes its row height from its small image list.
            var previous = SmallImageList;
            SmallImageList = new ImageList { ImageSize = new Size(1, Px(RowHeight)) };
            if (previous != null) previous.Dispose();

            // Lets the window share out the width again.
            OnResize(EventArgs.Empty);
        }

        protected override void OnDrawColumnHeader(DrawListViewColumnHeaderEventArgs e)
        {
            var g = e.Graphics;
            using (var fill = new SolidBrush(Theme.Surface))
            {
                g.FillRectangle(fill, e.Bounds);
            }

            using (var pen = new Pen(Theme.Border))
            {
                g.DrawLine(pen, e.Bounds.Left, e.Bounds.Bottom - 1, e.Bounds.Right, e.Bounds.Bottom - 1);
            }

            TextRenderer.DrawText(g, e.Header.Text, Font, CellTextBounds(e.Bounds), Theme.MutedText,
                AlignmentFlags(e.Header.TextAlign) | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine
                | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }

        protected override void OnDrawItem(DrawListViewItemEventArgs e)
        {
            // Drawn cell by cell in OnDrawSubItem.
        }

        protected override void OnDrawSubItem(DrawListViewSubItemEventArgs e)
        {
            var g = e.Graphics;
            Rectangle bounds = e.Bounds;
            if (e.ColumnIndex == 0)
            {
                // The first cell's bounds can cover the whole row.
                bounds.Width = Columns[0].Width;
            }

            bool selected = e.Item.Selected;
            Color back = selected ? Theme.SelectedRow : Theme.Background;
            using (var fill = new SolidBrush(back))
            {
                g.FillRectangle(fill, bounds);
            }

            using (var pen = new Pen(Theme.Surface))
            {
                g.DrawLine(pen, bounds.Left, bounds.Bottom - 1, bounds.Right, bounds.Bottom - 1);
            }

            Color text;
            if (!Enabled)
            {
                text = Theme.MutedText;
            }
            else if (selected)
            {
                text = Theme.SelectedRowText;
            }
            else if (e.SubItem.ForeColor != e.Item.ForeColor && e.SubItem.ForeColor != ForeColor)
            {
                text = e.SubItem.ForeColor;
            }
            else
            {
                text = e.ColumnIndex == 0 || e.ColumnIndex >= 3 ? Theme.MutedText : Theme.Text;
            }

            if (selected && e.ColumnIndex == 0)
            {
                // A bar on the left edge marks the selected rows.
                using (var accent = new SolidBrush(Theme.Accent))
                {
                    g.FillRectangle(accent, bounds.Left, bounds.Top, Math.Max(2, Px(3)), bounds.Height - 1);
                }
            }

            HorizontalAlignment align = Columns[e.ColumnIndex].TextAlign;
            TextRenderer.DrawText(g, e.SubItem.Text, Font, CellTextBounds(bounds), text,
                AlignmentFlags(align) | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine
                | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }

        private Rectangle CellTextBounds(Rectangle bounds)
        {
            int padding = Px(8);
            return new Rectangle(bounds.Left + padding, bounds.Top, Math.Max(0, bounds.Width - padding * 2), bounds.Height);
        }

        private int Px(int pixels)
        {
            return (int)Math.Round(pixels * scale);
        }

        private static TextFormatFlags AlignmentFlags(HorizontalAlignment align)
        {
            switch (align)
            {
                case HorizontalAlignment.Right: return TextFormatFlags.Right;
                case HorizontalAlignment.Center: return TextFormatFlags.HorizontalCenter;
                default: return TextFormatFlags.Left;
            }
        }

        /// <summary>
        /// The index a drop at <paramref name="clientPoint"/> would insert at,
        /// from 0 to the number of items.
        /// </summary>
        public int GetInsertIndex(Point clientPoint)
        {
            if (Items.Count == 0) return 0;

            for (int i = 0; i < Items.Count; i++)
            {
                Rectangle bounds = Items[i].Bounds;
                if (clientPoint.Y < bounds.Top + bounds.Height / 2)
                {
                    return i;
                }
            }

            return Items.Count;
        }

        public void ShowInsertionLine(int index)
        {
            if (Items.Count == 0)
            {
                HideInsertionLine();
                return;
            }

            int y = index < Items.Count
                ? Items[index].Bounds.Top
                : Items[Items.Count - 1].Bounds.Bottom;

            int thickness = Math.Max(2, Px(2));
            insertionLine.SetBounds(0, y - thickness / 2, ClientSize.Width, thickness);
            insertionLine.Visible = true;
            insertionLine.BringToFront();
        }

        public void HideInsertionLine()
        {
            insertionLine.Visible = false;
        }

        /// <summary>Scrolls a little when a drag nears the top or bottom edge.</summary>
        public void AutoScrollForDrag(Point clientPoint)
        {
            if (Items.Count == 0) return;

            int margin = Font.Height * 2;
            ListViewItem top = TopItem;
            if (top == null) return;

            if (clientPoint.Y < margin && top.Index > 0)
            {
                Items[top.Index - 1].EnsureVisible();
            }
            else if (clientPoint.Y > ClientSize.Height - margin)
            {
                ListViewItem last = GetItemAt(4, ClientSize.Height - 4);
                int next = last == null ? Items.Count - 1 : Math.Min(Items.Count - 1, last.Index + 1);
                Items[next].EnsureVisible();
            }
        }
    }
}
