using INVENTORY_MANAGEMENT_SYSTEM_FOR_CANTEEN_BEVERAGES;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace V2_BEVERAGE_INVENTORY_FOR_DESKTOP
{
    public partial class dashboardform : Form
    {
        Class1 beverages = new Class1("127.0.0.1", "desktop-inventory", "zack", "santos");
        private int stock, totalstock;

        public dashboardform()
        {
            InitializeComponent();
            
            this.AutoSize = true;
        }
        //LOAD
        private void dashboardform_Load(object sender, EventArgs e)
        {
            //COUNT TOTAL BEVERAGE IN STOCK
            try
            {
                DataTable dt = beverages.GetData("SELECT beveragestock FROM tblbeverages");

                foreach (DataRow row in dt.Rows)
                {
                    totalstock += int.Parse(row["beveragestock"].ToString());
                    labelTotalBeverage.Text = "TOTAL BEVERAGE \r\nIN \r\nSTOCK: "+totalstock.ToString();
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            //COUNT TOTAL AVAILABLE BEVERAGE
            try
            {
                DataTable dt = beverages.GetData("SELECT beveragestock FROM tblbeverages WHERE beveragestock > 0");
                foreach (DataRow row in dt.Rows)
                {
                    stock += int.Parse(row["beveragestock"].ToString());
                    labelAvailableStock.Text = "AVAILABLE \r\nSTOCK \r\nTODAY: " + stock.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            //COUNT LOW STOCK BEVERAGE
            try
            {
                DataTable dt = beverages.GetData(
                    "SELECT beveragename, beveragestock, beverageminstock FROM tblbeverages WHERE beveragestock <= beverageminstock"
                );

                int lowStockCount = dt.Rows.Count;
                labelLowStock.Text = $"LOW STOCK\r\nITEMS: {lowStockCount}";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            //COUNT EXPIRING SOON BEVERAGE
            try
            {
                // Define threshold: next 7 days
                DateTime today = DateTime.Today;
                DateTime thresholdDate = today.AddDays(7);

                DataTable dt = beverages.GetData(
                    $"SELECT beveragename, ExpiryDate FROM tblbeverages " +
                    $"WHERE STR_TO_DATE(ExpiryDate, '%Y-%m-%d') <= '{thresholdDate:yyyy-MM-dd}'"
                );

                int expiringCount = dt.Rows.Count;
                labelExpiringSoon.Text = $"EXPIRING \r\nSOON\r\nITEMS: {expiringCount}";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            //LOAD CHARTS
            loadChartData();
            loadTop5ConsumedPieChart();
            //LOAD TABLES
            loadLowStockTable();
            loadExpringStockTable();
        }
        //CHARTS (BAR CHART)
        private void loadLowStockTable()
        {
            try
            {
                DataTable dt = beverages.GetData(
                    "SELECT beveragename AS 'Beverage Name', beveragestock AS 'Current Stock', beverageminstock AS 'Minimum Stock' " +
                    "FROM tblbeverages WHERE beveragestock <= beverageminstock LIMIT 3"
                );

                if (dt.Rows.Count == 0)
                {
                    //panelNoData3.Show();
                    return;
                }
                //panelNoData3.Hide();
                gridLowStock.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading Low Stock Table: " + ex.Message);
            }
        }
        private void loadExpringStockTable()
        {
            try
            {
                // Define threshold: next 7 days
                DateTime today = DateTime.Today;
                DateTime thresholdDate = today.AddDays(7);
                //Fetch only three
                DataTable dt = beverages.GetData(
                    $"SELECT beveragename AS 'Beverage Name', ExpiryDate AS 'Expiry Date' " +
                    $"FROM tblbeverages WHERE STR_TO_DATE(ExpiryDate, '%Y-%m-%d') <= '{thresholdDate:yyyy-MM-dd}' LIMIT 3"
                );
                if (dt.Rows.Count == 0)
                {
                    //panelNoData4.Show();
                    return;
                }
                //panelNoData4.Hide();
                gridUpcomingExpiring.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading Expiring Stock Table: " + ex.Message);
            }
        }
        private void loadChartData()
        {
            try
            {
                // Fetch data from your database
                DataTable dt = beverages.GetData("SELECT beverageStock, dateCreated FROM tblbeverages");

                if (dt.Rows.Count == 0)
                {
                    chartStockLevel.Hide();
                    panelNoData1.Show();
                    return;
                }

                chartStockLevel.Show();
                panelNoData1.Hide();

                // Convert rows into a list for easier processing
                var records = dt.AsEnumerable()
                    .Select(row => new
                    {
                        DateCreated = Convert.ToDateTime(row["dateCreated"]),
                        Stock = Convert.ToInt32(row["beverageStock"])
                    })
                    .ToList();

                // Group by week number (based on real date)
                var grouped = records
                    .GroupBy(r => System.Globalization.CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(
                        r.DateCreated,
                        System.Globalization.CalendarWeekRule.FirstFourDayWeek,
                        DayOfWeek.Monday))
                    .Select(g => new
                    {
                        WeekNumber = g.Key,
                        StartDate = g.Min(x => x.DateCreated).ToString("MMM dd"),
                        EndDate = g.Max(x => x.DateCreated).ToString("MMM dd"),
                        TotalStock = g.Sum(x => x.Stock)
                    })
                    .OrderBy(x => x.WeekNumber)
                    .ToList();

                // Clear chart before adding new data
                chartStockLevel.Series.Clear();
                chartStockLevel.Series.Add("Stock");
                chartStockLevel.Series["Stock"].ChartType = SeriesChartType.Column;

                // Add grouped weekly totals to chart
                foreach (var week in grouped)
                {
                    string label = $"Week {week.WeekNumber}\n({week.StartDate} - {week.EndDate})";
                    chartStockLevel.Series["Stock"].Points.AddXY(label, week.TotalStock);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        //CHARTS (PIE CHART)
        private void loadTop5ConsumedPieChart()
        {
            try
            {
                // Fetch transactions excluding STOCK-IN
                DataTable dt = beverages.GetData(
                    "SELECT transactionid, transactionname, quantity, note FROM tbltransactions " +
                    "WHERE transactiontype NOT LIKE '%STOCK-IN%'");

                if (dt.Rows.Count == 0)
                {
                    chartTopConsumed.Hide();
                    panelNoData2.Show();
                    return;
                }

                chartTopConsumed.Show();
                panelNoData2.Hide();

                // Group by beverage and sum quantity
                var topConsumed = dt.AsEnumerable()
                    .GroupBy(r => r.Field<string>("transactionname"))
                    .Select(g => new
                    {
                        Beverage = g.Key,
                        TotalConsumed = g.Sum(r => Convert.ToInt32(r["quantity"]))
                    })
                    .OrderByDescending(x => x.TotalConsumed)
                    .Take(5)
                    .ToList();

                // Clear previous chart
                chartTopConsumed.Series.Clear();
                chartTopConsumed.Series.Add("Consumed");
                var series = chartTopConsumed.Series["Consumed"];
                series.ChartType = SeriesChartType.Pie;

                int totalQuantity = topConsumed.Sum(x => x.TotalConsumed);

                // Add points with percentage inside slice and name in legend
                foreach (var item in topConsumed)
                {
                    double percent = (double)item.TotalConsumed / totalQuantity * 100;
                    series.Points.AddXY(item.Beverage, item.TotalConsumed);
                    int pointIndex = series.Points.Count - 1;

                    // Label inside the slice → percentage only
                    series.Points[pointIndex].Label = $"{percent:F1}%";
                    series.Points[pointIndex].LabelForeColor = Color.White; // white text
                    series.Points[pointIndex].Font = new Font("Segoe UI", 10, FontStyle.Bold); // bold

                    // Legend text → beverage name only
                    series.Points[pointIndex].LegendText = item.Beverage;
                }

                // Show legend
                chartTopConsumed.Legends[0].Enabled = true;

                // Ensure labels appear inside slices
                series["PieLabelStyle"] = "Inside";
                series.IsValueShownAsLabel = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading Top 5 Consumed Pie Chart: " + ex.Message);
            }
        }




    }
}
