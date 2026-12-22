using Mp3Merger.Audio;
using Mp3Merger.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Mp3Merger.Controls;

namespace Mp3Merger
{
    public partial class MainForm : Form
    {
        private const string AppName = "CSharpForge MP3 Merger";
        private const string DefaultOutputName = "Merged";

        private CancellationTokenSource mergeCancellation;
        private bool closeWhenMergeEnds;

        // True while the output path is one this window suggested, so it can
        // follow the first file's folder until the user picks their own.
        private bool outputPathIsSuggested = true;
        private bool settingOutputPath;

        // The output path the user already agreed to replace in the Save As box.
        private string confirmedOverwritePath;

        private string lastSavedPath;

        public MainForm()
        {
            InitializeComponent();
            ApplyTheme();
            RefreshState();
            SetStatus("Add the MP3 files you want to join.");
        }

        protected override void OnLoad(EventArgs e)
        {
            FitToScreen();
            base.OnLoad(e);
        }

        /// <summary>At a large display scale the window could open taller than the screen.</summary>
        private void FitToScreen()
        {
            Size area = Screen.FromControl(this).WorkingArea.Size;
            MinimumSize = new Size(Math.Min(MinimumSize.Width, area.Width), Math.Min(MinimumSize.Height, area.Height));
            if (Width > area.Width || Height > area.Height)
            {
                Size = new Size(Math.Min(Width, area.Width), Math.Min(Height, area.Height));
                CenterToScreen();
            }
        }

        private bool IsMerging
        {
            get { return mergeCancellation != null; }
        }

        private IEnumerable<TrackItem> Tracks
        {
            get { return listView.Items.Cast<ListViewItem>().Select(item => (TrackItem)item.Tag); }
        }

        #region Adding files

        private void AddButton_Click(object sender, EventArgs e)
        {
            if (IsMerging) return;

            using (var dialog = new OpenFileDialog())
            {
                dialog.Title = "Add MP3 files";
                dialog.Filter = "MP3 files (*.mp3)|*.mp3|All files (*.*)|*.*";
                dialog.Multiselect = true;

                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    AddFiles(dialog.FileNames, listView.Items.Count);
                }
            }
        }

        /// <summary>
        /// Adds files (and the MP3 files directly inside any folders) at
        /// <paramref name="index"/>, in the order Explorer would sort them.
        /// </summary>
        private void AddFiles(IEnumerable<string> paths, int index)
        {
            var files = new List<string>();
            int skippedOther = 0;
            foreach (string path in paths)
            {
                if (Directory.Exists(path))
                {
                    var inFolder = Directory.GetFiles(path, "*.mp3", SearchOption.TopDirectoryOnly);
                    Array.Sort(inFolder, NaturalStringComparer.Instance);
                    files.AddRange(inFolder);
                }
                else if (File.Exists(path))
                {
                    files.Add(path);
                }
                else
                {
                    skippedOther++;
                }
            }

            // A file dialog or a drop doesn't keep the order the files were
            // shown in, so sort each batch by name, numbers counted as numbers.
            files.Sort(NaturalStringComparer.Instance);

            var existing = new HashSet<string>(Tracks.Select(t => t.FullPath), StringComparer.OrdinalIgnoreCase);
            int added = 0;
            int duplicates = 0;
            var newItems = new List<ListViewItem>();

            Cursor = Cursors.WaitCursor;
            try
            {
                foreach (string file in files)
                {
                    string fullPath = Path.GetFullPath(file);
                    if (!existing.Add(fullPath))
                    {
                        duplicates++;
                        continue;
                    }

                    TrackItem track;
                    try
                    {
                        track = TrackItem.Load(fullPath);
                    }
                    catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
                    {
                        skippedOther++;
                        continue;
                    }

                    newItems.Add(CreateListItem(track));
                    added++;
                }

                listView.BeginUpdate();
                listView.SelectedItems.Clear();
                index = Math.Max(0, Math.Min(index, listView.Items.Count));
                foreach (var item in newItems)
                {
                    listView.Items.Insert(index++, item);
                    item.Selected = true;
                }

                listView.EndUpdate();
            }
            finally
            {
                Cursor = Cursors.Default;
            }

            if (newItems.Count > 0)
            {
                newItems[0].Focused = true;
                newItems[newItems.Count - 1].EnsureVisible();
            }

            SuggestOutputPath();
            RefreshState();

            var parts = new List<string>();
            parts.Add(added == 1 ? "Added 1 file." : "Added " + added + " files.");
            if (duplicates > 0)
            {
                parts.Add(duplicates == 1
                    ? "Skipped 1 file that was already in the list."
                    : "Skipped " + duplicates + " files that were already in the list.");
            }

            if (skippedOther > 0)
            {
                parts.Add(skippedOther == 1
                    ? "Skipped 1 item that couldn't be opened."
                    : "Skipped " + skippedOther + " items that couldn't be opened.");
            }

            ClearLastResult();
            SetStatus(string.Join(" ", parts));
        }

