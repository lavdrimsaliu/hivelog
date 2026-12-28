namespace HiveLog.App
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
            rootLayout = new TableLayoutPanel();
            navigationPanel = new TableLayoutPanel();
            logoLabel = new Label();
            navigationButtons = new FlowLayoutPanel();
            dashboardButton = new RadioButton();
            apiariesButton = new RadioButton();
            hivesButton = new RadioButton();
            reportsButton = new RadioButton();
            dataButton = new RadioButton();
            helpButton = new RadioButton();
            themeButton = new Button();
            contentLayout = new TableLayoutPanel();
            titleLabel = new Label();
            pagePanel = new Panel();
            statusLabel = new Label();
            rootLayout.SuspendLayout();
            navigationPanel.SuspendLayout();
            navigationButtons.SuspendLayout();
            contentLayout.SuspendLayout();
            SuspendLayout();
            // 
            // rootLayout
            // 
            rootLayout.ColumnCount = 2;
            rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 220F));
            rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rootLayout.Controls.Add(navigationPanel, 0, 0);
            rootLayout.Controls.Add(contentLayout, 1, 0);
            rootLayout.RowCount = 1;
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            rootLayout.Dock = DockStyle.Fill;
            rootLayout.Margin = new Padding(0);
            rootLayout.Size = new Size(1240, 780);
            rootLayout.Name = "rootLayout";
            rootLayout.TabIndex = 0;
            // 
            // navigationPanel
            // 
            navigationPanel.ColumnCount = 1;
            navigationPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            navigationPanel.Controls.Add(logoLabel, 0, 0);
            navigationPanel.Controls.Add(navigationButtons, 0, 1);
            navigationPanel.Controls.Add(themeButton, 0, 2);
            navigationPanel.RowCount = 3;
            navigationPanel.RowStyles.Add(new RowStyle());
            navigationPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            navigationPanel.RowStyles.Add(new RowStyle());
            navigationPanel.Dock = DockStyle.Fill;
            navigationPanel.Padding = new Padding(12);
            navigationPanel.Margin = new Padding(0);
            navigationPanel.Tag = "navigation";
            navigationPanel.Size = new Size(1240, 780);
            navigationPanel.Name = "navigationPanel";
            navigationPanel.TabIndex = 0;
            // 
            // logoLabel
            // 
            logoLabel.AutoSize = true;
            logoLabel.Anchor = AnchorStyles.Left;
            logoLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            logoLabel.Margin = new Padding(8, 8, 0, 18);
            logoLabel.Tag = "navigation";
            logoLabel.Text = "HiveLog";
            logoLabel.Name = "logoLabel";
            logoLabel.TabIndex = 0;
            // 
            // navigationButtons
            // 
            navigationButtons.Controls.Add(dashboardButton);
            navigationButtons.Controls.Add(apiariesButton);
            navigationButtons.Controls.Add(hivesButton);
            navigationButtons.Controls.Add(reportsButton);
            navigationButtons.Controls.Add(dataButton);
            navigationButtons.Controls.Add(helpButton);
            navigationButtons.Dock = DockStyle.Fill;
            navigationButtons.FlowDirection = FlowDirection.TopDown;
            navigationButtons.WrapContents = false;
            navigationButtons.Tag = "navigation";
            navigationButtons.Enabled = false;
            navigationButtons.Margin = new Padding(0);
            navigationButtons.Name = "navigationButtons";
            navigationButtons.TabIndex = 1;
            // 
            // dashboardButton
            // 
            dashboardButton.Appearance = Appearance.Button;
            dashboardButton.Size = new Size(196, 42);
            dashboardButton.Margin = new Padding(0, 0, 0, 4);
            dashboardButton.Padding = new Padding(12, 0, 0, 0);
            dashboardButton.Tag = "navigation";
            dashboardButton.Text = "Dashboard";
            dashboardButton.TextAlign = ContentAlignment.MiddleLeft;
            dashboardButton.Name = "dashboardButton";
            dashboardButton.TabIndex = 0;
            dashboardButton.CheckedChanged += navigationButton_CheckedChanged;
            // 
            // apiariesButton
            // 
            apiariesButton.Appearance = Appearance.Button;
            apiariesButton.Size = new Size(196, 42);
            apiariesButton.Margin = new Padding(0, 0, 0, 4);
            apiariesButton.Padding = new Padding(12, 0, 0, 0);
            apiariesButton.Tag = "navigation";
            apiariesButton.Text = "Apiaries";
            apiariesButton.TextAlign = ContentAlignment.MiddleLeft;
            apiariesButton.Name = "apiariesButton";
            apiariesButton.TabIndex = 1;
            apiariesButton.CheckedChanged += navigationButton_CheckedChanged;
            // 
            // hivesButton
            // 
            hivesButton.Appearance = Appearance.Button;
            hivesButton.Size = new Size(196, 42);
            hivesButton.Margin = new Padding(0, 0, 0, 4);
            hivesButton.Padding = new Padding(12, 0, 0, 0);
            hivesButton.Tag = "navigation";
            hivesButton.Text = "Hives";
            hivesButton.TextAlign = ContentAlignment.MiddleLeft;
            hivesButton.Name = "hivesButton";
            hivesButton.TabIndex = 2;
            hivesButton.CheckedChanged += navigationButton_CheckedChanged;
            // 
            // reportsButton
            // 
            reportsButton.Appearance = Appearance.Button;
            reportsButton.Size = new Size(196, 42);
            reportsButton.Margin = new Padding(0, 0, 0, 4);
            reportsButton.Padding = new Padding(12, 0, 0, 0);
            reportsButton.Tag = "navigation";
            reportsButton.Text = "Reports";
            reportsButton.TextAlign = ContentAlignment.MiddleLeft;
            reportsButton.Name = "reportsButton";
            reportsButton.TabIndex = 3;
            reportsButton.CheckedChanged += navigationButton_CheckedChanged;
            // 
            // dataButton
            // 
            dataButton.Appearance = Appearance.Button;
            dataButton.Size = new Size(196, 42);
            dataButton.Margin = new Padding(0, 0, 0, 4);
            dataButton.Padding = new Padding(12, 0, 0, 0);
            dataButton.Tag = "navigation";
            dataButton.Text = "Backup && data";
            dataButton.TextAlign = ContentAlignment.MiddleLeft;
            dataButton.Name = "dataButton";
            dataButton.TabIndex = 4;
            dataButton.CheckedChanged += navigationButton_CheckedChanged;
            // 
            // helpButton
            // 
            helpButton.Appearance = Appearance.Button;
            helpButton.Size = new Size(196, 42);
            helpButton.Margin = new Padding(0, 0, 0, 4);
            helpButton.Padding = new Padding(12, 0, 0, 0);
            helpButton.Tag = "navigation";
            helpButton.Text = "Help && about";
            helpButton.TextAlign = ContentAlignment.MiddleLeft;
            helpButton.Name = "helpButton";
            helpButton.TabIndex = 5;
            helpButton.CheckedChanged += navigationButton_CheckedChanged;
            // 
            // themeButton
            // 
            themeButton.Size = new Size(196, 38);
            themeButton.Margin = new Padding(0);
            themeButton.Tag = "navigation";
            themeButton.Text = "Dark theme";
            themeButton.TextAlign = ContentAlignment.MiddleLeft;
            themeButton.Padding = new Padding(8, 0, 0, 0);
            themeButton.Name = "themeButton";
            themeButton.TabIndex = 2;
            themeButton.Click += themeButton_Click;
            // 
            // contentLayout
            // 
            contentLayout.ColumnCount = 1;
            contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            contentLayout.Controls.Add(titleLabel, 0, 0);
            contentLayout.Controls.Add(pagePanel, 0, 1);
            contentLayout.Controls.Add(statusLabel, 0, 2);
            contentLayout.RowCount = 3;
            contentLayout.RowStyles.Add(new RowStyle());
            contentLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            contentLayout.RowStyles.Add(new RowStyle());
            contentLayout.Dock = DockStyle.Fill;
            contentLayout.Padding = new Padding(24, 16, 24, 10);
            contentLayout.Margin = new Padding(0);
            contentLayout.Size = new Size(1240, 780);
            contentLayout.Name = "contentLayout";
            contentLayout.TabIndex = 1;
            // 
            // titleLabel
            // 
            titleLabel.AutoSize = true;
            titleLabel.Anchor = AnchorStyles.Left;
            titleLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            titleLabel.Margin = new Padding(0, 0, 0, 12);
            titleLabel.UseMnemonic = false;
            titleLabel.Text = "";
            titleLabel.Name = "titleLabel";
            titleLabel.TabIndex = 0;
            // 
            // pagePanel
            // 
            pagePanel.Dock = DockStyle.Fill;
            pagePanel.Margin = new Padding(0);
            pagePanel.Name = "pagePanel";
            pagePanel.TabIndex = 1;
            // 
            // statusLabel
            // 
            statusLabel.AutoSize = true;
            statusLabel.Anchor = AnchorStyles.Left;
            statusLabel.Margin = new Padding(0, 8, 0, 0);
            statusLabel.Tag = "muted";
            statusLabel.Text = "Opening your data...";
            statusLabel.Name = "statusLabel";
            statusLabel.TabIndex = 2;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(1240, 780);
            MinimumSize = new Size(1080, 680);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "HiveLog";
            Controls.Add(rootLayout);
            Name = "MainForm";
            Load += MainForm_Load;
            FormClosing += MainForm_FormClosing;
            rootLayout.ResumeLayout(false);
            rootLayout.PerformLayout();
            navigationPanel.ResumeLayout(false);
            navigationPanel.PerformLayout();
            navigationButtons.ResumeLayout(false);
            navigationButtons.PerformLayout();
            contentLayout.ResumeLayout(false);
            contentLayout.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TableLayoutPanel rootLayout;
        private TableLayoutPanel navigationPanel;
        private Label logoLabel;
        private FlowLayoutPanel navigationButtons;
        private RadioButton dashboardButton;
        private RadioButton apiariesButton;
        private RadioButton hivesButton;
        private RadioButton reportsButton;
        private RadioButton dataButton;
        private RadioButton helpButton;
        private Button themeButton;
        private TableLayoutPanel contentLayout;
        private Label titleLabel;
        private Panel pagePanel;
        private Label statusLabel;
    }
}
