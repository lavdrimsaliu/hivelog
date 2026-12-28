using HiveLog.App.Controls;

namespace HiveLog.App.Pages
{
    partial class ReportsPage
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
            yearLabel = new Label();
            yearInput = new ComboBox();
            groupLabel = new Label();
            groupInput = new ComboBox();
            saveTextButton = new Button();
            saveCsvButton = new Button();
            totalLabel = new Label();
            chartsLayout = new TableLayoutPanel();
            monthChart = new BarChart();
            groupChart = new BarChart();
            hiveGrid = new RecordGrid();
            rootLayout.SuspendLayout();
            toolbar.SuspendLayout();
            chartsLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)hiveGrid).BeginInit();
            SuspendLayout();
            // 
            // rootLayout
            // 
            rootLayout.ColumnCount = 1;
            rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rootLayout.Controls.Add(toolbar, 0, 0);
            rootLayout.Controls.Add(chartsLayout, 0, 1);
            rootLayout.Controls.Add(hiveGrid, 0, 2);
            rootLayout.RowCount = 3;
            rootLayout.RowStyles.Add(new RowStyle());
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            rootLayout.Dock = DockStyle.Fill;
            rootLayout.Margin = new Padding(0);
            rootLayout.Size = new Size(940, 640);
            rootLayout.Name = "rootLayout";
            rootLayout.TabIndex = 0;
            // 
            // toolbar
            // 
            toolbar.Controls.Add(yearLabel);
            toolbar.Controls.Add(yearInput);
            toolbar.Controls.Add(groupLabel);
            toolbar.Controls.Add(groupInput);
            toolbar.Controls.Add(saveTextButton);
            toolbar.Controls.Add(saveCsvButton);
            toolbar.Controls.Add(totalLabel);
            toolbar.AutoSize = true;
            toolbar.Dock = DockStyle.Fill;
            toolbar.Margin = new Padding(0, 0, 0, 10);
            toolbar.Name = "toolbar";
            toolbar.TabIndex = 0;
            // 
            // yearLabel
            // 
            yearLabel.AutoSize = true;
            yearLabel.Anchor = AnchorStyles.Left;
            yearLabel.Margin = new Padding(0, 0, 6, 0);
            yearLabel.Text = "Year";
            yearLabel.Name = "yearLabel";
            yearLabel.TabIndex = 0;
            // 
            // yearInput
            // 
            yearInput.DropDownStyle = ComboBoxStyle.DropDownList;
            yearInput.FlatStyle = FlatStyle.Flat;
            yearInput.Width = 90;
            yearInput.Margin = new Padding(0, 4, 18, 0);
            yearInput.Name = "yearInput";
            yearInput.TabIndex = 1;
            yearInput.SelectedIndexChanged += yearInput_SelectedIndexChanged;
            // 
            // groupLabel
            // 
            groupLabel.AutoSize = true;
            groupLabel.Anchor = AnchorStyles.Left;
            groupLabel.Margin = new Padding(0, 0, 6, 0);
            groupLabel.Text = "Compare by";
            groupLabel.Name = "groupLabel";
            groupLabel.TabIndex = 2;
            // 
            // groupInput
            // 
            groupInput.DropDownStyle = ComboBoxStyle.DropDownList;
            groupInput.FlatStyle = FlatStyle.Flat;
            groupInput.Width = 130;
            groupInput.Margin = new Padding(0, 4, 18, 0);
            groupInput.Name = "groupInput";
            groupInput.TabIndex = 3;
            groupInput.SelectedIndexChanged += groupInput_SelectedIndexChanged;
            // 
            // saveTextButton
            // 
            saveTextButton.Size = new Size(116, 34);
            saveTextButton.Margin = new Padding(0, 0, 8, 0);
            saveTextButton.Text = "Save as TXT";
            saveTextButton.Name = "saveTextButton";
            saveTextButton.TabIndex = 4;
            saveTextButton.Click += saveTextButton_Click;
            // 
            // saveCsvButton
            // 
            saveCsvButton.Size = new Size(116, 34);
            saveCsvButton.Margin = new Padding(0, 0, 8, 0);
            saveCsvButton.Text = "Save as CSV";
            saveCsvButton.Name = "saveCsvButton";
            saveCsvButton.TabIndex = 5;
            saveCsvButton.Click += saveCsvButton_Click;
            // 
            // totalLabel
            // 
            totalLabel.AutoSize = true;
            totalLabel.Anchor = AnchorStyles.Left;
            totalLabel.Margin = new Padding(12, 0, 0, 0);
            totalLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            totalLabel.Text = "";
            totalLabel.Name = "totalLabel";
            totalLabel.TabIndex = 6;
            // 
            // chartsLayout
            // 
            chartsLayout.ColumnCount = 2;
            chartsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
            chartsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
            chartsLayout.Controls.Add(monthChart, 0, 0);
            chartsLayout.Controls.Add(groupChart, 1, 0);
            chartsLayout.RowCount = 1;
            chartsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            chartsLayout.Dock = DockStyle.Fill;
            chartsLayout.Margin = new Padding(0, 0, 0, 12);
            chartsLayout.Size = new Size(940, 640);
            chartsLayout.Name = "chartsLayout";
            chartsLayout.TabIndex = 1;
            // 
            // monthChart
            // 
            monthChart.Dock = DockStyle.Fill;
            monthChart.Margin = new Padding(0, 0, 6, 0);
            monthChart.Title = "Honey by month (kg)";
            monthChart.Unit = "kg";
            monthChart.Name = "monthChart";
            monthChart.TabIndex = 0;
            // 
            // groupChart
            // 
            groupChart.Dock = DockStyle.Fill;
            groupChart.Margin = new Padding(6, 0, 0, 0);
            groupChart.Title = "Honey by apiary (kg)";
            groupChart.Unit = "kg";
            groupChart.Name = "groupChart";
            groupChart.TabIndex = 1;
            // 
            // hiveGrid
            // 
            hiveGrid.Dock = DockStyle.Fill;
            hiveGrid.Margin = new Padding(0, 0, 0, 0);
            hiveGrid.EmptyText = "No harvests in this year.";
            hiveGrid.Name = "hiveGrid";
            hiveGrid.TabIndex = 2;
            // 
            // ReportsPage
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Size = new Size(940, 640);
            Controls.Add(rootLayout);
            Name = "ReportsPage";
            rootLayout.ResumeLayout(false);
            rootLayout.PerformLayout();
            toolbar.ResumeLayout(false);
            toolbar.PerformLayout();
            chartsLayout.ResumeLayout(false);
            chartsLayout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)hiveGrid).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TableLayoutPanel rootLayout;
        private FlowLayoutPanel toolbar;
        private Label yearLabel;
        private ComboBox yearInput;
        private Label groupLabel;
        private ComboBox groupInput;
        private Button saveTextButton;
        private Button saveCsvButton;
        private Label totalLabel;
        private TableLayoutPanel chartsLayout;
        private BarChart monthChart;
        private BarChart groupChart;
        private RecordGrid hiveGrid;
    }
}