        private static ListViewItem CreateListItem(TrackItem track)
        {
            var item = new ListViewItem(string.Empty)
            {
                Tag = track,
                ToolTipText = track.FullPath,
                UseItemStyleForSubItems = false,
            };
            item.SubItems.Add(track.FileName);
            item.SubItems.Add(track.FormatText);
            item.SubItems.Add(FormatSize(track.Size));
            item.SubItems.Add(track.Folder);
            return item;
        }

        #endregion

        #region Changing the list

        private void RemoveButton_Click(object sender, EventArgs e)
        {
            RemoveSelected();
        }

        private void RemoveSelected()
        {
            if (IsMerging || listView.SelectedIndices.Count == 0) return;

            int firstIndex = listView.SelectedIndices[0];
            int count = listView.SelectedIndices.Count;

            listView.BeginUpdate();
            foreach (ListViewItem item in listView.SelectedItems.Cast<ListViewItem>().ToList())
            {
                listView.Items.Remove(item);
            }

            if (listView.Items.Count > 0)
            {
                var next = listView.Items[Math.Min(firstIndex, listView.Items.Count - 1)];
                next.Selected = true;
                next.Focused = true;
            }

            listView.EndUpdate();
            SuggestOutputPath();
            RefreshState();
            ClearLastResult();
            SetStatus(count == 1 ? "Removed 1 file." : "Removed " + count + " files.");
        }

