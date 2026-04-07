namespace V2_BEVERAGE_INVENTORY_FOR_DESKTOP
{
    partial class dashboardform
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.labelTotalBeverage = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.labelAvailableStock = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.labelLowStock = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.labelExpiringSoon = new System.Windows.Forms.Label();
            this.chartStockLevel = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartTopConsumed = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.panelNoData1 = new System.Windows.Forms.Panel();
            this.label6 = new System.Windows.Forms.Label();
            this.panelNoData2 = new System.Windows.Forms.Panel();
            this.label7 = new System.Windows.Forms.Label();
            this.gridLowStock = new System.Windows.Forms.DataGridView();
            this.gridUpcomingExpiring = new System.Windows.Forms.DataGridView();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartStockLevel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartTopConsumed)).BeginInit();
            this.panelNoData1.SuspendLayout();
            this.panelNoData2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridLowStock)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridUpcomingExpiring)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(18, 18);
            this.label1.Margin = new System.Windows.Forms.Padding(9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(279, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "Stock Summary Overview";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.LightCyan;
            this.panel1.Controls.Add(this.labelTotalBeverage);
            this.panel1.Location = new System.Drawing.Point(23, 61);
            this.panel1.Margin = new System.Windows.Forms.Padding(9);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(174, 92);
            this.panel1.TabIndex = 1;
            // 
            // labelTotalBeverage
            // 
            this.labelTotalBeverage.AutoSize = true;
            this.labelTotalBeverage.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTotalBeverage.Location = new System.Drawing.Point(8, 16);
            this.labelTotalBeverage.Margin = new System.Windows.Forms.Padding(7);
            this.labelTotalBeverage.Name = "labelTotalBeverage";
            this.labelTotalBeverage.Size = new System.Drawing.Size(158, 60);
            this.labelTotalBeverage.TabIndex = 4;
            this.labelTotalBeverage.Text = "TOTAL BEVERAGE \r\nIN \r\nSTOCK: 0\r\n";
            this.labelTotalBeverage.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.LightCyan;
            this.panel2.Controls.Add(this.labelAvailableStock);
            this.panel2.Location = new System.Drawing.Point(215, 61);
            this.panel2.Margin = new System.Windows.Forms.Padding(9);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(174, 92);
            this.panel2.TabIndex = 2;
            // 
            // labelAvailableStock
            // 
            this.labelAvailableStock.AutoSize = true;
            this.labelAvailableStock.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelAvailableStock.Location = new System.Drawing.Point(36, 16);
            this.labelAvailableStock.Margin = new System.Windows.Forms.Padding(7);
            this.labelAvailableStock.Name = "labelAvailableStock";
            this.labelAvailableStock.Size = new System.Drawing.Size(102, 60);
            this.labelAvailableStock.TabIndex = 5;
            this.labelAvailableStock.Text = "AVAILABLE \r\nSTOCK\r\nTODAY: 0";
            this.labelAvailableStock.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.LightCyan;
            this.panel3.Controls.Add(this.labelLowStock);
            this.panel3.Location = new System.Drawing.Point(407, 61);
            this.panel3.Margin = new System.Windows.Forms.Padding(9);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(174, 92);
            this.panel3.TabIndex = 3;
            // 
            // labelLowStock
            // 
            this.labelLowStock.AutoSize = true;
            this.labelLowStock.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelLowStock.Location = new System.Drawing.Point(44, 16);
            this.labelLowStock.Margin = new System.Windows.Forms.Padding(7);
            this.labelLowStock.Name = "labelLowStock";
            this.labelLowStock.Size = new System.Drawing.Size(75, 60);
            this.labelLowStock.TabIndex = 6;
            this.labelLowStock.Text = "LOW \r\nSTOCK \r\nITEMS: 0";
            this.labelLowStock.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.LightCyan;
            this.panel4.Controls.Add(this.labelExpiringSoon);
            this.panel4.Location = new System.Drawing.Point(599, 61);
            this.panel4.Margin = new System.Windows.Forms.Padding(9);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(174, 92);
            this.panel4.TabIndex = 3;
            // 
            // labelExpiringSoon
            // 
            this.labelExpiringSoon.AutoSize = true;
            this.labelExpiringSoon.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelExpiringSoon.Location = new System.Drawing.Point(41, 16);
            this.labelExpiringSoon.Margin = new System.Windows.Forms.Padding(7);
            this.labelExpiringSoon.Name = "labelExpiringSoon";
            this.labelExpiringSoon.Size = new System.Drawing.Size(91, 60);
            this.labelExpiringSoon.TabIndex = 7;
            this.labelExpiringSoon.Text = "EXPIRING \r\nSOON \r\nITEMS: 0";
            this.labelExpiringSoon.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // chartStockLevel
            // 
            this.chartStockLevel.BackColor = System.Drawing.Color.LightYellow;
            chartArea1.Name = "ChartArea1";
            this.chartStockLevel.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chartStockLevel.Legends.Add(legend1);
            this.chartStockLevel.Location = new System.Drawing.Point(23, 224);
            this.chartStockLevel.Name = "chartStockLevel";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.chartStockLevel.Series.Add(series1);
            this.chartStockLevel.Size = new System.Drawing.Size(366, 260);
            this.chartStockLevel.TabIndex = 4;
            this.chartStockLevel.Text = "chart1";
            // 
            // chartTopConsumed
            // 
            this.chartTopConsumed.BackColor = System.Drawing.Color.LightGreen;
            chartArea2.Name = "ChartArea1";
            this.chartTopConsumed.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            this.chartTopConsumed.Legends.Add(legend2);
            this.chartTopConsumed.Location = new System.Drawing.Point(407, 224);
            this.chartTopConsumed.Name = "chartTopConsumed";
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            this.chartTopConsumed.Series.Add(series2);
            this.chartTopConsumed.Size = new System.Drawing.Size(366, 260);
            this.chartTopConsumed.TabIndex = 5;
            this.chartTopConsumed.Text = "chart2";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(84, 496);
            this.label2.Margin = new System.Windows.Forms.Padding(9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(232, 25);
            this.label2.TabIndex = 6;
            this.label2.Text = "Low Stock Alerts Table";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(468, 496);
            this.label3.Margin = new System.Windows.Forms.Padding(9);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(252, 25);
            this.label3.TabIndex = 8;
            this.label3.Text = "Upcoming Expiring Table";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(98, 187);
            this.label4.Margin = new System.Windows.Forms.Padding(9);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(199, 25);
            this.label4.TabIndex = 10;
            this.label4.Text = "Stock Level Chart";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(449, 187);
            this.label5.Margin = new System.Windows.Forms.Padding(9);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(297, 25);
            this.label5.TabIndex = 11;
            this.label5.Text = "Top 5 Consumed Beverage";
            // 
            // panelNoData1
            // 
            this.panelNoData1.BackColor = System.Drawing.Color.Thistle;
            this.panelNoData1.Controls.Add(this.label6);
            this.panelNoData1.Location = new System.Drawing.Point(23, 224);
            this.panelNoData1.Name = "panelNoData1";
            this.panelNoData1.Size = new System.Drawing.Size(366, 260);
            this.panelNoData1.TabIndex = 12;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(59, 116);
            this.label6.Margin = new System.Windows.Forms.Padding(9);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(234, 25);
            this.label6.TabIndex = 13;
            this.label6.Text = "No data for this chart";
            // 
            // panelNoData2
            // 
            this.panelNoData2.BackColor = System.Drawing.Color.Thistle;
            this.panelNoData2.Controls.Add(this.label7);
            this.panelNoData2.Location = new System.Drawing.Point(407, 224);
            this.panelNoData2.Name = "panelNoData2";
            this.panelNoData2.Size = new System.Drawing.Size(366, 260);
            this.panelNoData2.TabIndex = 14;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(59, 116);
            this.label7.Margin = new System.Windows.Forms.Padding(9);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(234, 25);
            this.label7.TabIndex = 13;
            this.label7.Text = "No data for this chart";
            // 
            // gridLowStock
            // 
            this.gridLowStock.AllowUserToAddRows = false;
            this.gridLowStock.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridLowStock.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.gridLowStock.BackgroundColor = System.Drawing.Color.AliceBlue;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridLowStock.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.gridLowStock.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gridLowStock.DefaultCellStyle = dataGridViewCellStyle2;
            this.gridLowStock.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.gridLowStock.Location = new System.Drawing.Point(53, 533);
            this.gridLowStock.Name = "gridLowStock";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridLowStock.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.gridLowStock.RowHeadersWidth = 20;
            this.gridLowStock.Size = new System.Drawing.Size(300, 150);
            this.gridLowStock.TabIndex = 37;
            // 
            // gridUpcomingExpiring
            // 
            this.gridUpcomingExpiring.AllowUserToAddRows = false;
            this.gridUpcomingExpiring.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridUpcomingExpiring.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.gridUpcomingExpiring.BackgroundColor = System.Drawing.Color.AliceBlue;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridUpcomingExpiring.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.gridUpcomingExpiring.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gridUpcomingExpiring.DefaultCellStyle = dataGridViewCellStyle5;
            this.gridUpcomingExpiring.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.gridUpcomingExpiring.Location = new System.Drawing.Point(446, 533);
            this.gridUpcomingExpiring.Name = "gridUpcomingExpiring";
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridUpcomingExpiring.RowHeadersDefaultCellStyle = dataGridViewCellStyle6;
            this.gridUpcomingExpiring.RowHeadersWidth = 20;
            this.gridUpcomingExpiring.Size = new System.Drawing.Size(300, 150);
            this.gridUpcomingExpiring.TabIndex = 39;
            // 
            // dashboardform
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Azure;
            this.ClientSize = new System.Drawing.Size(800, 720);
            this.Controls.Add(this.gridUpcomingExpiring);
            this.Controls.Add(this.gridLowStock);
            this.Controls.Add(this.panelNoData1);
            this.Controls.Add(this.panelNoData2);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.chartTopConsumed);
            this.Controls.Add(this.chartStockLevel);
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MinimizeBox = false;
            this.Name = "dashboardform";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Dashboard";
            this.Load += new System.EventHandler(this.dashboardform_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartStockLevel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartTopConsumed)).EndInit();
            this.panelNoData1.ResumeLayout(false);
            this.panelNoData1.PerformLayout();
            this.panelNoData2.ResumeLayout(false);
            this.panelNoData2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridLowStock)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridUpcomingExpiring)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Label labelTotalBeverage;
        private System.Windows.Forms.Label labelAvailableStock;
        private System.Windows.Forms.Label labelLowStock;
        private System.Windows.Forms.Label labelExpiringSoon;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartStockLevel;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartTopConsumed;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Panel panelNoData1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Panel panelNoData2;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.DataGridView gridLowStock;
        private System.Windows.Forms.DataGridView gridUpcomingExpiring;
    }
}