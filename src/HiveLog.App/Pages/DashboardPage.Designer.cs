using HiveLog.App.Controls;

namespace HiveLog.App.Pages
{
    partial class DashboardPage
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
            tilesLayout = new TableLayoutPanel();
            hivesTile = new StatTile();
            honeyTile = new StatTile();
            attentionTile = new StatTile();
            inspectionsTile = new StatTile();
            middleLayout = new TableLayoutPanel();
            honeyChart = new BarChart();
            weatherLayout = new TableLayoutPanel();
            weatherHeading = new Label();
            weatherApiaryInput = new ComboBox();
            weatherGrid = new RecordGrid();
            attentionLayout = new TableLayoutPanel();
            attentionHeading = new Label();
            attentionGrid = new RecordGrid();
            sampleDataButton = new Button();
            rootLayout.SuspendLayout();
            tilesLayout.SuspendLayout();
            middleLayout.SuspendLayout();
            weatherLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)weatherGrid).BeginInit();
            attentionLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)attentionGrid).BeginInit();
            SuspendLayout();
            // 
            // rootLayout
            // 
            rootLayout.ColumnCount = 1;
            rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rootLayout.Controls.Add(tilesLayout, 0, 0);
            rootLayout.Controls.Add(middleLayout, 0, 1);
            rootLayout.Controls.Add(attentionLayout, 0, 2);
            rootLayout.RowCount = 3;
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 104F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 52F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 48F));
            rootLayout.Dock = DockStyle.Fill;
            rootLayout.Margin = new Padding(0);
            rootLayout.Size = new Size(940, 640);
            rootLayout.Name = "rootLayout";
            rootLayout.TabIndex = 0;
            // 
            // tilesLayout
            // 
            tilesLayout.ColumnCount = 4;
            tilesLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tilesLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tilesLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tilesLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tilesLayout.Controls.Add(hivesTile, 0, 0);
            tilesLayout.Controls.Add(honeyTile, 1, 0);
            tilesLayout.Controls.Add(attentionTile, 2, 0);
            tilesLayout.Controls.Add(inspectionsTile, 3, 0);
            tilesLayout.RowCount = 1;
            tilesLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tilesLayout.Dock = DockStyle.Fill;
            tilesLayout.Margin = new Padding(0, 0, 0, 12);
            tilesLayout.Size = new Size(940, 640);
            tilesLayout.Name = "tilesLayout";
            tilesLayout.TabIndex = 0;
            // 
            // hivesTile
            // 
            hivesTile.Dock = DockStyle.Fill;
            hivesTile.Margin = new Padding(0, 0, 6, 0);
            hivesTile.Caption = "Active hives";
            hivesTile.Name = "hivesTile";
            hivesTile.TabIndex = 0;
            // 
            // honeyTile
            // 
            honeyTile.Dock = DockStyle.Fill;
            honeyTile.Margin = new Padding(6, 0, 6, 0);
            honeyTile.Caption = "Honey this year";
            honeyTile.Name = "honeyTile";
            honeyTile.TabIndex = 1;
            // 
            // attentionTile
            // 
            attentionTile.Dock = DockStyle.Fill;
            attentionTile.Margin = new Padding(6, 0, 6, 0);
            attentionTile.Caption = "Need attention";
            attentionTile.Name = "attentionTile";
            attentionTile.TabIndex = 2;
            // 
            // inspectionsTile
            // 
            inspectionsTile.Dock = DockStyle.Fill;
            inspectionsTile.Margin = new Padding(6, 0, 0, 0);
            inspectionsTile.Caption = "Inspections";
            inspectionsTile.Name = "inspectionsTile";
            inspectionsTile.TabIndex = 3;
            // 
            // middleLayout
            // 
            middleLayout.ColumnCount = 2;
            middleLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            middleLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            middleLayout.Controls.Add(honeyChart, 0, 0);
            middleLayout.Controls.Add(weatherLayout, 1, 0);
            middleLayout.RowCount = 1;
            middleLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            middleLayout.Dock = DockStyle.Fill;
            middleLayout.Margin = new Padding(0, 0, 0, 12);
            middleLayout.Size = new Size(940, 640);
            middleLayout.Name = "middleLayout";
            middleLayout.TabIndex = 1;
            // 
            // honeyChart
            // 
            honeyChart.Dock = DockStyle.Fill;
            honeyChart.Margin = new Padding(0, 0, 6, 0);
            honeyChart.Title = "Honey harvested by month (kg)";
            honeyChart.Unit = "kg";
            honeyChart.Name = "honeyChart";
            honeyChart.TabIndex = 0;
            // 
            // weatherLayout
            // 
            weatherLayout.ColumnCount = 1;
            weatherLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            weatherLayout.Controls.Add(weatherHeading, 0, 0);
            weatherLayout.Controls.Add(weatherApiaryInput, 0, 1);
            weatherLayout.Controls.Add(weatherGrid, 0, 2);
            weatherLayout.RowCount = 3;
            weatherLayout.RowStyles.Add(new RowStyle());
            weatherLayout.RowStyles.Add(new RowStyle());
            weatherLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            weatherLayout.Dock = DockStyle.Fill;
            weatherLayout.Padding = new Padding(12, 10, 12, 6);
            weatherLayout.Margin = new Padding(6, 0, 0, 0);
            weatherLayout.Tag = "surface";
            weatherLayout.Size = new Size(940, 640);
            weatherLayout.Name = "weatherLayout";
            weatherLayout.TabIndex = 1;
            // 
            // weatherHeading
            // 
            weatherHeading.AutoSize = true;
            weatherHeading.Anchor = AnchorStyles.Left;
            weatherHeading.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            weatherHeading.Margin = new Padding(0, 0, 0, 6);
            weatherHeading.Text = "When to open the hives";
            weatherHeading.Name = "weatherHeading";
            weatherHeading.TabIndex = 0;
            // 
            // weatherApiaryInput
            // 
            weatherApiaryInput.DropDownStyle = ComboBoxStyle.DropDownList;
            weatherApiaryInput.FlatStyle = FlatStyle.Flat;
            weatherApiaryInput.Dock = DockStyle.Fill;
            weatherApiaryInput.Margin = new Padding(0, 0, 0, 6);
            weatherApiaryInput.DisplayMember = "Name";
            weatherApiaryInput.AccessibleName = "Apiary for the forecast";
            weatherApiaryInput.Name = "weatherApiaryInput";
            weatherApiaryInput.TabIndex = 1;
            weatherApiaryInput.SelectedIndexChanged += weatherApiaryInput_SelectedIndexChanged;
            // 
            // weatherGrid
            // 
            weatherGrid.Dock = DockStyle.Fill;
            weatherGrid.Margin = new Padding(0, 0, 0, 0);
            weatherGrid.AllowSorting = false;
            weatherGrid.EmptyText = "Add an apiary to see its forecast.";
            weatherGrid.Name = "weatherGrid";
            weatherGrid.TabIndex = 2;
            // 
            // attentionLayout
            // 
            attentionLayout.ColumnCount = 1;
            attentionLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            attentionLayout.Controls.Add(attentionHeading, 0, 0);
            attentionLayout.Controls.Add(attentionGrid, 0, 1);
            attentionLayout.Controls.Add(sampleDataButton, 0, 2);
            attentionLayout.RowCount = 3;
            attentionLayout.RowStyles.Add(new RowStyle());
            attentionLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            attentionLayout.RowStyles.Add(new RowStyle());
            attentionLayout.Dock = DockStyle.Fill;
            attentionLayout.Padding = new Padding(12, 10, 12, 6);
            attentionLayout.Margin = new Padding(0);
            attentionLayout.Tag = "surface";
            attentionLayout.Size = new Size(940, 640);
            attentionLayout.Name = "attentionLayout";
            attentionLayout.TabIndex = 2;
            // 
            // attentionHeading
            // 
            attentionHeading.AutoSize = true;
            attentionHeading.Anchor = AnchorStyles.Left;
            attentionHeading.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            attentionHeading.Margin = new Padding(0, 0, 0, 6);
            attentionHeading.Text = "Hives that need attention";
            attentionHeading.Name = "attentionHeading";
            attentionHeading.TabIndex = 0;
            // 
            // attentionGrid
            // 
            attentionGrid.Dock = DockStyle.Fill;
            attentionGrid.Margin = new Padding(0, 0, 0, 0);
            attentionGrid.EmptyText = "All hives are fine.";
            attentionGrid.Name = "attentionGrid";
            attentionGrid.TabIndex = 1;
            attentionGrid.RowActivated += attentionGrid_RowActivated;
            // 
            // sampleDataButton
            // 
            sampleDataButton.Size = new Size(180, 36);
            sampleDataButton.Margin = new Padding(0, 8, 0, 4);
            sampleDataButton.Anchor = AnchorStyles.None;
            sampleDataButton.Tag = "primary";
            sampleDataButton.Text = "Load sample data";
            sampleDataButton.Visible = false;
            sampleDataButton.Name = "sampleDataButton";
            sampleDataButton.TabIndex = 2;
            sampleDataButton.Click += sampleDataButton_Click;
            // 
            // DashboardPage
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Size = new Size(940, 640);
            Controls.Add(rootLayout);
            Name = "DashboardPage";
            rootLayout.ResumeLayout(false);
            rootLayout.PerformLayout();
            tilesLayout.ResumeLayout(false);
            tilesLayout.PerformLayout();
            middleLayout.ResumeLayout(false);
            middleLayout.PerformLayout();
            weatherLayout.ResumeLayout(false);
            weatherLayout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)weatherGrid).EndInit();
            attentionLayout.ResumeLayout(false);
            attentionLayout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)attentionGrid).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TableLayoutPanel rootLayout;
        private TableLayoutPanel tilesLayout;
        private StatTile hivesTile;
        private StatTile honeyTile;
        private StatTile attentionTile;
        private StatTile inspectionsTile;
        private TableLayoutPanel middleLayout;
        private BarChart honeyChart;
        private TableLayoutPanel weatherLayout;
        private Label weatherHeading;
        private ComboBox weatherApiaryInput;
        private RecordGrid weatherGrid;
        private TableLayoutPanel attentionLayout;
        private Label attentionHeading;
        private RecordGrid attentionGrid;
        private Button sampleDataButton;
    }
}
