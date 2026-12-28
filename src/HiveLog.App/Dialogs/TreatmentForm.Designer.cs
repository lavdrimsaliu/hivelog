namespace HiveLog.App.Dialogs
{
    partial class TreatmentForm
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
            dateLabel = new Label();
            dateInput = new DateTimePicker();
            productLabel = new Label();
            productInput = new ComboBox();
            withdrawalLabel = new Label();
            withdrawalInput = new NumericUpDown();
            notesLabel = new Label();
            notesInput = new TextBox();
            fieldsLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)withdrawalInput).BeginInit();
            SuspendLayout();
            // 
            // fieldsLayout
            // 
            fieldsLayout.ColumnCount = 2;
            fieldsLayout.ColumnStyles.Add(new ColumnStyle());
            fieldsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            fieldsLayout.Controls.Add(dateLabel, 0, 0);
            fieldsLayout.Controls.Add(dateInput, 1, 0);
            fieldsLayout.Controls.Add(productLabel, 0, 1);
            fieldsLayout.Controls.Add(productInput, 1, 1);
            fieldsLayout.Controls.Add(withdrawalLabel, 0, 2);
            fieldsLayout.Controls.Add(withdrawalInput, 1, 2);
            fieldsLayout.Controls.Add(notesLabel, 0, 3);
            fieldsLayout.Controls.Add(notesInput, 1, 3);
            fieldsLayout.RowCount = 4;
            fieldsLayout.RowStyles.Add(new RowStyle());
            fieldsLayout.RowStyles.Add(new RowStyle());
            fieldsLayout.RowStyles.Add(new RowStyle());
            fieldsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            fieldsLayout.Dock = DockStyle.Fill;
            fieldsLayout.Padding = new Padding(20, 18, 4, 4);
            fieldsLayout.Size = new Size(480, 330);
            fieldsLayout.Name = "fieldsLayout";
            fieldsLayout.TabIndex = 0;
            // 
            // dateLabel
            // 
            dateLabel.AutoSize = true;
            dateLabel.Anchor = AnchorStyles.Left;
            dateLabel.Margin = new Padding(0, 0, 14, 0);
            dateLabel.Text = "Date";
            dateLabel.Name = "dateLabel";
            dateLabel.TabIndex = 0;
            // 
            // dateInput
            // 
            dateInput.Format = DateTimePickerFormat.Custom;
            dateInput.CustomFormat = "dd.MM.yyyy";
            dateInput.Width = 150;
            dateInput.Margin = new Padding(0, 4, 28, 4);
            dateInput.Name = "dateInput";
            dateInput.TabIndex = 1;
            // 
            // productLabel
            // 
            productLabel.AutoSize = true;
            productLabel.Anchor = AnchorStyles.Left;
            productLabel.Margin = new Padding(0, 0, 14, 0);
            productLabel.Text = "Product";
            productLabel.Name = "productLabel";
            productLabel.TabIndex = 2;
            // 
            // productInput
            // 
            productInput.Dock = DockStyle.Fill;
            productInput.FlatStyle = FlatStyle.Flat;
            productInput.MaxLength = 60;
            productInput.Margin = new Padding(0, 4, 28, 4);
            productInput.Name = "productInput";
            productInput.TabIndex = 3;
            productInput.SelectedIndexChanged += productInput_SelectedIndexChanged;
            // 
            // withdrawalLabel
            // 
            withdrawalLabel.AutoSize = true;
            withdrawalLabel.Anchor = AnchorStyles.Left;
            withdrawalLabel.Margin = new Padding(0, 0, 14, 0);
            withdrawalLabel.Text = "Waiting time (days)";
            withdrawalLabel.Name = "withdrawalLabel";
            withdrawalLabel.TabIndex = 4;
            // 
            // withdrawalInput
            // 
            withdrawalInput.Width = 110;
            withdrawalInput.Minimum = 0;
            withdrawalInput.Maximum = 365;
            withdrawalInput.Margin = new Padding(0, 4, 28, 4);
            withdrawalInput.Name = "withdrawalInput";
            withdrawalInput.TabIndex = 5;
            // 
            // notesLabel
            // 
            notesLabel.AutoSize = true;
            notesLabel.Anchor = AnchorStyles.Left;
            notesLabel.Margin = new Padding(0, 0, 14, 0);
            notesLabel.Text = "Notes";
            notesLabel.Name = "notesLabel";
            notesLabel.TabIndex = 6;
            // 
            // notesInput
            // 
            notesInput.Dock = DockStyle.Fill;
            notesInput.Margin = new Padding(0, 4, 28, 4);
            notesInput.MaxLength = 500;
            notesInput.Multiline = true;
            notesInput.ScrollBars = ScrollBars.Vertical;
            notesInput.Name = "notesInput";
            notesInput.TabIndex = 7;
            // 
            // TreatmentForm
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(480, 330);
            Controls.Add(fieldsLayout);
            Name = "TreatmentForm";
            Controls.SetChildIndex(fieldsLayout, 0);
            fieldsLayout.ResumeLayout(false);
            fieldsLayout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)withdrawalInput).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TableLayoutPanel fieldsLayout;
        private Label dateLabel;
        private DateTimePicker dateInput;
        private Label productLabel;
        private ComboBox productInput;
        private Label withdrawalLabel;
        private NumericUpDown withdrawalInput;
        private Label notesLabel;
        private TextBox notesInput;
    }
}
