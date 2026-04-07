using INVENTORY_MANAGEMENT_SYSTEM_FOR_CANTEEN_BEVERAGES;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Excel = Microsoft.Office.Interop.Excel;


namespace V2_BEVERAGE_INVENTORY_FOR_DESKTOP
{

    public partial class reportsform : Form
    {
        Class1 db = new Class1("127.0.0.1", "desktop-inventory", "zack", "santos");

        private string username;
        private int row;
        private PrintDocument printDoc = new PrintDocument();
        private int currentRowIndex = 0;
        private DataGridView currentGrid;
        private List<DataGridView> gridsToPrint;
        public reportsform(string username)
        {
            InitializeComponent();
            this.username = username;
            //panelNoData1.Hide();
            //panelNoData2.Hide();
            //panelNoData3.Hide();
        }
        //LOAD
        private void reportsform_Load(object sender, EventArgs e)
        {
            loadWeeklyReport();
            loadExpiryReport();
            loadLowStockReport();
        }
        private void loadWeeklyReport()
        {
            try
            {
                DataTable dt = db.GetData("SELECT beverageStock, dateCreated FROM tblbeverages");

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("No data available.", "Report", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var records = dt.AsEnumerable()
                    .Select(row => new
                    {
                        DateCreated = Convert.ToDateTime(row["dateCreated"]),
                        Stock = Convert.ToInt32(row["beverageStock"])
                    })
                    .ToList();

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

                // Create a DataTable for displaying in DataGridView
                DataTable weeklyTable = new DataTable();
                weeklyTable.Columns.Add("Week Number", typeof(string));
                weeklyTable.Columns.Add("Date Range", typeof(string));
                weeklyTable.Columns.Add("Total Stock", typeof(int));

                foreach (var week in grouped)
                {
                    weeklyTable.Rows.Add(
                        $"Week {week.WeekNumber}",
                        $"{week.StartDate} - {week.EndDate}",
                        week.TotalStock
                    );
                }

                // Bind to DataGridView (for example: dgvWeeklyReport)
                gridStockLevel.DataSource = weeklyTable;
                gridStockLevel.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        private void loadExpiryReport()
        {
            try
            {
                // Fetch beverage name and expiry date
                DataTable dt = db.GetData("SELECT beverageName, ExpiryDate FROM tblbeverages");

                // Optional: Filter only items expiring within next 7 days
                DateTime today = DateTime.Today;
                DateTime threshold = today.AddDays(7);

                var expiringSoon = dt.AsEnumerable()
                    .Where(r => DateTime.TryParse(r["ExpiryDate"].ToString(), out DateTime expDate)
                                && expDate <= threshold)
                    .Select(r => new
                    {
                        Beverage = r["beverageName"].ToString(),
                        ExpiryDate = DateTime.Parse(r["ExpiryDate"].ToString()).ToString("yyyy-MM-dd")
                    })
                    .ToList();

                // Bind to a DataGridView (example)
                gridexpiry.DataSource = expiringSoon;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error fetching expiry report", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        private void loadLowStockReport()
        {
            try
            {
                // Fetch low stock beverages
                DataTable dt = db.GetData("SELECT beverageName, beverageStock FROM tblbeverages WHERE beverageStock <= beverageMinStock");

                gridLowStock.DataSource = dt;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error fetching low stock report", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        // Method to export multiple DataGridViews
        private void ExportGridsToPDF(string filePath)
        {
            try
            {
                // Create PDF document
                Document pdfDoc = new Document(PageSize.A4, 25, 25, 30, 30);
                PdfWriter.GetInstance(pdfDoc, new FileStream(filePath, FileMode.Create));
                pdfDoc.Open();

                // Add a title
                Paragraph title = new Paragraph("Beverage Inventory Report", FontFactory.GetFont("Arial", BaseFont.CP1252, BaseFont.EMBEDDED, 16, 1, BaseColor.BLACK));

                title.Alignment = Element.ALIGN_CENTER;
                pdfDoc.Add(title);
                pdfDoc.Add(new Paragraph("\n")); // spacing

                // Helper to add DataGridView
                void AddDataGridToPDF(DataGridView dgv, string tableTitle)
                {
                    if (dgv.Rows.Count == 0) return;

                    pdfDoc.Add(new Paragraph(tableTitle, FontFactory.GetFont("Arial", BaseFont.CP1252, BaseFont.EMBEDDED, 16, 1, BaseColor.BLACK)));
                    PdfPTable pdfTable = new PdfPTable(dgv.Columns.Count);
                    pdfTable.WidthPercentage = 100;

                    // Add headers
                    foreach (DataGridViewColumn column in dgv.Columns)
                    {
                        PdfPCell cell = new PdfPCell(new Phrase(column.HeaderText))
                        {
                            BackgroundColor = BaseColor.LIGHT_GRAY,
                            HorizontalAlignment = Element.ALIGN_CENTER,
                            PaddingBottom = 8f
                        };
                        pdfTable.AddCell(cell);
                    }

                    // Add rows
                    foreach (DataGridViewRow row in dgv.Rows)
                    {
                        if (!row.IsNewRow)
                        {
                            foreach (DataGridViewCell cell in row.Cells)
                            {
                                pdfTable.AddCell(new Phrase(cell.Value?.ToString() ?? ""));
                            }
                        }
                    }

                    pdfDoc.Add(pdfTable);
                    pdfDoc.Add(new Paragraph("\n")); // spacing
                    Paragraph p = new Paragraph();
                    p.Add(Chunk.NEWLINE);   // adds a line break
                    p.Add(new Chunk(""));    // empty line (optional extra space)
                }

                // Add each table
                AddDataGridToPDF(gridStockLevel, "Low Stock Beverages");
                AddDataGridToPDF(gridexpiry, "Expiring Soon Beverages");
                AddDataGridToPDF(gridLowStock, "Current Stock Report");

                pdfDoc.Close();

                MessageBox.Show("PDF exported successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error exporting PDF: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void ExportGridsToExcel()
        {
            try
            {
                Excel.Application xlApp = new Excel.Application();
                if (xlApp == null)
                {
                    MessageBox.Show("Excel is not properly installed!");
                    return;
                }

                Excel.Workbook xlWorkBook = xlApp.Workbooks.Add();
                Excel.Worksheet xlWorkSheet = (Excel.Worksheet)xlWorkBook.Sheets[1];

                // Add title at top
                string reportTitle = "Beverage Inventory Report";
                xlWorkSheet.Cells[1, 1] = reportTitle;

                // Determine max columns among all grids
                int colCount = Math.Max(gridStockLevel.Columns.Count,
                                Math.Max(gridexpiry.Columns.Count, gridLowStock.Columns.Count));

                // Merge cells for title and format
                Excel.Range titleRange = xlWorkSheet.Range[xlWorkSheet.Cells[1, 1], xlWorkSheet.Cells[1, colCount]];
                titleRange.Merge();
                titleRange.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
                titleRange.Font.Bold = true;
                titleRange.Font.Size = 16;

                int currentRow = 3; // start writing tables from row 3

                // Helper to export a grid
                void ExportGrid(DataGridView dgv, string tableTitle)
                {
                    if (dgv.Rows.Count == 0) return;

                    // Add table header
                    xlWorkSheet.Cells[currentRow, 1] = tableTitle;
                    Excel.Range tableTitleRange = xlWorkSheet.Range[xlWorkSheet.Cells[currentRow, 1], xlWorkSheet.Cells[currentRow, dgv.Columns.Count]];
                    tableTitleRange.Merge();
                    tableTitleRange.Font.Bold = true;
                    tableTitleRange.Font.Size = 12;
                    tableTitleRange.HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft;
                    currentRow++;

                    // Add column headers
                    for (int i = 0; i < dgv.Columns.Count; i++)
                    {
                        xlWorkSheet.Cells[currentRow, i + 1] = dgv.Columns[i].HeaderText;
                        Excel.Range headerCell = (Excel.Range)xlWorkSheet.Cells[currentRow, i + 1];
                        headerCell.Font.Bold = true;
                        headerCell.Interior.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.LightGray);
                    }
                    currentRow++;

                    // Add rows
                    foreach (DataGridViewRow row in dgv.Rows)
                    {
                        if (!row.IsNewRow)
                        {
                            for (int i = 0; i < dgv.Columns.Count; i++)
                            {
                                xlWorkSheet.Cells[currentRow, i + 1] = row.Cells[i].Value?.ToString() ?? "";
                            }
                            currentRow++;
                        }
                    }

                    // Add some spacing before next table
                    currentRow++;
                }

                // Export each DataGridView
                ExportGrid(gridStockLevel, "Low Stock Beverages");
                ExportGrid(gridexpiry, "Expiring Soon Beverages");
                ExportGrid(gridLowStock, "Current Stock Report");

                // Auto-fit columns
                xlWorkSheet.Columns.AutoFit();

                // Save the file
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "Excel files (*.xlsx)|*.xlsx";
                sfd.FileName = "BeverageReport.xlsx";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    xlWorkBook.SaveAs(sfd.FileName);
                    MessageBox.Show("Excel exported successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                // Cleanup
                xlWorkBook.Close(false);
                xlApp.Quit();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error exporting to Excel: " + ex.Message);
            }
        }
        private void PrintReport()
        {
            gridsToPrint = new List<DataGridView> { gridStockLevel, gridexpiry, gridLowStock };

            PrintPreviewDialog preview = new PrintPreviewDialog();
            printDoc.PrintPage += PrintDoc_PrintPage;
            preview.Document = printDoc;
            preview.ShowDialog();
            preview.ShowIcon = true;
        }
        private void PrintDoc_PrintPage(object sender, PrintPageEventArgs e)
        {
            float yPos = 50; // start position
            float leftMargin = e.MarginBounds.Left;
            float topMargin = e.MarginBounds.Top;
            float rowHeight = 0;

            System.Drawing.Font titleFont = new System.Drawing.Font("Arial", 16, FontStyle.Bold);
            System.Drawing.Font headerFont = new System.Drawing.Font("Arial", 12, FontStyle.Bold);
            System.Drawing.Font cellFont = new System.Drawing.Font("Arial", 10);

            // Print the main title
            e.Graphics.DrawString("Beverage Inventory Report", titleFont, Brushes.Black, leftMargin, yPos);
            yPos += titleFont.GetHeight(e.Graphics) + 20;

            foreach (var dgv in gridsToPrint)
            {
                currentGrid = dgv;
                currentRowIndex = 0;

                // Table title
                e.Graphics.DrawString(GetGridTitle(dgv), headerFont, Brushes.Black, leftMargin, yPos);
                yPos += headerFont.GetHeight(e.Graphics) + 5;

                // Column headers
                float xPos = leftMargin;
                for (int i = 0; i < dgv.Columns.Count; i++)
                {
                    string header = dgv.Columns[i].HeaderText;
                    e.Graphics.DrawString(header, headerFont, Brushes.Black, xPos, yPos);
                    xPos += dgv.Columns[i].Width + 10; // simple column spacing
                }
                yPos += headerFont.GetHeight(e.Graphics) + 5;

                // Rows
                for (int i = 0; i < dgv.Rows.Count; i++)
                {
                    if (dgv.Rows[i].IsNewRow) continue;
                    xPos = leftMargin;
                    for (int j = 0; j < dgv.Columns.Count; j++)
                    {
                        string value = dgv.Rows[i].Cells[j].Value?.ToString() ?? "";
                        e.Graphics.DrawString(value, cellFont, Brushes.Black, xPos, yPos);
                        xPos += dgv.Columns[j].Width + 10;
                    }
                    yPos += cellFont.GetHeight(e.Graphics) + 5;

                    // Check if we need a new page
                    if (yPos > e.MarginBounds.Bottom)
                    {
                        e.HasMorePages = true;
                        return;
                    }
                }

                yPos += 20; // space before next table
            }

            e.HasMorePages = false;
        }

        private string GetGridTitle(DataGridView dgv)
        {
            if (dgv == gridStockLevel) return "Low Stock Beverages";
            if (dgv == gridexpiry) return "Expiring Soon Beverages";
            if (dgv == gridLowStock) return "Current Stock Report";
            return "";
        }
        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            ExportGridsToExcel();
        }

        private void btnPrintReport_Click(object sender, EventArgs e)
        {
            PrintReport();
        }
    }
}
