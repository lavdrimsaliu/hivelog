using HiveLog.App.Controls;

namespace HiveLog.App.Dialogs
{
    partial class JournalForm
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
            titleLabel = new Label();
            warningLabel = new Label();
            sectionButtons = new FlowLayoutPanel();
            inspectionsButton = new RadioButton();
            harvestsButton = new RadioButton();
            treatmentsButton = new RadioButton();
            recordGrid = new RecordGrid();
            toolbar = new FlowLayoutPanel();
            addButton = new Button();
            editButton = new Button();
            deleteButton = new Button();
            closeButton = new Button();
            rootLayout.SuspendLayout();
            sectionButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)recordGrid).BeginInit();
            toolbar.SuspendLayout();
            SuspendLayout();
            // 
            // rootLayout
            // 
            rootLayout.ColumnCount = 1;
            rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rootLayout.Controls.Add(titleLabel, 0, 0);
            rootLayout.Controls.Add(warningLabel, 0, 1);
            rootLayout.Controls.Add(sectionButtons, 0, 2);
            rootLayout.Controls.Add(recordGrid, 0, 3);
            rootLayout.Controls.Add(toolbar, 0, 4);
            rootLayout.RowCount = 5;
            rootLayout.RowStyles.Add(new RowStyle());
            rootLayout.RowStyles.Add(new RowStyle());
            rootLayout.RowStyles.Add(new RowStyle());
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            rootLayout.RowStyles.Add(new RowStyle());
            rootLayout.Dock = DockStyle.Fill;
            rootLayout.Padding = new Padding(20, 16, 20, 8);
            rootLayout.Size = new Size(860, 560);
            rootLayout.Name = "rootLayout";
            rootLayout.TabIndex = 0;
            // 
            // titleLabel
            // 
            titleLabel.AutoSize = true;
            titleLabel.Anchor = AnchorStyles.Left;
            titleLabel.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            titleLabel.Margin = new Padding(0, 0, 0, 2);
            titleLabel.Text = "";
            titleLabel.Name = "titleLabel";
            titleLabel.TabIndex = 0;
            // 
            // warningLabel
            // 
            warningLabel.AutoSize = true;
            warningLabel.Margin = new Padding(0, 0, 0, 12);
            warningLabel.Tag = "muted";
            warningLabel.Name = "warningLabel";
            warningLabel.TabIndex = 1;
            // 
            // sectionButtons
            // 
            sectionButtons.Controls.Add(inspectionsButton);
            sectionButtons.Controls.Add(harvestsButton);
            sectionButtons.Controls.Add(treatmentsButton);
            sectionButtons.AutoSize = true;
            sectionButtons.Dock = DockStyle.Fill;
            sectionButtons.Margin = new Padding(0, 0, 0, 10);
            sectionButtons.Name = "sectionButtons";
            sectionButtons.TabIndex = 2;
            // 
            // inspectionsButton
            // 
            inspectionsButton.Appearance = Appearance.Button;
            inspectionsButton.Size = new Size(120, 34);
            inspectionsButton.Margin = new Padding(0, 0, 4, 0);
            inspectionsButton.Text = "Inspections";
            inspectionsButton.TextAlign = ContentAlignment.MiddleCenter;
            inspectionsButton.Name = "inspectionsButton";
            inspectionsButton.TabIndex = 0;
            inspectionsButton.CheckedChanged += sectionButton_CheckedChanged;
            // 
            // harvestsButton
            // 
            harvestsButton.Appearance = Appearance.Button;
            harvestsButton.Size = new Size(120, 34);
            harvestsButton.Margin = new Padding(0, 0, 4, 0);
            harvestsButton.Text = "Harvests";
            harvestsButton.TextAlign = ContentAlignment.MiddleCenter;
            harvestsButton.Name = "harvestsButton";
            harvestsButton.TabIndex = 1;
            harvestsButton.CheckedChanged += sectionButton_CheckedChanged;
            // 
            // treatmentsButton
            // 
            treatmentsButton.Appearance = Appearance.Button;
            treatmentsButton.Size = new Size(120, 34);
            treatmentsButton.Margin = new Padding(0, 0, 4, 0);
            treatmentsButton.Text = "Treatments";
            treatmentsButton.TextAlign = ContentAlignment.MiddleCenter;
            treatmentsButton.Name = "treatmentsButton";
            treatmentsButton.TabIndex = 2;
            treatmentsButton.CheckedChanged += sectionButton_CheckedChanged;
            // 
            // recordGrid
            // 
            recordGrid.Dock = DockStyle.Fill;
            recordGrid.Margin = new Padding(0, 0, 0, 0);
            recordGrid.EmptyText = "No records yet. Press Add to create the first one.";
            recordGrid.Name = "recordGrid";
            recordGrid.TabIndex = 3;
            recordGrid.RowActivated += editButton_Click;
            // 
            // toolbar
            // 
            toolbar.Controls.Add(addButton);
            toolbar.Controls.Add(editButton);
            toolbar.Controls.Add(deleteButton);
            toolbar.Controls.Add(closeButton);
            toolbar.AutoSize = true;
            toolbar.Dock = DockStyle.Fill;
            toolbar.Margin = new Padding(0, 0, 0, 10);
            toolbar.Padding = new Padding(0, 12, 0, 0);
            toolbar.Name = "toolbar";
            toolbar.TabIndex = 4;
            // 
            // addButton
            // 
            addButton.Size = new Size(96, 34);
            addButton.Margin = new Padding(0, 0, 8, 0);
            addButton.Tag = "primary";
            addButton.Text = "Add";
            addButton.Name = "addButton";
            addButton.TabIndex = 0;
            addButton.Click += addButton_Click;
            // 
            // editButton
            // 
            editButton.Size = new Size(96, 34);
            editButton.Margin = new Padding(0, 0, 8, 0);
            editButton.Text = "Edit";
            editButton.Name = "editButton";
            editButton.TabIndex = 1;
            editButton.Click += editButton_Click;
            // 
            // deleteButton
            // 
            deleteButton.Size = new Size(96, 34);
            deleteButton.Margin = new Padding(0, 0, 8, 0);
            deleteButton.Text = "Delete";
            deleteButton.Name = "deleteButton";
            deleteButton.TabIndex = 2;
            deleteButton.Click += deleteButton_Click;
            // 
            // closeButton
            // 
            closeButton.Size = new Size(96, 34);
            closeButton.Margin = new Padding(0, 0, 8, 0);
            closeButton.Text = "Close";
            closeButton.Name = "closeButton";
            closeButton.TabIndex = 3;
            closeButton.Click += closeButton_Click;
            // 
            // JournalForm
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(860, 560);
            MinimumSize = new Size(720, 460);
            ShowIcon = false;
            ShowInTaskbar = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Controls.Add(rootLayout);
            Name = "JournalForm";
            Load += JournalForm_Load;
            rootLayout.ResumeLayout(false);
            rootLayout.PerformLayout();
            sectionButtons.ResumeLayout(false);
            sectionButtons.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)recordGrid).EndInit();
            toolbar.ResumeLayout(false);
            toolbar.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TableLayoutPanel rootLayout;
        private Label titleLabel;
        private Label warningLabel;
        private FlowLayoutPanel sectionButtons;
        private RadioButton inspectionsButton;
        private RadioButton harvestsButton;
        private RadioButton treatmentsButton;
        private RecordGrid recordGrid;
        private FlowLayoutPanel toolbar;
        private Button addButton;
        private Button editButton;
        private Button deleteButton;
        private Button closeButton;
    }
}
