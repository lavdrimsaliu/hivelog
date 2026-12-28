namespace HiveLog.App.Dialogs
{
    partial class ApiaryForm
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
            nameLabel = new Label();
            nameInput = new TextBox();
            locationLabel = new Label();
            locationInput = new TextBox();
            findPanel = new FlowLayoutPanel();
            findButton = new Button();
            findResultLabel = new Label();
            latitudeLabel = new Label();
            latitudeInput = new TextBox();
            longitudeLabel = new Label();
            longitudeInput = new TextBox();
            notesLabel = new Label();
            notesInput = new TextBox();
            fieldsLayout.SuspendLayout();
            findPanel.SuspendLayout();
            SuspendLayout();
            // 
            // fieldsLayout
            // 
            fieldsLayout.ColumnCount = 2;
            fieldsLayout.ColumnStyles.Add(new ColumnStyle());
            fieldsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            fieldsLayout.Controls.Add(nameLabel, 0, 0);
            fieldsLayout.Controls.Add(nameInput, 1, 0);
            fieldsLayout.Controls.Add(locationLabel, 0, 1);
            fieldsLayout.Controls.Add(locationInput, 1, 1);
            fieldsLayout.Controls.Add(findPanel, 1, 2);
            fieldsLayout.Controls.Add(latitudeLabel, 0, 3);
            fieldsLayout.Controls.Add(latitudeInput, 1, 3);
            fieldsLayout.Controls.Add(longitudeLabel, 0, 4);
            fieldsLayout.Controls.Add(longitudeInput, 1, 4);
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
            // nameLabel
            // 
            nameLabel.AutoSize = true;
            nameLabel.Anchor = AnchorStyles.Left;
            nameLabel.Margin = new Padding(0, 0, 14, 0);
            nameLabel.Text = "Name";
            nameLabel.Name = "nameLabel";
            nameLabel.TabIndex = 0;
            // 
            // nameInput
            // 
            nameInput.Dock = DockStyle.Fill;
            nameInput.Margin = new Padding(0, 4, 28, 4);
            nameInput.MaxLength = 60;
            nameInput.Name = "nameInput";
            nameInput.TabIndex = 1;
            // 
            // locationLabel
            // 
            locationLabel.AutoSize = true;
            locationLabel.Anchor = AnchorStyles.Left;
            locationLabel.Margin = new Padding(0, 0, 14, 0);
            locationLabel.Text = "Location";
            locationLabel.Name = "locationLabel";
            locationLabel.TabIndex = 2;
            // 
            // locationInput
            // 
            locationInput.Dock = DockStyle.Fill;
            locationInput.Margin = new Padding(0, 4, 28, 4);
            locationInput.MaxLength = 60;
            locationInput.Name = "locationInput";
            locationInput.TabIndex = 3;
            // 
            // findPanel
            // 
            findPanel.Controls.Add(findButton);
            findPanel.Controls.Add(findResultLabel);
            findPanel.AutoSize = true;
            findPanel.Dock = DockStyle.Fill;
            findPanel.Margin = new Padding(0, 0, 0, 10);
            findPanel.WrapContents = false;
            findPanel.Name = "findPanel";
            findPanel.TabIndex = 4;
            // 
            // findButton
            // 
            findButton.Size = new Size(140, 34);
            findButton.Margin = new Padding(0, 0, 8, 0);
            findButton.Text = "Find coordinates";
            findButton.Name = "findButton";
            findButton.TabIndex = 0;
            findButton.Click += findButton_Click;
            // 
            // findResultLabel
            // 
            findResultLabel.AutoSize = true;
            findResultLabel.Anchor = AnchorStyles.Left;
            findResultLabel.Margin = new Padding(0, 8, 0, 0);
            findResultLabel.Tag = "muted";
            findResultLabel.Text = "";
            findResultLabel.Name = "findResultLabel";
            findResultLabel.TabIndex = 1;
            // 
            // latitudeLabel
            // 
            latitudeLabel.AutoSize = true;
            latitudeLabel.Anchor = AnchorStyles.Left;
            latitudeLabel.Margin = new Padding(0, 0, 14, 0);
            latitudeLabel.Text = "Latitude";
            latitudeLabel.Name = "latitudeLabel";
            latitudeLabel.TabIndex = 5;
            // 
            // latitudeInput
            // 
            latitudeInput.Dock = DockStyle.Fill;
            latitudeInput.Margin = new Padding(0, 4, 28, 4);
            latitudeInput.Name = "latitudeInput";
            latitudeInput.TabIndex = 6;
            // 
            // longitudeLabel
            // 
            longitudeLabel.AutoSize = true;
            longitudeLabel.Anchor = AnchorStyles.Left;
            longitudeLabel.Margin = new Padding(0, 0, 14, 0);
            longitudeLabel.Text = "Longitude";
            longitudeLabel.Name = "longitudeLabel";
            longitudeLabel.TabIndex = 7;
            // 
            // longitudeInput
            // 
            longitudeInput.Dock = DockStyle.Fill;
            longitudeInput.Margin = new Padding(0, 4, 28, 4);
            longitudeInput.Name = "longitudeInput";
            longitudeInput.TabIndex = 8;
            // 
            // notesLabel
            // 
            notesLabel.AutoSize = true;
            notesLabel.Anchor = AnchorStyles.Left;
            notesLabel.Margin = new Padding(0, 0, 14, 0);
            notesLabel.Text = "Notes";
            notesLabel.Name = "notesLabel";
            notesLabel.TabIndex = 9;
            // 
            // notesInput
            // 
            notesInput.Dock = DockStyle.Fill;
            notesInput.Margin = new Padding(0, 4, 28, 4);
            notesInput.MaxLength = 500;
            notesInput.Multiline = true;
            notesInput.ScrollBars = ScrollBars.Vertical;
            notesInput.Name = "notesInput";
            notesInput.TabIndex = 10;
            // 
            // ApiaryForm
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(480, 400);
            Controls.Add(fieldsLayout);
            Name = "ApiaryForm";
            Controls.SetChildIndex(fieldsLayout, 0);
            fieldsLayout.ResumeLayout(false);
            fieldsLayout.PerformLayout();
            findPanel.ResumeLayout(false);
            findPanel.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TableLayoutPanel fieldsLayout;
        private Label nameLabel;
        private TextBox nameInput;
        private Label locationLabel;
        private TextBox locationInput;
        private FlowLayoutPanel findPanel;
        private Button findButton;
        private Label findResultLabel;
        private Label latitudeLabel;
        private TextBox latitudeInput;
        private Label longitudeLabel;
        private TextBox longitudeInput;
        private Label notesLabel;
        private TextBox notesInput;
    }
}