        private void ClearButton_Click(object sender, EventArgs e)
        {
            if (IsMerging || listView.Items.Count == 0) return;

            int count = listView.Items.Count;
            if (count > 1)
            {
                var answer = MessageBox.Show(this,
                    "Remove all " + count + " files from the list?",
                    AppName, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
                if (answer != DialogResult.Yes) return;
            }

            listView.Items.Clear();
            SuggestOutputPath();
            RefreshState();
            ClearLastResult();
            SetStatus("The list is empty. Add the MP3 files you want to join.");
        }

        private void MoveUpButton_Click(object sender, EventArgs e)
        {
            MoveSelected(-1);
        }

        private void MoveDownButton_Click(object sender, EventArgs e)
        {
            MoveSelected(1);
        }

        /// <summary>Moves the selected files one place up (-1) or down (1).</summary>
        private void MoveSelected(int direction)
        {
            if (IsMerging || listView.SelectedIndices.Count == 0) return;

            int count = listView.Items.Count;
            var selected = listView.SelectedIndices.Cast<int>().OrderBy(i => i).ToList();
            if (direction > 0) selected.Reverse();

            // A selected file at the edge stays put, and so does any selected
            // file right behind it; the rest each move one place.
            var blocked = new HashSet<int>();
            var moved = new List<ListViewItem>();
            ListViewItem focused = listView.FocusedItem;

            listView.BeginUpdate();
            foreach (int index in selected)
            {
                int target = index + direction;
                if (target < 0 || target >= count || blocked.Contains(target))
                {
                    blocked.Add(index);
                    continue;
                }

                var item = listView.Items[index];
                listView.Items.RemoveAt(index);
                listView.Items.Insert(target, item);
                moved.Add(item);
            }

            foreach (var item in moved)
            {
                item.Selected = true;
            }

            if (focused != null)
            {
                focused.Focused = true;
                focused.EnsureVisible();
            }

            listView.EndUpdate();
            if (moved.Count == 0) return;

            SuggestOutputPath();
            RefreshState();
        }

        private void ListView_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete && e.Modifiers == Keys.None)
            {
                RemoveSelected();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Up && e.Modifiers == Keys.Control)
            {
                MoveSelected(-1);
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Down && e.Modifiers == Keys.Control)
            {
                MoveSelected(1);
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.A && e.Modifiers == Keys.Control)
            {
                listView.BeginUpdate();
                foreach (ListViewItem item in listView.Items) item.Selected = true;
                listView.EndUpdate();
                e.Handled = true;
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.O) && !IsMerging)
            {
                AddButton_Click(this, EventArgs.Empty);
                return true;
            }

            if (keyData == Keys.Escape && IsMerging)
            {
                CancelMerge();
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void ListView_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshButtons();
        }

        private void ListView_Resize(object sender, EventArgs e)
        {
            // Let the Folder column take whatever width is left.
            int others = numberColumn.Width + nameColumn.Width + formatColumn.Width + sizeColumn.Width;
            int width = listView.ClientSize.Width - others - SystemInformation.VerticalScrollBarWidth;
            folderColumn.Width = Math.Max(80, width);
        }

        #endregion

        #region Drag and drop

        // What a drag inside the list carries, so it can't be confused with
        // anything dragged in from another program.
        private sealed class ListDrag
        {
            public ListDrag(List<ListViewItem> items)
            {
                Items = items;
            }

            public List<ListViewItem> Items { get; private set; }
        }

        private void ListView_ItemDrag(object sender, ItemDragEventArgs e)
        {
            if (IsMerging || listView.SelectedItems.Count == 0) return;

            var items = listView.SelectedItems.Cast<ListViewItem>().OrderBy(i => i.Index).ToList();
            listView.DoDragDrop(new ListDrag(items), DragDropEffects.Move);
            listView.HideInsertionLine();
        }

        private void ListView_DragOver(object sender, DragEventArgs e)
        {
            if (IsMerging)
            {
                e.Effect = DragDropEffects.None;
                return;
            }

            if (e.Data.GetDataPresent(typeof(ListDrag)))
            {
                e.Effect = DragDropEffects.Move;
            }
            else if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                e.Effect = DragDropEffects.Copy;
            }
            else
            {
                e.Effect = DragDropEffects.None;
                return;
            }

            if (sender == dropZone)
            {
                dropZone.IsDragTarget = true;
            }

            if (listView.Visible)
            {
                Point point = listView.PointToClient(new Point(e.X, e.Y));
                listView.AutoScrollForDrag(point);
                listView.ShowInsertionLine(listView.GetInsertIndex(point));
            }
        }

        private void ListView_DragLeave(object sender, EventArgs e)
        {
            listView.HideInsertionLine();
        }

        private void ListView_DragDrop(object sender, DragEventArgs e)
        {
            listView.HideInsertionLine();
            if (IsMerging) return;

            int index = listView.Visible
                ? listView.GetInsertIndex(listView.PointToClient(new Point(e.X, e.Y)))
                : listView.Items.Count;

            var drag = e.Data.GetData(typeof(ListDrag)) as ListDrag;
            if (drag != null)
            {
                MoveItemsTo(drag.Items, index);
                return;
            }

            var paths = e.Data.GetData(DataFormats.FileDrop) as string[];
            if (paths != null && paths.Length > 0)
            {
                // Explorer waits for the drop to return, so add the files after it.
                BeginInvoke(new Action(() => AddFiles(paths, index)));
            }
        }

        private void MoveItemsTo(List<ListViewItem> items, int index)
        {
            // Items above the drop point shift the target up once removed.
            int target = index - items.Count(i => i.Index < index);

            listView.BeginUpdate();
            foreach (var item in items)
            {
                listView.Items.Remove(item);
            }

            target = Math.Max(0, Math.Min(target, listView.Items.Count));
            foreach (var item in items)
            {
                listView.Items.Insert(target++, item);
                item.Selected = true;
            }

            listView.EndUpdate();
            if (items.Count > 0)
            {
                items[0].Focused = true;
            }

            SuggestOutputPath();
            RefreshState();
        }

        #endregion

        #region Output path

        private void BrowseButton_Click(object sender, EventArgs e)
        {
            if (IsMerging) return;

            using (var dialog = new SaveFileDialog())
            {
                dialog.Title = "Save the merged file as";
                dialog.Filter = "MP3 files (*.mp3)|*.mp3";
                dialog.DefaultExt = "mp3";
                dialog.AddExtension = true;
                dialog.OverwritePrompt = true;

                string current = TryGetFullPath(outputTextBox.Text.Trim());
                if (current != null)
                {
                    string folder = Path.GetDirectoryName(current);
                    if (!string.IsNullOrEmpty(folder) && Directory.Exists(folder))
                    {
                        dialog.InitialDirectory = folder;
                    }

                    dialog.FileName = Path.GetFileName(current);
                }
                else
                {
                    dialog.FileName = DefaultOutputName + ".mp3";
                }

                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    SetOutputPath(dialog.FileName, false);
                    confirmedOverwritePath = File.Exists(dialog.FileName) ? dialog.FileName : null;
                }
            }
        }

        private void OutputTextBox_TextChanged(object sender, EventArgs e)
        {
            if (settingOutputPath) return;

            // The user typed their own path.
            outputPathIsSuggested = string.IsNullOrWhiteSpace(outputTextBox.Text);
            confirmedOverwritePath = null;
            showInFolderLink.Visible = false;
            RefreshButtons();
        }

        private void SetOutputPath(string path, bool suggested)
        {
            settingOutputPath = true;
            outputTextBox.Text = path;
            outputTextBox.SelectionStart = outputTextBox.TextLength;
            settingOutputPath = false;
            outputPathIsSuggested = suggested;
            confirmedOverwritePath = null;
            RefreshButtons();
        }

        /// <summary>
        /// Suggests "Merged.mp3" in the first file's folder, unless the user
        /// already chose where to save.
        /// </summary>
        private void SuggestOutputPath()
        {
            if (!outputPathIsSuggested) return;

            var first = Tracks.FirstOrDefault();
            if (first == null)
            {
                SetOutputPath(string.Empty, true);
                return;
            }

            string current = outputTextBox.Text;
            if (!string.IsNullOrEmpty(current) &&
                string.Equals(Path.GetDirectoryName(current), first.Folder, StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            SetOutputPath(UniquePath(first.Folder, DefaultOutputName, ".mp3"), true);
        }

        private static string UniquePath(string folder, string name, string extension)
        {
            string path = Path.Combine(folder, name + extension);
            for (int n = 2; File.Exists(path) && n < 1000; n++)
            {
                path = Path.Combine(folder, name + " (" + n + ")" + extension);
            }

            return path;
        }

        private static string TryGetFullPath(string path)
        {
            if (string.IsNullOrWhiteSpace(path)) return null;
            try
            {
                return Path.GetFullPath(path);
            }
            catch (Exception ex) when (ex is ArgumentException || ex is NotSupportedException || ex is PathTooLongException || ex is System.Security.SecurityException)
            {
                return null;
            }
        }

        private void OutputInnerPanel_Click(object sender, EventArgs e)
        {
            outputTextBox.Focus();
        }

        private void ShowInFolderLink_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (lastSavedPath == null) return;

            try
            {
                if (File.Exists(lastSavedPath))
                {
                    Process.Start("explorer.exe", "/select,\"" + lastSavedPath + "\"");
                }
                else
                {
                    Process.Start("explorer.exe", "\"" + Path.GetDirectoryName(lastSavedPath) + "\"");
                }
            }
            catch (Exception ex) when (ex is System.ComponentModel.Win32Exception || ex is InvalidOperationException)
            {
                ShowError("Couldn't open the folder.", ex.Message);
            }
        }

        #endregion

        #region Merging

        private async void MergeButton_Click(object sender, EventArgs e)
        {
            if (IsMerging)
            {
                CancelMerge();
                return;
            }

            string outputPath = ValidateBeforeMerge();
            if (outputPath == null) return;

            var inputs = Tracks.Select(t => t.FullPath).ToList();
            var cancellation = new CancellationTokenSource();
            mergeCancellation = cancellation;
            SetMergingUi(true);

            var progress = new Progress<MergeProgress>(ShowProgress);
            try
            {
                long size = await Task.Run(
                    () => Mp3Concatenator.Merge(inputs, outputPath, progress, cancellation.Token));

                lastSavedPath = outputPath;
                progressBar.Value = 100;
                SetStatus("Saved " + Path.GetFileName(outputPath) + " (" + FormatSize(size) + ").", StatusKind.Success);
                showInFolderLink.Visible = true;

                // A new merge from the same list shouldn't silently replace this
                // file, so a suggested name moves on to the next free one.
                if (outputPathIsSuggested)
                {
                    SetOutputPath(UniquePath(Path.GetDirectoryName(outputPath), DefaultOutputName, ".mp3"), true);
                }
                else
                {
                    // Show the full path that was used, with ".mp3" if it was added.
                    SetOutputPath(outputPath, false);
                }
            }
            catch (OperationCanceledException)
            {
                progressBar.Value = 0;
                SetStatus("Merge cancelled. Nothing was saved.");
            }
            catch (Exception ex)
            {
                progressBar.Value = 0;
                SetStatus("The merge didn't finish. Nothing was saved.", StatusKind.Error);
                ShowError("Couldn't merge the files.", DescribeError(ex));
            }
            finally
            {
                mergeCancellation = null;
                cancellation.Dispose();
                SetMergingUi(false);
            }

            if (closeWhenMergeEnds)
            {
                Close();
            }
        }

        private void CancelMerge()
        {
            if (!IsMerging || mergeCancellation.IsCancellationRequested) return;
            mergeCancellation.Cancel();
            mergeButton.Enabled = false;
            SetStatus("Cancelling...");
        }

        /// <summary>Checks the list and output path, asking where needed. Returns the full output path, or null to stop.</summary>
        private string ValidateBeforeMerge()
        {
            if (listView.Items.Count < 2)
            {
                ShowInfo("Add at least 2 files to merge.");
                return null;
            }

            string text = outputTextBox.Text.Trim().Trim('"');
            if (text.Length == 0)
            {
                ShowInfo("Choose where to save the merged file.");
                outputTextBox.Focus();
                return null;
            }

            string outputPath = TryGetFullPath(text);
            if (outputPath == null || !Path.IsPathRooted(text) || outputPath.EndsWith("\\", StringComparison.Ordinal))
            {
                ShowInfo("\"" + text + "\" isn't a full file path. Click Browse to choose where to save the merged file.");
                outputTextBox.Focus();
                return null;
            }

            if (string.IsNullOrEmpty(Path.GetExtension(outputPath)))
            {
                outputPath += ".mp3";
            }

            string folder = Path.GetDirectoryName(outputPath);
            if (string.IsNullOrEmpty(folder) || !Directory.Exists(folder))
            {
                ShowInfo("The folder \"" + folder + "\" doesn't exist. Click Browse to choose another one.");
                outputTextBox.Focus();
                return null;
            }

            if (Directory.Exists(outputPath))
            {
                ShowInfo("\"" + outputPath + "\" is a folder. Add a file name, such as " + DefaultOutputName + ".mp3, to the end.");
                outputTextBox.Focus();
                return null;
            }

            if (Tracks.Any(t => string.Equals(t.FullPath, outputPath, StringComparison.OrdinalIgnoreCase)))
            {
                ShowInfo("\"" + Path.GetFileName(outputPath) + "\" is one of the files you're merging. Choose a different name for the merged file.");
                outputTextBox.Focus();
                return null;
            }

            var missing = Tracks.FirstOrDefault(t => !File.Exists(t.FullPath));
            if (missing != null)
            {
                ShowInfo("\"" + missing.FileName + "\" can't be found any more. It may have been moved or deleted. Remove it from the list and try again.");
                return null;
            }

            var unknown = Tracks.Where(t => !t.LooksLikeMp3).ToList();
            if (unknown.Count > 0)
            {
                string what = unknown.Count == 1
                    ? "\"" + unknown[0].FileName + "\" doesn't look like an MP3 file."
                    : unknown.Count + " files don't look like MP3 files.";
                var answer = MessageBox.Show(this,
                    what + " The merged file may not play correctly.\n\nMerge anyway?",
                    AppName, MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
                if (answer != DialogResult.Yes) return null;
            }

            if (File.Exists(outputPath) &&
                !string.Equals(outputPath, confirmedOverwritePath, StringComparison.OrdinalIgnoreCase))
            {
                var answer = MessageBox.Show(this,
                    "\"" + Path.GetFileName(outputPath) + "\" already exists in " + folder + ".\n\nReplace it?",
                    AppName, MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
                if (answer != DialogResult.Yes) return null;
            }

            return outputPath;
        }

        private void ShowProgress(MergeProgress p)
        {
            if (!IsMerging) return;

            progressBar.Value = Math.Max(progressBar.Minimum, Math.Min(progressBar.Maximum, p.Percent));
            Text = p.Percent + "% - " + AppName;
            SetStatus((p.Writing ? "Merging " : "Reading ") + p.FileNumber + " of " + p.FileCount + ": " + p.FileName);
        }

        private void SetMergingUi(bool merging)
        {
            listView.Enabled = !merging;
            dropZone.Enabled = !merging;
            outputTextBox.ReadOnly = merging;
            browseButton.Enabled = !merging;
            if (merging) showInFolderLink.Visible = false;

            mergeButton.Text = merging ? "&Cancel" : "&Merge";
            toolTip.SetToolTip(mergeButton, merging ? "Stop merging (Esc)" : null);
            mergeButton.Enabled = true;

            if (merging)
            {
                progressBar.Value = 0;
                SetStatus("Getting ready...");
            }
            else
            {
                Text = AppName;
            }

            RefreshButtons();
            if (!merging) listView.Focus();
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!IsMerging) return;

            if (closeWhenMergeEnds)
            {
                // Already stopping; close as soon as it has.
                e.Cancel = true;
                return;
            }

            var answer = MessageBox.Show(this,
                "A merge is still running. Stop it and close?",
                AppName, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            e.Cancel = true;
            if (answer == DialogResult.Yes && IsMerging)
            {
                closeWhenMergeEnds = true;
                CancelMerge();
            }
        }

        private static string DescribeError(Exception ex)
        {
            if (ex is UnauthorizedAccessException)
            {
                return "Windows didn't allow access to a file or folder. Try saving to another folder, such as Music or Desktop.\n\n" + ex.Message;
            }

            if (ex is FileNotFoundException || ex is DirectoryNotFoundException)
            {
                return "A file or folder couldn't be found. It may have been moved or deleted.\n\n" + ex.Message;
            }

            if (ex is IOException)
            {
                return "A file couldn't be read or written. It may be open in another program, or the disk may be full.\n\n" + ex.Message;
            }

            return ex.Message;
        }

        #endregion

        #region Shared helpers

        private void RefreshState()
        {
            int count = listView.Items.Count;
            listView.BeginUpdate();
            for (int i = 0; i < count; i++)
            {
                listView.Items[i].Text = (i + 1).ToString(CultureInfo.CurrentCulture);
            }

            listView.EndUpdate();

            bool empty = count == 0;
            listView.Visible = !empty;
            dropZone.Visible = empty;
            filesPanel.Padding = empty ? Padding.Empty : new Padding(1);
            filesPanel.BackColor = empty ? Theme.Background : Theme.Border;

            long totalSize = Tracks.Sum(t => t.Size);
            filesSummaryLabel.Text = empty
                ? "No files yet"
                : (count == 1 ? "1 file" : count + " files") + ", " + FormatSize(totalSize);

            UpdateWarning();
            RefreshButtons();
        }

        private void UpdateWarning()
        {
            var tracks = Tracks.ToList();
            var warnings = new List<string>();

            var unknown = tracks.Where(t => !t.LooksLikeMp3).ToList();
            if (unknown.Count == 1)
            {
                warnings.Add("\u26A0 \"" + unknown[0].FileName + "\" doesn't look like an MP3 file.");
            }
            else if (unknown.Count > 1)
            {
                warnings.Add("\u26A0 " + unknown.Count + " files don't look like MP3 files.");
            }

            // Mark the Format of files that differ from the most common one.
            string usual = tracks.Where(t => t.LooksLikeMp3).GroupBy(t => t.FormatText)
                .OrderByDescending(g => g.Count()).Select(g => g.Key).FirstOrDefault();
            foreach (ListViewItem item in listView.Items)
            {
                var track = (TrackItem)item.Tag;
                bool odd = !track.LooksLikeMp3 || (usual != null && track.FormatText != usual);
                item.SubItems[2].ForeColor = odd ? Theme.Warning : listView.ForeColor;
            }

            int formats = tracks.Where(t => t.LooksLikeMp3).Select(t => t.FormatText).Distinct().Count();
            if (formats > 1)
            {
                warnings.Add("\u26A0 These files don't all have the same sample rate and channels (marked in Format), "
                    + "so some players may play parts of the merged file at the wrong speed.");
            }

            warningLabel.Text = string.Join(Environment.NewLine, warnings);
            warningLabel.Visible = warnings.Count > 0;
            warningLabel.MaximumSize = new Size(Math.Max(200, rootLayout.ClientSize.Width - rootLayout.Padding.Horizontal), 0);
            listView.Invalidate();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (warningLabel != null && warningLabel.Visible)
            {
                warningLabel.MaximumSize = new Size(Math.Max(200, rootLayout.ClientSize.Width - rootLayout.Padding.Horizontal), 0);
            }
        }

        private void RefreshButtons()
        {
            bool idle = !IsMerging;
            int count = listView.Items.Count;
            var selected = listView.SelectedIndices.Cast<int>().ToList();

            addButton.Enabled = idle;
            clearButton.Enabled = idle && count > 0;
            removeButton.Enabled = idle && selected.Count > 0;
            moveUpButton.Enabled = idle && selected.Count > 0 && selected.Min() > 0;
            moveDownButton.Enabled = idle && selected.Count > 0 && selected.Max() < count - 1;

            if (idle)
            {
                mergeButton.Enabled = count >= 2 && !string.IsNullOrWhiteSpace(outputTextBox.Text);
                toolTip.SetToolTip(mergeButton, count < 2
                    ? "Add at least 2 files to merge"
                    : string.IsNullOrWhiteSpace(outputTextBox.Text) ? "Choose where to save the merged file" : "Join the files into one MP3");
            }
        }

        /// <summary>
        /// Takes down the full progress bar and the link to the last merged file,
        /// which no longer belong to the list on screen once it changes.
        /// </summary>
        private void ClearLastResult()
        {
            progressBar.Value = 0;
            showInFolderLink.Visible = false;
        }

        private enum StatusKind
        {
            Normal,
            Success,
            Error,
        }

        private void SetStatus(string text)
        {
            SetStatus(text, StatusKind.Normal);
        }

        private void SetStatus(string text, StatusKind kind)
        {
            statusLabel.Text = kind == StatusKind.Success ? "\u2713  " + text : text;
            statusLabel.AccessibleDescription = text;
            statusLabel.ForeColor = kind == StatusKind.Success ? Theme.Success
                : kind == StatusKind.Error ? Theme.Error
                : Theme.MutedText;
        }

        private void ApplyTheme()
        {
            BackColor = Theme.Background;
            ForeColor = Theme.Text;
            rootLayout.BackColor = Theme.Background;

            titleLabel.ForeColor = Theme.Text;
            subtitleLabel.ForeColor = Theme.MutedText;
            filesLabel.ForeColor = Theme.Text;
            saveLabel.ForeColor = Theme.Text;
            filesSummaryLabel.ForeColor = Theme.MutedText;
            hintLabel.ForeColor = Theme.MutedText;
            warningLabel.ForeColor = Theme.Warning;
            warningLabel.BackColor = Theme.WarningFill;

            Theme.StyleButton(addButton, false);
            Theme.StyleButton(removeButton, false);
            Theme.StyleButton(moveUpButton, false);
            Theme.StyleButton(moveDownButton, false);
            Theme.StyleButton(clearButton, false);
            Theme.StyleButton(browseButton, false);
            Theme.StyleButton(mergeButton, true);

            // Thin borders come from a 1-pixel padding around a panel filled
            // with the border color, which looks the same on every Windows version.
            outputBorderPanel.BackColor = Theme.Border;
            outputInnerPanel.BackColor = Theme.Background;
            outputTextBox.BackColor = Theme.Background;
            outputTextBox.ForeColor = Theme.Text;
            outputTextBox.Enter += (sender, e) => outputBorderPanel.BackColor = Theme.Accent;
            outputTextBox.Leave += (sender, e) => outputBorderPanel.BackColor = Theme.Border;

            footerLayout.BackColor = Theme.Surface;
            footerLayout.Paint += (sender, e) =>
            {
                using (var pen = new Pen(Theme.Border))
                {
                    e.Graphics.DrawLine(pen, 0, 0, footerLayout.Width, 0);
                }
            };

            showInFolderLink.LinkColor = Theme.Accent;
            showInFolderLink.ActiveLinkColor = Theme.AccentPressed;
            showInFolderLink.VisitedLinkColor = Theme.Accent;
            showInFolderLink.LinkBehavior = LinkBehavior.HoverUnderline;
        }

        private void ShowInfo(string message)
        {
            MessageBox.Show(this, message, AppName, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ShowError(string title, string details)
        {
            MessageBox.Show(this, title + "\n\n" + details, AppName, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        internal static string FormatSize(long bytes)
        {
            string[] units = { "bytes", "KB", "MB", "GB", "TB" };
            double value = bytes;
            int unit = 0;
            while (value >= 1024 && unit < units.Length - 1)
            {
                value /= 1024;
                unit++;
            }

            return unit == 0
                ? bytes.ToString("N0", CultureInfo.CurrentCulture) + " bytes"
                : value.ToString(value < 10 ? "0.0" : "0", CultureInfo.CurrentCulture) + " " + units[unit];
        }

        /// <summary>Sorts names the way Explorer does, so "Track 2" comes before "Track 10".</summary>
        internal sealed class NaturalStringComparer : IComparer<string>
        {
            public static readonly NaturalStringComparer Instance = new NaturalStringComparer();

            public int Compare(string x, string y)
            {
                x = x ?? string.Empty;
                y = y ?? string.Empty;
                int i = 0, j = 0;
                while (i < x.Length && j < y.Length)
                {
                    if (char.IsDigit(x[i]) && char.IsDigit(y[j]))
                    {
                        int startX = i, startY = j;
                        while (i < x.Length && char.IsDigit(x[i])) i++;
                        while (j < y.Length && char.IsDigit(y[j])) j++;

                        // Compare the numbers by value: drop leading zeros, then
                        // the longer one is bigger, then digit by digit.
                        string numberX = x.Substring(startX, i - startX).TrimStart('0');
                        string numberY = y.Substring(startY, j - startY).TrimStart('0');
                        int result = numberX.Length.CompareTo(numberY.Length);
                        if (result == 0) result = string.CompareOrdinal(numberX, numberY);
                        if (result != 0) return result;
                    }
                    else
                    {
                        int startX = i, startY = j;
                        while (i < x.Length && !char.IsDigit(x[i])) i++;
                        while (j < y.Length && !char.IsDigit(y[j])) j++;
                        int result = string.Compare(x.Substring(startX, i - startX), y.Substring(startY, j - startY),
                            StringComparison.CurrentCultureIgnoreCase);
                        if (result != 0) return result;
                    }
                }

                int remaining = (x.Length - i).CompareTo(y.Length - j);
                return remaining != 0 ? remaining : string.Compare(x, y, StringComparison.OrdinalIgnoreCase);
            }
        }

        #endregion
    }
}
