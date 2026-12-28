using HiveLog.App.Controls;

namespace HiveLog.App.Pages
{
    partial class ApiariesPage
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
            toolbar = new FlowLayoutPanel();
            addButton = new Button();
            editButton = new Button();
            deleteButton = new Button();
            apiaryGrid = new RecordGrid();
            rootLayout.SuspendLayout();
            toolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)apiaryGrid).BeginInit();
            SuspendLayout();
            // 
            // rootLayout
            // 
            rootLayout.ColumnCount = 1;
            rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rootLayout.Controls.Add(toolbar, 0, 0);
            rootLayout.Controls.Add(apiaryGrid, 0, 1);
            rootLayout.RowCount = 2;
            rootLayout.RowStyles.Add(new RowStyle());
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            rootLayout.Dock = DockStyle.Fill;
            rootLayout.Margin = new Padding(0);
            rootLayout.Size = new Size(940, 640);
            rootLayout.Name = "rootLayout";
            rootLayout.TabIndex = 0;
            // 
            // toolbar
            // 
            toolbar.Controls.Add(addButton);
            toolbar.Controls.Add(editButton);
            toolbar.Controls.Add(deleteButton);
            toolbar.AutoSize = true;
            toolbar.Dock = DockStyle.Fill;
            toolbar.Margin = new Padding(0, 0, 0, 10);
            toolbar.Name = "toolbar";
            toolbar.TabIndex = 0;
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
            // apiaryGrid
            // 
            apiaryGrid.Dock = DockStyle.Fill;
            apiaryGrid.Margin = new Padding(0, 0, 0, 0);
            apiaryGrid.EmptyText = "No apiaries yet. Press Add to create the first one.";
            apiaryGrid.Name = "apiaryGrid";
            apiaryGrid.TabIndex = 1;
            apiaryGrid.RowActivated += editButton_Click;
            // 
            // ApiariesPage
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Size = new Size(940, 640);
            Controls.Add(rootLayout);
            Name = "ApiariesPage";
            rootLayout.ResumeLayout(false);
            rootLayout.PerformLayout();
            toolbar.ResumeLayout(false);
            toolbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)apiaryGrid).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TableLayoutPanel rootLayout;
        private FlowLayoutPanel toolbar;
        private Button addButton;
        private Button editButton;
        private Button deleteButton;
        private RecordGrid apiaryGrid;
    }
}
