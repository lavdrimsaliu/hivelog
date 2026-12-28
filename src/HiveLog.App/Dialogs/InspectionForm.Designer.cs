namespace HiveLog.App.Dialogs
{
    partial class InspectionForm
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
            framesLabel = new Label();
            framesInput = new NumericUpDown();
            queenSeenInput = new CheckBox();
            miteTestInput = new CheckBox();
            mitesLabel = new Label();
            mitesInput = new NumericUpDown();
            notesLabel = new Label();
            notesInput = new TextBox();
            fieldsLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)framesInput).BeginInit();
            ((System.ComponentModel.ISupportInitialize)mitesInput).BeginInit();
            SuspendLayout();
            // 
            // fieldsLayout
            // 
            fieldsLayout.ColumnCount = 2;
            fieldsLayout.ColumnStyles.Add(new ColumnStyle());
            fieldsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            fieldsLayout.Controls.Add(dateLabel, 0, 0);
            fieldsLayout.Controls.Add(dateInput, 1, 0);
            fieldsLayout.Controls.Add(framesLabel, 0, 1);
            fieldsLayout.Controls.Add(framesInput, 1, 1);
            fieldsLayout.Controls.Add(queenSeenInput, 1, 2);
            fieldsLayout.Controls.Add(miteTestInput, 1, 3);
            fieldsLayout.Controls.Add(mitesLabel, 0, 4);
            fieldsLayout.Controls.Add(mitesInput, 1, 4);
            fieldsLayout.Controls.Add(notesLabel, 0, 5);
            fieldsLayout.Controls.Add(notesInput, 1, 5);
            fieldsLayout.RowCount = 6;
            fieldsLayout.RowStyles.Add(new RowStyle());
            fieldsLayout.RowStyles.Add(new RowStyle());
            fieldsLayout.RowStyles.Add(new RowStyle());
            fieldsLayout.RowStyles.Add(new RowStyle());
            fieldsLayout.RowStyles.Add(new RowStyle());
            fieldsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            fieldsLayout.Dock = DockStyle.Fill;
            fieldsLayout.Padding = new Padding(20, 18, 4, 4);
            fieldsLayout.Size = new Size(480, 400);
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
            // framesLabel
            // 
            framesLabel.AutoSize = true;
            framesLabel.Anchor = AnchorStyles.Left;
            framesLabel.Margin = new Padding(0, 0, 14, 0);
            framesLabel.Text = "Frames of bees";
            framesLabel.Name = "framesLabel";
            framesLabel.TabIndex = 2;
            // 
            // framesInput
            // 
            framesInput.Width = 110;
            framesInput.Minimum = 0;
            framesInput.Maximum = 40;
            framesInput.Margin = new Padding(0, 4, 28, 4);
            framesInput.Name = "framesInput";
            framesInput.TabIndex = 3;
            // 
            // queenSeenInput
            // 
            queenSeenInput.AutoSize = true;
            queenSeenInput.Margin = new Padding(0, 6, 0, 6);
            queenSeenInput.Text = "Queen seen";
            queenSeenInput.Name = "queenSeenInput";
            queenSeenInput.TabIndex = 4;
            // 
            // miteTestInput
            // 
            miteTestInput.AutoSize = true;
            miteTestInput.Margin = new Padding(0, 6, 0, 2);
            miteTestInput.Text = "Mite test made (300 bees washed)";
            miteTestInput.Name = "miteTestInput";
            miteTestInput.TabIndex = 5;
            miteTestInput.CheckedChanged += miteTestInput_CheckedChanged;
            // 
            // mitesLabel
            // 
            mitesLabel.AutoSize = true;
            mitesLabel.Anchor = AnchorStyles.Left;
            mitesLabel.Margin = new Padding(0, 0, 14, 0);
            mitesLabel.Text = "Mites counted";
            mitesLabel.Name = "mitesLabel";
            mitesLabel.TabIndex = 6;
            // 
            // mitesInput
            // 
            mitesInput.Width = 110;
            mitesInput.Minimum = 0;
            mitesInput.Maximum = 300;
            mitesInput.Margin = new Padding(0, 4, 28, 4);
            mitesInput.Name = "mitesInput";
            mitesInput.TabIndex = 7;
            // 
            // notesLabel
            // 
            notesLabel.AutoSize = true;
            notesLabel.Anchor = AnchorStyles.Left;
            notesLabel.Margin = new Padding(0, 0, 14, 0);
            notesLabel.Text = "Notes";
            notesLabel.Name = "notesLabel";
            notesLabel.TabIndex = 8;
            // 
            // notesInput
            // 
            notesInput.Dock = DockStyle.Fill;
            notesInput.Margin = new Padding(0, 4, 28, 4);
            notesInput.MaxLength = 500;
            notesInput.Multiline = true;
            notesInput.ScrollBars = ScrollBars.Vertical;
            notesInput.Name = "notesInput";
            notesInput.TabIndex = 9;
            // 
            // InspectionForm
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(480, 400);
            Controls.Add(fieldsLayout);
            Name = "InspectionForm";
            Controls.SetChildIndex(fieldsLayout, 0);
            fieldsLayout.ResumeLayout(false);
            fieldsLayout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)framesInput).EndInit();
            ((System.ComponentModel.ISupportInitialize)mitesInput).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TableLayoutPanel fieldsLayout;
        private Label dateLabel;
        private DateTimePicker dateInput;
        private Label framesLabel;
        private NumericUpDown framesInput;
        private CheckBox queenSeenInput;
        private CheckBox miteTestInput;
        private Label mitesLabel;
        private NumericUpDown mitesInput;
        private Label notesLabel;
        private TextBox notesInput;
    }
}
