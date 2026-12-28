namespace HiveLog.App.Dialogs
{
    partial class HiveForm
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
            fieldsLayout = new TableLayoutPanel();
            codeLabel = new Label();
            codeInput = new TextBox();
            apiaryLabel = new Label();
            apiaryInput = new ComboBox();
            typeLabel = new Label();
            typeInput = new ComboBox();
            statusLabel = new Label();
            statusInput = new ComboBox();
            queenYearLabel = new Label();
            queenYearInput = new NumericUpDown();
            installedOnLabel = new Label();
            installedOnInput = new DateTimePicker();
            notesLabel = new Label();
            notesInput = new TextBox();
            fieldsLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)queenYearInput).BeginInit();
            SuspendLayout();
            // 
            // fieldsLayout
            // 
            fieldsLayout.ColumnCount = 2;
            fieldsLayout.ColumnStyles.Add(new ColumnStyle());
            fieldsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            fieldsLayout.Controls.Add(codeLabel, 0, 0);
            fieldsLayout.Controls.Add(codeInput, 1, 0);
            fieldsLayout.Controls.Add(apiaryLabel, 0, 1);
            fieldsLayout.Controls.Add(apiaryInput, 1, 1);
            fieldsLayout.Controls.Add(typeLabel, 0, 2);
            fieldsLayout.Controls.Add(typeInput, 1, 2);
            fieldsLayout.Controls.Add(statusLabel, 0, 3);
            fieldsLayout.Controls.Add(statusInput, 1, 3);
            fieldsLayout.Controls.Add(queenYearLabel, 0, 4);
            fieldsLayout.Controls.Add(queenYearInput, 1, 4);
            fieldsLayout.Controls.Add(installedOnLabel, 0, 5);
            fieldsLayout.Controls.Add(installedOnInput, 1, 5);
            fieldsLayout.Controls.Add(notesLabel, 0, 6);
            fieldsLayout.Controls.Add(notesInput, 1, 6);
            fieldsLayout.RowCount = 7;
            fieldsLayout.RowStyles.Add(new RowStyle());
            fieldsLayout.RowStyles.Add(new RowStyle());
            fieldsLayout.RowStyles.Add(new RowStyle());
            fieldsLayout.RowStyles.Add(new RowStyle());
            fieldsLayout.RowStyles.Add(new RowStyle());
            fieldsLayout.RowStyles.Add(new RowStyle());
            fieldsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            fieldsLayout.Dock = DockStyle.Fill;
            fieldsLayout.Padding = new Padding(20, 18, 4, 4);
            fieldsLayout.Size = new Size(480, 430);
            fieldsLayout.Name = "fieldsLayout";
            fieldsLayout.TabIndex = 0;
            // 
            // codeLabel
            // 
            codeLabel.AutoSize = true;
            codeLabel.Anchor = AnchorStyles.Left;
            codeLabel.Margin = new Padding(0, 0, 14, 0);
            codeLabel.Text = "Code";
            codeLabel.Name = "codeLabel";
            codeLabel.TabIndex = 0;
            // 
            // codeInput
            // 
            codeInput.Dock = DockStyle.Fill;
            codeInput.Margin = new Padding(0, 4, 28, 4);
            codeInput.MaxLength = 12;
            codeInput.Name = "codeInput";
            codeInput.TabIndex = 1;
            // 
            // apiaryLabel
            // 
            apiaryLabel.AutoSize = true;
            apiaryLabel.Anchor = AnchorStyles.Left;
            apiaryLabel.Margin = new Padding(0, 0, 14, 0);
            apiaryLabel.Text = "Apiary";
            apiaryLabel.Name = "apiaryLabel";
            apiaryLabel.TabIndex = 2;
            // 
            // apiaryInput
            // 
            apiaryInput.DropDownStyle = ComboBoxStyle.DropDownList;
            apiaryInput.FlatStyle = FlatStyle.Flat;
            apiaryInput.Dock = DockStyle.Fill;
            apiaryInput.Margin = new Padding(0, 4, 28, 4);
            apiaryInput.Name = "apiaryInput";
            apiaryInput.TabIndex = 3;
            // 
            // typeLabel
            // 
            typeLabel.AutoSize = true;
            typeLabel.Anchor = AnchorStyles.Left;
            typeLabel.Margin = new Padding(0, 0, 14, 0);
            typeLabel.Text = "Hive type";
            typeLabel.Name = "typeLabel";
            typeLabel.TabIndex = 4;
            // 
            // typeInput
            // 
            typeInput.DropDownStyle = ComboBoxStyle.DropDownList;
            typeInput.FlatStyle = FlatStyle.Flat;
            typeInput.Dock = DockStyle.Fill;
            typeInput.Margin = new Padding(0, 4, 28, 4);
            typeInput.Name = "typeInput";
            typeInput.TabIndex = 5;
            // 
            // statusLabel
            // 
            statusLabel.AutoSize = true;
            statusLabel.Anchor = AnchorStyles.Left;
            statusLabel.Margin = new Padding(0, 0, 14, 0);
            statusLabel.Text = "Status";
            statusLabel.Name = "statusLabel";
            statusLabel.TabIndex = 6;
            // 
            // statusInput
            // 
            statusInput.DropDownStyle = ComboBoxStyle.DropDownList;
            statusInput.FlatStyle = FlatStyle.Flat;
            statusInput.Dock = DockStyle.Fill;
            statusInput.Margin = new Padding(0, 4, 28, 4);
            statusInput.Name = "statusInput";
            statusInput.TabIndex = 7;
            // 
            // queenYearLabel
            // 
            queenYearLabel.AutoSize = true;
            queenYearLabel.Anchor = AnchorStyles.Left;
            queenYearLabel.Margin = new Padding(0, 0, 14, 0);
            queenYearLabel.Text = "Queen year";
            queenYearLabel.Name = "queenYearLabel";
            queenYearLabel.TabIndex = 8;
            // 
            // queenYearInput
            // 
            queenYearInput.Width = 110;
            queenYearInput.Minimum = 1900;
            queenYearInput.Maximum = 2100;
            queenYearInput.Margin = new Padding(0, 4, 28, 4);
            queenYearInput.Name = "queenYearInput";
            queenYearInput.TabIndex = 9;
            // 
            // installedOnLabel
            // 
            installedOnLabel.AutoSize = true;
            installedOnLabel.Anchor = AnchorStyles.Left;
            installedOnLabel.Margin = new Padding(0, 0, 14, 0);
            installedOnLabel.Text = "Installed on";
            installedOnLabel.Name = "installedOnLabel";
            installedOnLabel.TabIndex = 10;
            // 
            // installedOnInput
            // 
            installedOnInput.Format = DateTimePickerFormat.Custom;
            installedOnInput.CustomFormat = "dd.MM.yyyy";
            installedOnInput.Width = 150;
            installedOnInput.Margin = new Padding(0, 4, 28, 4);
            installedOnInput.Name = "installedOnInput";
            installedOnInput.TabIndex = 11;
            // 
            // notesLabel
            // 
            notesLabel.AutoSize = true;
            notesLabel.Anchor = AnchorStyles.Left;
            notesLabel.Margin = new Padding(0, 0, 14, 0);
            notesLabel.Text = "Notes";
            notesLabel.Name = "notesLabel";
            notesLabel.TabIndex = 12;
            // 
            // notesInput
            // 
            notesInput.Dock = DockStyle.Fill;
            notesInput.Margin = new Padding(0, 4, 28, 4);
            notesInput.MaxLength = 500;
            notesInput.Multiline = true;
            notesInput.ScrollBars = ScrollBars.Vertical;
            notesInput.Name = "notesInput";
            notesInput.TabIndex = 13;
            // 
            // HiveForm
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(480, 430);
            Controls.Add(fieldsLayout);
            Name = "HiveForm";
            Controls.SetChildIndex(fieldsLayout, 0);
            fieldsLayout.ResumeLayout(false);
            fieldsLayout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)queenYearInput).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TableLayoutPanel fieldsLayout;
        private Label codeLabel;
        private TextBox codeInput;
        private Label apiaryLabel;
        private ComboBox apiaryInput;
        private Label typeLabel;
        private ComboBox typeInput;
        private Label statusLabel;
        private ComboBox statusInput;
        private Label queenYearLabel;
        private NumericUpDown queenYearInput;
        private Label installedOnLabel;
        private DateTimePicker installedOnInput;
        private Label notesLabel;
        private TextBox notesInput;
    }
}
