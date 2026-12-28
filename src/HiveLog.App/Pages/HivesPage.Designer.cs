using HiveLog.App.Controls;

namespace HiveLog.App.Pages
{
    partial class HivesPage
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
            components = new System.ComponentModel.Container();
            rootLayout = new TableLayoutPanel();
            filterLayout = new TableLayoutPanel();
            searchLabel = new Label();
            apiaryLabel = new Label();
            statusFilterLabel = new Label();
            searchInput = new TextBox();
            apiaryInput = new ComboBox();
            statusInput = new ComboBox();
            attentionInput = new CheckBox();
            clearButton = new Button();
            toolbar = new FlowLayoutPanel();
            journalButton = new Button();
            addButton = new Button();
            editButton = new Button();
            deleteButton = new Button();
            hiveGrid = new RecordGrid();
            searchTimer = new System.Windows.Forms.Timer(components);
            rootLayout.SuspendLayout();
            filterLayout.SuspendLayout();
            toolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)hiveGrid).BeginInit();
            SuspendLayout();
            // 
            // rootLayout
            // 
            rootLayout.ColumnCount = 1;
            rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rootLayout.Controls.Add(filterLayout, 0, 0);
            rootLayout.Controls.Add(toolbar, 0, 1);
            rootLayout.Controls.Add(hiveGrid, 0, 2);
            rootLayout.RowCount = 3;
            rootLayout.RowStyles.Add(new RowStyle());
            rootLayout.RowStyles.Add(new RowStyle());
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            rootLayout.Dock = DockStyle.Fill;
            rootLayout.Margin = new Padding(0);
            rootLayout.Size = new Size(940, 640);
            rootLayout.Name = "rootLayout";
            rootLayout.TabIndex = 0;
            // 
            // filterLayout
            // 
            filterLayout.ColumnCount = 5;
            filterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
            filterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22F));
            filterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16F));
            filterLayout.ColumnStyles.Add(new ColumnStyle());
            filterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28F));
            filterLayout.Controls.Add(searchLabel, 0, 0);
            filterLayout.Controls.Add(apiaryLabel, 1, 0);
            filterLayout.Controls.Add(statusFilterLabel, 2, 0);
            filterLayout.Controls.Add(searchInput, 0, 1);
            filterLayout.Controls.Add(apiaryInput, 1, 1);
            filterLayout.Controls.Add(statusInput, 2, 1);
            filterLayout.Controls.Add(attentionInput, 3, 1);
            filterLayout.Controls.Add(clearButton, 4, 1);
            filterLayout.RowCount = 2;
            filterLayout.RowStyles.Add(new RowStyle());
            filterLayout.RowStyles.Add(new RowStyle());
            filterLayout.Dock = DockStyle.Fill;
            filterLayout.AutoSize = true;
            filterLayout.Margin = new Padding(0, 0, 0, 12);
            filterLayout.Size = new Size(940, 640);
            filterLayout.Name = "filterLayout";
            filterLayout.TabIndex = 0;
            // 
            // searchLabel
            // 
            searchLabel.AutoSize = true;
            searchLabel.Anchor = AnchorStyles.Left;
            searchLabel.Margin = new Padding(0);
            searchLabel.Tag = "muted";
            searchLabel.Text = "Search";
            searchLabel.Name = "searchLabel";
            searchLabel.TabIndex = 0;
            // 
            // apiaryLabel
            // 
            apiaryLabel.AutoSize = true;
            apiaryLabel.Anchor = AnchorStyles.Left;
            apiaryLabel.Margin = new Padding(0);
            apiaryLabel.Tag = "muted";
            apiaryLabel.Text = "Apiary";
            apiaryLabel.Name = "apiaryLabel";
            apiaryLabel.TabIndex = 1;
            // 
            // statusFilterLabel
            // 
            statusFilterLabel.AutoSize = true;
            statusFilterLabel.Anchor = AnchorStyles.Left;
            statusFilterLabel.Margin = new Padding(0);
            statusFilterLabel.Tag = "muted";
            statusFilterLabel.Text = "Status";
            statusFilterLabel.Name = "statusFilterLabel";
            statusFilterLabel.TabIndex = 2;
            // 
            // searchInput
            // 
            searchInput.Dock = DockStyle.Fill;
            searchInput.Margin = new Padding(0, 2, 12, 0);
            searchInput.PlaceholderText = "Code, apiary, type or notes";
            searchInput.Name = "searchInput";
            searchInput.TabIndex = 3;
            searchInput.TextChanged += searchInput_TextChanged;
            // 
            // apiaryInput
            // 
            apiaryInput.DropDownStyle = ComboBoxStyle.DropDownList;
            apiaryInput.FlatStyle = FlatStyle.Flat;
            apiaryInput.Dock = DockStyle.Fill;
            apiaryInput.Margin = new Padding(0, 2, 12, 0);
            apiaryInput.Name = "apiaryInput";
            apiaryInput.TabIndex = 4;
            apiaryInput.SelectedIndexChanged += filter_Changed;
            // 
            // statusInput
            // 
            statusInput.DropDownStyle = ComboBoxStyle.DropDownList;
            statusInput.FlatStyle = FlatStyle.Flat;
            statusInput.Dock = DockStyle.Fill;
            statusInput.Margin = new Padding(0, 2, 12, 0);
            statusInput.Name = "statusInput";
            statusInput.TabIndex = 5;
            statusInput.SelectedIndexChanged += filter_Changed;
            // 
            // attentionInput
            // 
            attentionInput.AutoSize = true;
            attentionInput.Anchor = AnchorStyles.Left;
            attentionInput.Margin = new Padding(0, 2, 12, 0);
            attentionInput.Text = "Only hives that need attention";
            attentionInput.Name = "attentionInput";
            attentionInput.TabIndex = 6;
            attentionInput.CheckedChanged += filter_Changed;
            // 
            // clearButton
            // 
            clearButton.Size = new Size(132, 34);
            clearButton.Margin = new Padding(0, 0, 8, 0);
            clearButton.Anchor = AnchorStyles.Right;
            clearButton.Text = "Clear filters";
            clearButton.Name = "clearButton";
            clearButton.TabIndex = 7;
            clearButton.Click += clearButton_Click;
            // 
            // toolbar
            // 
            toolbar.Controls.Add(journalButton);
            toolbar.Controls.Add(addButton);
            toolbar.Controls.Add(editButton);
            toolbar.Controls.Add(deleteButton);
            toolbar.AutoSize = true;
            toolbar.Dock = DockStyle.Fill;
            toolbar.Margin = new Padding(0, 0, 0, 10);
            toolbar.Name = "toolbar";
            toolbar.TabIndex = 1;
            // 
            // journalButton
            // 
            journalButton.Size = new Size(120, 34);
            journalButton.Margin = new Padding(0, 0, 8, 0);
            journalButton.Tag = "primary";
            journalButton.Text = "Open journal";
            journalButton.Name = "journalButton";
            journalButton.TabIndex = 0;
            journalButton.Click += journalButton_Click;
            // 
            // addButton
            // 
            addButton.Size = new Size(96, 34);
            addButton.Margin = new Padding(0, 0, 8, 0);
            addButton.Text = "Add";
            addButton.Name = "addButton";
            addButton.TabIndex = 1;
            addButton.Click += addButton_Click;
            // 
            // editButton
            // 
            editButton.Size = new Size(96, 34);
            editButton.Margin = new Padding(0, 0, 8, 0);
            editButton.Text = "Edit";
            editButton.Name = "editButton";
            editButton.TabIndex = 2;
            editButton.Click += editButton_Click;
            // 
            // deleteButton
            // 
            deleteButton.Size = new Size(96, 34);
            deleteButton.Margin = new Padding(0, 0, 8, 0);
            deleteButton.Text = "Delete";
            deleteButton.Name = "deleteButton";
            deleteButton.TabIndex = 3;
            deleteButton.Click += deleteButton_Click;
            // 
            // hiveGrid
            // 
            hiveGrid.Dock = DockStyle.Fill;
            hiveGrid.Margin = new Padding(0, 0, 0, 0);
            hiveGrid.EmptyText = "No hives found.";
            hiveGrid.Name = "hiveGrid";
            hiveGrid.TabIndex = 2;
            hiveGrid.RowActivated += journalButton_Click;
            // 
            // searchTimer
            // 
            searchTimer.Interval = 250;
            searchTimer.Tick += searchTimer_Tick;
            // 
            // HivesPage
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Size = new Size(940, 640);
            Controls.Add(rootLayout);
            Name = "HivesPage";
            rootLayout.ResumeLayout(false);
            rootLayout.PerformLayout();
            filterLayout.ResumeLayout(false);
            filterLayout.PerformLayout();
            toolbar.ResumeLayout(false);
            toolbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)hiveGrid).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TableLayoutPanel rootLayout;
        private TableLayoutPanel filterLayout;
        private Label searchLabel;
        private Label apiaryLabel;
        private Label statusFilterLabel;
        private TextBox searchInput;
        private ComboBox apiaryInput;
        private ComboBox statusInput;
        private CheckBox attentionInput;
        private Button clearButton;
        private FlowLayoutPanel toolbar;
        private Button journalButton;
        private Button addButton;
        private Button editButton;
        private Button deleteButton;
        private RecordGrid hiveGrid;
        private System.Windows.Forms.Timer searchTimer;
    }
}
