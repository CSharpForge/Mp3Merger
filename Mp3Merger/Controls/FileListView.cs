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

        public FileListView()
        {
            DoubleBuffered = true;
            insertionLine = new Panel
            {
                Height = 2,
                BackColor = SystemColors.Highlight,
                Visible = false,
            };
            Controls.Add(insertionLine);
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

            insertionLine.SetBounds(0, y - 1, ClientSize.Width, 2);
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
