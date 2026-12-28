namespace HiveLog.App.Dialogs
{
    partial class EditForm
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
            footerLayout = new TableLayoutPanel();
            errorLabel = new Label();
            saveButton = new Button();
            cancelButton = new Button();
            errorProvider = new ErrorProvider(components);
            footerLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
            SuspendLayout();
            // 
            // footerLayout
            // 
            footerLayout.ColumnCount = 3;
            footerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            footerLayout.ColumnStyles.Add(new ColumnStyle());
            footerLayout.ColumnStyles.Add(new ColumnStyle());
            footerLayout.Controls.Add(errorLabel, 0, 0);
            footerLayout.SetColumnSpan(errorLabel, 3);
            footerLayout.Controls.Add(saveButton, 1, 1);
            footerLayout.Controls.Add(cancelButton, 2, 1);
            footerLayout.RowCount = 2;
            footerLayout.RowStyles.Add(new RowStyle());
            footerLayout.RowStyles.Add(new RowStyle());
            footerLayout.AutoSize = true;
            footerLayout.Dock = DockStyle.Bottom;
            footerLayout.Padding = new Padding(20, 4, 20, 16);
            footerLayout.Size = new Size(480, 380);
            footerLayout.Name = "footerLayout";
            footerLayout.TabIndex = 0;
            // 
            // errorLabel
            // 
            errorLabel.AutoSize = true;
            errorLabel.MaximumSize = new Size(440, 0);
            errorLabel.Margin = new Padding(0, 0, 0, 10);
            errorLabel.Tag = "error";
            errorLabel.Visible = false;
            errorLabel.Name = "errorLabel";
            errorLabel.TabIndex = 0;
            // 
            // saveButton
            // 
            saveButton.Size = new Size(100, 34);
            saveButton.Margin = new Padding(0, 0, 8, 0);
            saveButton.Tag = "primary";
            saveButton.Text = "Save";
            saveButton.Name = "saveButton";
            saveButton.TabIndex = 1;
            saveButton.Click += saveButton_Click;
            // 
            // cancelButton
            // 
            cancelButton.DialogResult = DialogResult.Cancel;
            cancelButton.Size = new Size(100, 34);
            cancelButton.Margin = new Padding(0);
            cancelButton.Text = "Cancel";
            cancelButton.Name = "cancelButton";
            cancelButton.TabIndex = 2;
            // 
            // errorProvider
            // 
            errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
            errorProvider.ContainerControl = this;
            // 
            // EditForm
            // 
            AcceptButton = saveButton;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            CancelButton = cancelButton;
            ClientSize = new Size(480, 380);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Controls.Add(footerLayout);
            Name = "EditForm";
            footerLayout.ResumeLayout(false);
            footerLayout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TableLayoutPanel footerLayout;
        private Label errorLabel;
        private Button saveButton;
        private Button cancelButton;
        private ErrorProvider errorProvider;
    }
}
