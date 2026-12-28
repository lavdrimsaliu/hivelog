namespace HiveLog.App.Controls
{
    partial class StatTile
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
            layout = new TableLayoutPanel();
            captionLabel = new Label();
            valueLabel = new Label();
            detailLabel = new Label();
            layout.SuspendLayout();
            SuspendLayout();
            // 
            // layout
            // 
            layout.ColumnCount = 1;
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.Controls.Add(captionLabel, 0, 0);
            layout.Controls.Add(valueLabel, 0, 1);
            layout.Controls.Add(detailLabel, 0, 2);
            layout.RowCount = 3;
            layout.RowStyles.Add(new RowStyle());
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle());
            layout.Dock = DockStyle.Fill;
            layout.Padding = new Padding(14, 10, 8, 10);
            layout.Size = new Size(220, 104);
            layout.Name = "layout";
            layout.TabIndex = 0;
            // 
            // captionLabel
            // 
            captionLabel.AutoSize = true;
            captionLabel.Anchor = AnchorStyles.Left;
            captionLabel.Margin = new Padding(4, 0, 0, 0);
            captionLabel.Tag = "muted";
            captionLabel.Text = "Caption";
            captionLabel.Name = "captionLabel";
            captionLabel.TabIndex = 0;
            // 
            // valueLabel
            // 
            valueLabel.AutoSize = true;
            valueLabel.Anchor = AnchorStyles.Left;
            valueLabel.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            valueLabel.Margin = new Padding(0);
            valueLabel.Text = "0";
            valueLabel.Name = "valueLabel";
            valueLabel.TabIndex = 1;
            // 
            // detailLabel
            // 
            detailLabel.AutoSize = true;
            detailLabel.Anchor = AnchorStyles.Left;
            detailLabel.Margin = new Padding(4, 0, 0, 0);
            detailLabel.Font = new Font("Segoe UI", 9F);
            detailLabel.Tag = "muted";
            detailLabel.Text = "";
            detailLabel.Name = "detailLabel";
            detailLabel.TabIndex = 2;
            // 
            // StatTile
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Size = new Size(220, 104);
            Tag = "surface";
            Controls.Add(layout);
            Name = "StatTile";
            layout.ResumeLayout(false);
            layout.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TableLayoutPanel layout;
        private Label captionLabel;
        private Label valueLabel;
        private Label detailLabel;
    }
}
