using HiveLog.App.Controls;

namespace HiveLog.App.Pages
{
    partial class HelpPage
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
            helpText = new RichTextBox();
            weatherLink = new LinkLabel();
            versionLabel = new Label();
            rootLayout.SuspendLayout();
            SuspendLayout();
            // 
            // rootLayout
            // 
            rootLayout.ColumnCount = 1;
            rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rootLayout.Controls.Add(helpText, 0, 0);
            rootLayout.Controls.Add(weatherLink, 0, 1);
            rootLayout.Controls.Add(versionLabel, 0, 2);
            rootLayout.RowCount = 3;
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            rootLayout.RowStyles.Add(new RowStyle());
            rootLayout.RowStyles.Add(new RowStyle());
            rootLayout.Dock = DockStyle.Fill;
            rootLayout.Padding = new Padding(20, 16, 12, 12);
            rootLayout.Margin = new Padding(0);
            rootLayout.Tag = "surface";
            rootLayout.Size = new Size(940, 640);
            rootLayout.Name = "rootLayout";
            rootLayout.TabIndex = 0;
            // 
            // helpText
            // 
            helpText.Dock = DockStyle.Fill;
            helpText.BorderStyle = BorderStyle.None;
            helpText.ReadOnly = true;
            helpText.TabStop = false;
            helpText.Margin = new Padding(0);
            helpText.AccessibleName = "Help text";
            helpText.Name = "helpText";
            helpText.TabIndex = 0;
            // 
            // weatherLink
            // 
            weatherLink.AutoSize = true;
            weatherLink.Margin = new Padding(0, 8, 0, 0);
            weatherLink.Text = "Weather data by Open-Meteo.com (CC BY 4.0)";
            weatherLink.Name = "weatherLink";
            weatherLink.TabIndex = 1;
            weatherLink.LinkClicked += weatherLink_LinkClicked;
            // 
            // versionLabel
            // 
            versionLabel.AutoSize = true;
            versionLabel.Anchor = AnchorStyles.Left;
            versionLabel.Margin = new Padding(0, 4, 0, 0);
            versionLabel.Tag = "muted";
            versionLabel.Text = "";
            versionLabel.Name = "versionLabel";
            versionLabel.TabIndex = 2;
            // 
            // HelpPage
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Size = new Size(940, 640);
            Controls.Add(rootLayout);
            Name = "HelpPage";
            rootLayout.ResumeLayout(false);
            rootLayout.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TableLayoutPanel rootLayout;
        private RichTextBox helpText;
        private LinkLabel weatherLink;
        private Label versionLabel;
    }
}
