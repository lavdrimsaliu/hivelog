using HiveLog.App.Controls;

namespace HiveLog.App.Pages
{
    partial class DataPage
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
            rootLayout = new TableLayoutPanel();
            exportButton = new Button();
            exportLabel = new Label();
            importButton = new Button();
            importLabel = new Label();
            sampleButton = new Button();
            sampleLabel = new Label();
            folderButton = new Button();
            folderLabel = new Label();
            busyBar = new ProgressBar();
            rootLayout.SuspendLayout();
            SuspendLayout();
            // 
            // rootLayout
            // 
            rootLayout.ColumnCount = 2;
            rootLayout.ColumnStyles.Add(new ColumnStyle());
            rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rootLayout.Controls.Add(exportButton, 0, 0);
            rootLayout.Controls.Add(exportLabel, 1, 0);
            rootLayout.Controls.Add(importButton, 0, 1);
            rootLayout.Controls.Add(importLabel, 1, 1);
            rootLayout.Controls.Add(sampleButton, 0, 2);
            rootLayout.Controls.Add(sampleLabel, 1, 2);
            rootLayout.Controls.Add(folderButton, 0, 3);
            rootLayout.Controls.Add(folderLabel, 1, 3);
            rootLayout.Controls.Add(busyBar, 0, 4);
            rootLayout.SetColumnSpan(busyBar, 2);
            rootLayout.RowCount = 6;
            rootLayout.RowStyles.Add(new RowStyle());
            rootLayout.RowStyles.Add(new RowStyle());
            rootLayout.RowStyles.Add(new RowStyle());
            rootLayout.RowStyles.Add(new RowStyle());
            rootLayout.RowStyles.Add(new RowStyle());
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            rootLayout.Dock = DockStyle.Fill;
            rootLayout.Padding = new Padding(16);
            rootLayout.Margin = new Padding(0);
            rootLayout.Tag = "surface";
            rootLayout.Size = new Size(940, 640);
            rootLayout.Name = "rootLayout";
            rootLayout.TabIndex = 0;
            // 
            // exportButton
            // 
            exportButton.Size = new Size(190, 34);
            exportButton.Margin = new Padding(0, 0, 8, 0);
            exportButton.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            exportButton.Tag = "primary";
            exportButton.Text = "Export backup";
            exportButton.Name = "exportButton";
            exportButton.TabIndex = 0;
            exportButton.Click += exportButton_Click;
            // 
            // exportLabel
            // 
            exportLabel.AutoSize = true;
            exportLabel.Anchor = AnchorStyles.Left;
            exportLabel.Margin = new Padding(12, 14, 0, 14);
            exportLabel.MaximumSize = new Size(620, 0);
            exportLabel.Text = "Saves all apiaries, hives and records to one JSON file. Keep it on a USB stick or in the cloud.";
            exportLabel.Name = "exportLabel";
            exportLabel.TabIndex = 1;
            // 
            // importButton
            // 
            importButton.Size = new Size(190, 34);
            importButton.Margin = new Padding(0, 0, 8, 0);
            importButton.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            importButton.Text = "Import backup";
            importButton.Name = "importButton";
            importButton.TabIndex = 2;
            importButton.Click += importButton_Click;
            // 
            // importLabel
            // 
            importLabel.AutoSize = true;
            importLabel.Anchor = AnchorStyles.Left;
            importLabel.Margin = new Padding(12, 14, 0, 14);
            importLabel.MaximumSize = new Size(620, 0);
            importLabel.Text = "Replaces everything with the content of a backup file. The file is checked first, and your current data is saved to the data folder before anything changes.";
            importLabel.Name = "importLabel";
            importLabel.TabIndex = 3;
            // 
            // sampleButton
            // 
            sampleButton.Size = new Size(190, 34);
            sampleButton.Margin = new Padding(0, 0, 8, 0);
            sampleButton.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            sampleButton.Text = "Load sample data";
            sampleButton.Name = "sampleButton";
            sampleButton.TabIndex = 4;
            sampleButton.Click += sampleButton_Click;
            // 
            // sampleLabel
            // 
            sampleLabel.AutoSize = true;
            sampleLabel.Anchor = AnchorStyles.Left;
            sampleLabel.Margin = new Padding(12, 14, 0, 14);
            sampleLabel.MaximumSize = new Size(620, 0);
            sampleLabel.Text = "Replaces everything with an invented example: 3 apiaries and 13 hives with two years of records.";
            sampleLabel.Name = "sampleLabel";
            sampleLabel.TabIndex = 5;
            // 
            // folderButton
            // 
            folderButton.Size = new Size(190, 34);
            folderButton.Margin = new Padding(0, 0, 8, 0);
            folderButton.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            folderButton.Text = "Open data folder";
            folderButton.Name = "folderButton";
            folderButton.TabIndex = 6;
            folderButton.Click += folderButton_Click;
            // 
            // folderLabel
            // 
            folderLabel.AutoSize = true;
            folderLabel.Anchor = AnchorStyles.Left;
            folderLabel.Margin = new Padding(12, 14, 0, 14);
            folderLabel.MaximumSize = new Size(620, 0);
            folderLabel.Text = "Shows the folder with the database file, automatic backups and the error log.";
            folderLabel.Name = "folderLabel";
            folderLabel.TabIndex = 7;
            // 
            // busyBar
            // 
            busyBar.Dock = DockStyle.Fill;
            busyBar.Style = ProgressBarStyle.Marquee;
            busyBar.Height = 8;
            busyBar.Margin = new Padding(0, 12, 0, 0);
            busyBar.Visible = false;
            busyBar.Name = "busyBar";
            busyBar.TabIndex = 8;
            // 
            // DataPage
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Size = new Size(940, 640);
            Controls.Add(rootLayout);
            Name = "DataPage";
            rootLayout.ResumeLayout(false);
            rootLayout.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TableLayoutPanel rootLayout;
        private Button exportButton;
        private Label exportLabel;
        private Button importButton;
        private Label importLabel;
        private Button sampleButton;
        private Label sampleLabel;
        private Button folderButton;
        private Label folderLabel;
        private ProgressBar busyBar;
    }
}
