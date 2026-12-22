
namespace Mp3Merger
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.rootLayout = new System.Windows.Forms.TableLayoutPanel();
            this.filesHeaderLayout = new System.Windows.Forms.TableLayoutPanel();
            this.filesLabel = new System.Windows.Forms.Label();
            this.filesSummaryLabel = new System.Windows.Forms.Label();
            this.filesLayout = new System.Windows.Forms.TableLayoutPanel();
            this.filesPanel = new System.Windows.Forms.Panel();
            this.listView = new Mp3Merger.Controls.FileListView();
            this.numberColumn = new System.Windows.Forms.ColumnHeader();
            this.nameColumn = new System.Windows.Forms.ColumnHeader();
            this.formatColumn = new System.Windows.Forms.ColumnHeader();
            this.sizeColumn = new System.Windows.Forms.ColumnHeader();
            this.folderColumn = new System.Windows.Forms.ColumnHeader();
            this.dropZone = new Mp3Merger.Controls.DropZone();
            this.fileButtonsPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.addButton = new System.Windows.Forms.Button();
            this.removeButton = new System.Windows.Forms.Button();
            this.moveUpButton = new System.Windows.Forms.Button();
            this.moveDownButton = new System.Windows.Forms.Button();
            this.clearButton = new System.Windows.Forms.Button();
            this.hintLabel = new System.Windows.Forms.Label();
            this.warningLabel = new System.Windows.Forms.Label();
            this.saveLabel = new System.Windows.Forms.Label();
            this.saveLayout = new System.Windows.Forms.TableLayoutPanel();
            this.outputBorderPanel = new System.Windows.Forms.Panel();
            this.outputInnerPanel = new System.Windows.Forms.Panel();
            this.outputTextBox = new System.Windows.Forms.TextBox();
            this.browseButton = new System.Windows.Forms.Button();
            this.progressBar = new Mp3Merger.Controls.SlimProgressBar();
            this.footerLayout = new System.Windows.Forms.TableLayoutPanel();
            this.headerLayout = new System.Windows.Forms.TableLayoutPanel();
            this.titleLabel = new System.Windows.Forms.Label();
            this.subtitleLabel = new System.Windows.Forms.Label();
            this.statusLayout = new System.Windows.Forms.TableLayoutPanel();
            this.statusLabel = new System.Windows.Forms.Label();
            this.showInFolderLink = new System.Windows.Forms.LinkLabel();
            this.mergeButton = new System.Windows.Forms.Button();
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.rootLayout.SuspendLayout();
            this.filesHeaderLayout.SuspendLayout();
            this.filesLayout.SuspendLayout();
            this.filesPanel.SuspendLayout();
            this.fileButtonsPanel.SuspendLayout();
            this.saveLayout.SuspendLayout();
            this.outputBorderPanel.SuspendLayout();
            this.outputInnerPanel.SuspendLayout();
            this.statusLayout.SuspendLayout();
            this.footerLayout.SuspendLayout();
            this.headerLayout.SuspendLayout();
            this.SuspendLayout();
            //
            // rootLayout
            //
            this.rootLayout.ColumnCount = 1;
            this.rootLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.rootLayout.Controls.Add(this.headerLayout, 0, 0);
            this.rootLayout.Controls.Add(this.filesHeaderLayout, 0, 1);
            this.rootLayout.Controls.Add(this.filesLayout, 0, 2);
            this.rootLayout.Controls.Add(this.hintLabel, 0, 3);
            this.rootLayout.Controls.Add(this.warningLabel, 0, 4);
            this.rootLayout.Controls.Add(this.saveLabel, 0, 5);
            this.rootLayout.Controls.Add(this.saveLayout, 0, 6);
            this.rootLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rootLayout.Location = new System.Drawing.Point(0, 0);
            this.rootLayout.Name = "rootLayout";
            this.rootLayout.Padding = new System.Windows.Forms.Padding(18, 14, 18, 12);
            this.rootLayout.RowCount = 7;
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.rootLayout.Size = new System.Drawing.Size(720, 470);
            this.rootLayout.TabIndex = 0;
            //
            // headerLayout
            //
            this.headerLayout.AutoSize = true;
            this.headerLayout.ColumnCount = 1;
            this.headerLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.headerLayout.Controls.Add(this.titleLabel, 0, 0);
            this.headerLayout.Controls.Add(this.subtitleLabel, 0, 1);
            this.headerLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.headerLayout.Margin = new System.Windows.Forms.Padding(0, 0, 0, 14);
            this.headerLayout.Name = "headerLayout";
            this.headerLayout.RowCount = 2;
            this.headerLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.headerLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.headerLayout.TabIndex = 0;
            //
            // titleLabel
            //
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 16F, System.Drawing.FontStyle.Bold);
            this.titleLabel.Margin = new System.Windows.Forms.Padding(0);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "MP3 Merger";
            this.titleLabel.UseMnemonic = false;
            //
            // subtitleLabel
            //
            this.subtitleLabel.AutoSize = true;
            this.subtitleLabel.Margin = new System.Windows.Forms.Padding(1, 2, 0, 0);
            this.subtitleLabel.Name = "subtitleLabel";
            this.subtitleLabel.TabIndex = 1;
            this.subtitleLabel.Text = "Join MP3 files into one, in the order you choose. No re-encoding, so no quality loss.";
            this.subtitleLabel.UseMnemonic = false;
            //
            // filesHeaderLayout
            //
            this.filesHeaderLayout.AutoSize = true;
            this.filesHeaderLayout.ColumnCount = 2;
            this.filesHeaderLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.filesHeaderLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.filesHeaderLayout.Controls.Add(this.filesLabel, 0, 0);
            this.filesHeaderLayout.Controls.Add(this.filesSummaryLabel, 1, 0);
            this.filesHeaderLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.filesHeaderLayout.Margin = new System.Windows.Forms.Padding(0);
            this.filesHeaderLayout.Name = "filesHeaderLayout";
            this.filesHeaderLayout.RowCount = 1;
            this.filesHeaderLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.filesHeaderLayout.Size = new System.Drawing.Size(666, 25);
            this.filesHeaderLayout.TabIndex = 1;
            //
            // filesLabel
            //
            this.filesLabel.AutoSize = true;
            this.filesLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold);
            this.filesLabel.Margin = new System.Windows.Forms.Padding(0, 3, 3, 8);
            this.filesLabel.Name = "filesLabel";
            this.filesLabel.TabIndex = 0;
            this.filesLabel.Text = "1. &Files to merge";
            //
            // filesSummaryLabel
            //
            this.filesSummaryLabel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.filesSummaryLabel.AutoSize = true;
            this.filesSummaryLabel.ForeColor = System.Drawing.SystemColors.GrayText;
            this.filesSummaryLabel.Name = "filesSummaryLabel";
            this.filesSummaryLabel.TabIndex = 1;
            this.filesSummaryLabel.Text = "No files yet";
            //
            // filesLayout
            //
            this.filesLayout.ColumnCount = 2;
            this.filesLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.filesLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.filesLayout.Controls.Add(this.filesPanel, 0, 0);
            this.filesLayout.Controls.Add(this.fileButtonsPanel, 1, 0);
            this.filesLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.filesLayout.Margin = new System.Windows.Forms.Padding(0);
            this.filesLayout.Name = "filesLayout";
            this.filesLayout.RowCount = 1;
            this.filesLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.filesLayout.Size = new System.Drawing.Size(666, 280);
            this.filesLayout.TabIndex = 2;
            //
            // filesPanel
            //
            this.filesPanel.Controls.Add(this.listView);
            this.filesPanel.Controls.Add(this.dropZone);
            this.filesPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.filesPanel.Name = "filesPanel";
            this.filesPanel.TabIndex = 0;
            //
            // listView
            //
            this.listView.AccessibleName = "Files to merge";
            this.listView.AllowDrop = true;
            this.listView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.numberColumn,
            this.nameColumn,
            this.formatColumn,
            this.sizeColumn,
            this.folderColumn});
            this.listView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listView.FullRowSelect = true;
            this.listView.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.listView.HideSelection = false;
            this.listView.Name = "listView";
            this.listView.ShowItemToolTips = true;
            this.listView.TabIndex = 0;
            this.listView.UseCompatibleStateImageBehavior = false;
            this.listView.View = System.Windows.Forms.View.Details;
            this.listView.ItemDrag += new System.Windows.Forms.ItemDragEventHandler(this.ListView_ItemDrag);
            this.listView.SelectedIndexChanged += new System.EventHandler(this.ListView_SelectedIndexChanged);
            this.listView.DragDrop += new System.Windows.Forms.DragEventHandler(this.ListView_DragDrop);
            this.listView.DragEnter += new System.Windows.Forms.DragEventHandler(this.ListView_DragOver);
            this.listView.DragOver += new System.Windows.Forms.DragEventHandler(this.ListView_DragOver);
            this.listView.DragLeave += new System.EventHandler(this.ListView_DragLeave);
            this.listView.KeyDown += new System.Windows.Forms.KeyEventHandler(this.ListView_KeyDown);
            this.listView.Resize += new System.EventHandler(this.ListView_Resize);
            //
            // numberColumn
            //
            this.numberColumn.Text = "#";
            this.numberColumn.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numberColumn.Width = 36;
            //
            // nameColumn
            //
            this.nameColumn.Text = "Name";
            this.nameColumn.Width = 190;
            //
            // formatColumn
            //
            this.formatColumn.Text = "Format";
            this.formatColumn.Width = 130;
            //
            // sizeColumn
            //
            this.sizeColumn.Text = "Size";
            this.sizeColumn.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.sizeColumn.Width = 70;
            //
            // folderColumn
            //
            this.folderColumn.Text = "Folder";
            this.folderColumn.Width = 120;
            //
            // dropZone
            //
            this.dropZone.AllowDrop = true;
            this.dropZone.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dropZone.Name = "dropZone";
            this.dropZone.TabIndex = 1;
            this.dropZone.Click += new System.EventHandler(this.AddButton_Click);
            this.dropZone.DragDrop += new System.Windows.Forms.DragEventHandler(this.ListView_DragDrop);
            this.dropZone.DragEnter += new System.Windows.Forms.DragEventHandler(this.ListView_DragOver);
            this.dropZone.DragOver += new System.Windows.Forms.DragEventHandler(this.ListView_DragOver);
            //
            // fileButtonsPanel
            //
            this.fileButtonsPanel.AutoSize = true;
            this.fileButtonsPanel.Controls.Add(this.addButton);
            this.fileButtonsPanel.Controls.Add(this.removeButton);
            this.fileButtonsPanel.Controls.Add(this.moveUpButton);
            this.fileButtonsPanel.Controls.Add(this.moveDownButton);
            this.fileButtonsPanel.Controls.Add(this.clearButton);
            this.fileButtonsPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fileButtonsPanel.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.fileButtonsPanel.Margin = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.fileButtonsPanel.Name = "fileButtonsPanel";
            this.fileButtonsPanel.TabIndex = 1;
            this.fileButtonsPanel.WrapContents = false;
            //
            // addButton
            //
            this.addButton.Margin = new System.Windows.Forms.Padding(3, 0, 3, 12);
            this.addButton.Name = "addButton";
            this.addButton.Size = new System.Drawing.Size(124, 32);
            this.addButton.TabIndex = 0;
            this.addButton.Text = "+  &Add files...";
            this.toolTip.SetToolTip(this.addButton, "Add MP3 files to the end of the list (Ctrl+O)");
            this.addButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.addButton.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.addButton.Click += new System.EventHandler(this.AddButton_Click);
            //
            // removeButton
            //
            this.removeButton.Margin = new System.Windows.Forms.Padding(3, 0, 3, 12);
            this.removeButton.Name = "removeButton";
            this.removeButton.Size = new System.Drawing.Size(124, 32);
            this.removeButton.TabIndex = 1;
            this.removeButton.Text = "&Remove";
            this.toolTip.SetToolTip(this.removeButton, "Remove the selected files (Delete)");
            this.removeButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.removeButton.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.removeButton.Click += new System.EventHandler(this.RemoveButton_Click);
            //
            // moveUpButton
            //
            this.moveUpButton.Margin = new System.Windows.Forms.Padding(3, 0, 3, 3);
            this.moveUpButton.Name = "moveUpButton";
            this.moveUpButton.Size = new System.Drawing.Size(124, 32);
            this.moveUpButton.TabIndex = 2;
            this.moveUpButton.Text = "\u2191  Move &up";
            this.toolTip.SetToolTip(this.moveUpButton, "Play the selected files earlier (Ctrl+Up)");
            this.moveUpButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.moveUpButton.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.moveUpButton.Click += new System.EventHandler(this.MoveUpButton_Click);
            //
            // moveDownButton
            //
            this.moveDownButton.Margin = new System.Windows.Forms.Padding(3, 0, 3, 12);
            this.moveDownButton.Name = "moveDownButton";
            this.moveDownButton.Size = new System.Drawing.Size(124, 32);
            this.moveDownButton.TabIndex = 3;
            this.moveDownButton.Text = "\u2193  Move &down";
            this.toolTip.SetToolTip(this.moveDownButton, "Play the selected files later (Ctrl+Down)");
            this.moveDownButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.moveDownButton.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.moveDownButton.Click += new System.EventHandler(this.MoveDownButton_Click);
            //
            // clearButton
            //
            this.clearButton.Margin = new System.Windows.Forms.Padding(3, 0, 3, 3);
            this.clearButton.Name = "clearButton";
            this.clearButton.Size = new System.Drawing.Size(124, 32);
            this.clearButton.TabIndex = 4;
            this.clearButton.Text = "&Clear list";
            this.toolTip.SetToolTip(this.clearButton, "Remove every file from the list");
            this.clearButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.clearButton.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.clearButton.Click += new System.EventHandler(this.ClearButton_Click);
            //
            // hintLabel
            //
            this.hintLabel.AutoSize = true;
            this.hintLabel.ForeColor = System.Drawing.SystemColors.GrayText;
            this.hintLabel.Margin = new System.Windows.Forms.Padding(0, 8, 3, 0);
            this.hintLabel.Name = "hintLabel";
            this.hintLabel.TabIndex = 3;
            this.hintLabel.Text = "Files are joined from top to bottom. Drag them to change the order.";
            //
            // warningLabel
            //
            this.warningLabel.AutoSize = true;
            this.warningLabel.Margin = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.warningLabel.Padding = new System.Windows.Forms.Padding(8, 6, 8, 6);
            this.warningLabel.Name = "warningLabel";
            this.warningLabel.TabIndex = 4;
            this.warningLabel.UseMnemonic = false;
            this.warningLabel.Visible = false;
            //
            // saveLabel
            //
            this.saveLabel.AutoSize = true;
            this.saveLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold);
            this.saveLabel.Margin = new System.Windows.Forms.Padding(0, 18, 3, 8);
            this.saveLabel.Name = "saveLabel";
            this.saveLabel.TabIndex = 5;
            this.saveLabel.Text = "2. &Save as";
            //
            // saveLayout
            //
            this.saveLayout.AutoSize = true;
            this.saveLayout.ColumnCount = 2;
            this.saveLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.saveLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.saveLayout.Controls.Add(this.outputBorderPanel, 0, 0);
            this.saveLayout.Controls.Add(this.browseButton, 1, 0);
            this.saveLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.saveLayout.Margin = new System.Windows.Forms.Padding(0);
            this.saveLayout.Name = "saveLayout";
            this.saveLayout.RowCount = 1;
            this.saveLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.saveLayout.TabIndex = 6;
            //
            // outputBorderPanel
            //
            this.outputBorderPanel.Controls.Add(this.outputInnerPanel);
            this.outputBorderPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.outputBorderPanel.Margin = new System.Windows.Forms.Padding(0);
            this.outputBorderPanel.Name = "outputBorderPanel";
            this.outputBorderPanel.Padding = new System.Windows.Forms.Padding(1);
            this.outputBorderPanel.Size = new System.Drawing.Size(550, 32);
            this.outputBorderPanel.TabIndex = 0;
            //
            // outputInnerPanel
            //
            this.outputInnerPanel.Controls.Add(this.outputTextBox);
            this.outputInnerPanel.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.outputInnerPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.outputInnerPanel.Name = "outputInnerPanel";
            this.outputInnerPanel.Padding = new System.Windows.Forms.Padding(8, 6, 8, 0);
            this.outputInnerPanel.TabIndex = 0;
            this.outputInnerPanel.Click += new System.EventHandler(this.OutputInnerPanel_Click);
            //
            // outputTextBox
            //
            this.outputTextBox.AccessibleName = "Save the merged file as";
            this.outputTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.outputTextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.outputTextBox.Margin = new System.Windows.Forms.Padding(0);
            this.outputTextBox.Name = "outputTextBox";
            this.outputTextBox.TabIndex = 0;
            this.toolTip.SetToolTip(this.outputTextBox, "Where the merged file is saved. You can type a path or click Browse.");
            this.outputTextBox.TextChanged += new System.EventHandler(this.OutputTextBox_TextChanged);
            //
            // browseButton
            //
            this.browseButton.Margin = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.browseButton.Name = "browseButton";
            this.browseButton.Size = new System.Drawing.Size(124, 32);
            this.browseButton.TabIndex = 1;
            this.browseButton.Text = "&Browse...";
            this.toolTip.SetToolTip(this.browseButton, "Choose the folder and name for the merged file");
                        this.browseButton.Click += new System.EventHandler(this.BrowseButton_Click);
            //
            // footerLayout
            //
            this.footerLayout.AutoSize = true;
            this.footerLayout.ColumnCount = 1;
            this.footerLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.footerLayout.Controls.Add(this.progressBar, 0, 0);
            this.footerLayout.Controls.Add(this.statusLayout, 0, 1);
            this.footerLayout.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.footerLayout.Name = "footerLayout";
            this.footerLayout.Padding = new System.Windows.Forms.Padding(18, 12, 18, 12);
            this.footerLayout.RowCount = 2;
            this.footerLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.footerLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.footerLayout.TabIndex = 1;
            //
            // progressBar
            //
            this.progressBar.AccessibleName = "Merge progress";
            this.progressBar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.progressBar.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new System.Drawing.Size(684, 6);
            this.progressBar.TabIndex = 0;
            //
            // statusLayout
            //
            this.statusLayout.AutoSize = true;
            this.statusLayout.ColumnCount = 3;
            this.statusLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.statusLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.statusLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.statusLayout.Controls.Add(this.statusLabel, 0, 0);
            this.statusLayout.Controls.Add(this.showInFolderLink, 1, 0);
            this.statusLayout.Controls.Add(this.mergeButton, 2, 0);
            this.statusLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statusLayout.Margin = new System.Windows.Forms.Padding(0);
            this.statusLayout.Name = "statusLayout";
            this.statusLayout.RowCount = 1;
            this.statusLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.statusLayout.TabIndex = 1;
            //
            // statusLabel
            //
            this.statusLabel.AccessibleRole = System.Windows.Forms.AccessibleRole.StatusBar;
            this.statusLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.statusLabel.AutoEllipsis = true;
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Margin = new System.Windows.Forms.Padding(0);
            this.statusLabel.Size = new System.Drawing.Size(400, 20);
            this.statusLabel.TabIndex = 0;
            this.statusLabel.UseMnemonic = false;
            //
            // showInFolderLink
            //
            this.showInFolderLink.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.showInFolderLink.AutoSize = true;
            this.showInFolderLink.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.showInFolderLink.Name = "showInFolderLink";
            this.showInFolderLink.TabIndex = 1;
            this.showInFolderLink.TabStop = true;
            this.showInFolderLink.Text = "Show in folder";
            this.showInFolderLink.Visible = false;
            this.showInFolderLink.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.ShowInFolderLink_LinkClicked);
            //
            // mergeButton
            //
            this.mergeButton.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.mergeButton.Margin = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.mergeButton.Name = "mergeButton";
            this.mergeButton.Size = new System.Drawing.Size(140, 38);
            this.mergeButton.TabIndex = 2;
            this.mergeButton.Text = "&Merge";
                        this.mergeButton.Click += new System.EventHandler(this.MergeButton_Click);
            //
            // MainForm
            //
            // The font comes first: set after AutoScaleDimensions, it cancels the scaling.
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(720, 560);
            this.Controls.Add(this.rootLayout);
            this.Controls.Add(this.footerLayout);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(600, 520);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "CSharpForge MP3 Merger";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.rootLayout.ResumeLayout(false);
            this.rootLayout.PerformLayout();
            this.filesHeaderLayout.ResumeLayout(false);
            this.filesHeaderLayout.PerformLayout();
            this.filesLayout.ResumeLayout(false);
            this.filesLayout.PerformLayout();
            this.filesPanel.ResumeLayout(false);
            this.fileButtonsPanel.ResumeLayout(false);
            this.saveLayout.ResumeLayout(false);
            this.saveLayout.PerformLayout();
            this.outputBorderPanel.ResumeLayout(false);
            this.outputInnerPanel.ResumeLayout(false);
            this.outputInnerPanel.PerformLayout();
            this.statusLayout.ResumeLayout(false);
            this.statusLayout.PerformLayout();
            this.footerLayout.ResumeLayout(false);
            this.footerLayout.PerformLayout();
            this.headerLayout.ResumeLayout(false);
            this.headerLayout.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel rootLayout;
        private System.Windows.Forms.TableLayoutPanel filesHeaderLayout;
        private System.Windows.Forms.Label filesLabel;
        private System.Windows.Forms.Label filesSummaryLabel;
        private System.Windows.Forms.TableLayoutPanel filesLayout;
        private System.Windows.Forms.Panel filesPanel;
        private Mp3Merger.Controls.FileListView listView;
        private System.Windows.Forms.ColumnHeader numberColumn;
        private System.Windows.Forms.ColumnHeader nameColumn;
        private System.Windows.Forms.ColumnHeader formatColumn;
        private System.Windows.Forms.ColumnHeader sizeColumn;
        private System.Windows.Forms.ColumnHeader folderColumn;
        private Mp3Merger.Controls.DropZone dropZone;
        private System.Windows.Forms.FlowLayoutPanel fileButtonsPanel;
        private System.Windows.Forms.Button addButton;
        private System.Windows.Forms.Button removeButton;
        private System.Windows.Forms.Button moveUpButton;
        private System.Windows.Forms.Button moveDownButton;
        private System.Windows.Forms.Button clearButton;
        private System.Windows.Forms.Label hintLabel;
        private System.Windows.Forms.Label warningLabel;
        private System.Windows.Forms.Label saveLabel;
        private System.Windows.Forms.TableLayoutPanel saveLayout;
        private System.Windows.Forms.Panel outputBorderPanel;
        private System.Windows.Forms.Panel outputInnerPanel;
        private System.Windows.Forms.TextBox outputTextBox;
        private System.Windows.Forms.Button browseButton;
        private Mp3Merger.Controls.SlimProgressBar progressBar;
        private System.Windows.Forms.TableLayoutPanel footerLayout;
        private System.Windows.Forms.TableLayoutPanel headerLayout;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label subtitleLabel;
        private System.Windows.Forms.TableLayoutPanel statusLayout;
        private System.Windows.Forms.Label statusLabel;
        private System.Windows.Forms.LinkLabel showInFolderLink;
        private System.Windows.Forms.Button mergeButton;
        private System.Windows.Forms.ToolTip toolTip;
    }
}
