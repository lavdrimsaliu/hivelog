namespace HiveLog.App.Dialogs
{
    partial class HarvestForm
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
            honeyTypeLabel = new Label();
            honeyTypeInput = new ComboBox();
            kilogramsLabel = new Label();
            kilogramsInput = new TextBox();
            notesLabel = new Label();
            notesInput = new TextBox();
            fieldsLayout.SuspendLayout();
            SuspendLayout();
            // 
            // fieldsLayout
            // 
            fieldsLayout.ColumnCount = 2;
            fieldsLayout.ColumnStyles.Add(new ColumnStyle());
            fieldsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            fieldsLayout.Controls.Add(dateLabel, 0, 0);
            fieldsLayout.Controls.Add(dateInput, 1, 0);
            fieldsLayout.Controls.Add(honeyTypeLabel, 0, 1);
            fieldsLayout.Controls.Add(honeyTypeInput, 1, 1);
            fieldsLayout.Controls.Add(kilogramsLabel, 0, 2);
            fieldsLayout.Controls.Add(kilogramsInput, 1, 2);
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
            // honeyTypeLabel
            // 
            honeyTypeLabel.AutoSize = true;
            honeyTypeLabel.Anchor = AnchorStyles.Left;
            honeyTypeLabel.Margin = new Padding(0, 0, 14, 0);
            honeyTypeLabel.Text = "Honey type";
            honeyTypeLabel.Name = "honeyTypeLabel";
            honeyTypeLabel.TabIndex = 2;
            // 
            // honeyTypeInput
            // 
            honeyTypeInput.DropDownStyle = ComboBoxStyle.DropDownList;
            honeyTypeInput.FlatStyle = FlatStyle.Flat;
            honeyTypeInput.Dock = DockStyle.Fill;
            honeyTypeInput.Margin = new Padding(0, 4, 28, 4);
            honeyTypeInput.Name = "honeyTypeInput";
            honeyTypeInput.TabIndex = 3;
            // 
            // kilogramsLabel
            // 
            kilogramsLabel.AutoSize = true;
            kilogramsLabel.Anchor = AnchorStyles.Left;
            kilogramsLabel.Margin = new Padding(0, 0, 14, 0);
            kilogramsLabel.Text = "Weight in kg";
            kilogramsLabel.Name = "kilogramsLabel";
            kilogramsLabel.TabIndex = 4;
            // 
            // kilogramsInput
            // 
            kilogramsInput.Dock = DockStyle.Fill;
            kilogramsInput.Margin = new Padding(0, 4, 28, 4);
            kilogramsInput.Name = "kilogramsInput";
            kilogramsInput.TabIndex = 5;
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
            // HarvestForm
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(480, 330);
            Controls.Add(fieldsLayout);
            Name = "HarvestForm";
            Controls.SetChildIndex(fieldsLayout, 0);
            fieldsLayout.ResumeLayout(false);
            fieldsLayout.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TableLayoutPanel fieldsLayout;
        private Label dateLabel;
        private DateTimePicker dateInput;
        private Label honeyTypeLabel;
        private ComboBox honeyTypeInput;
        private Label kilogramsLabel;
        private TextBox kilogramsInput;
        private Label notesLabel;
        private TextBox notesInput;
    }
}
