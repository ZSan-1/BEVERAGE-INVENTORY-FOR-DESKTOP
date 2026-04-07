using INVENTORY_MANAGEMENT_SYSTEM_FOR_CANTEEN_BEVERAGES;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace V2_BEVERAGE_INVENTORY_FOR_DESKTOP
{
    public partial class inventoryform : Form
    {
        addbeverages addbeverages;
        editbeverages editbeverages;
        Class1 beverages = new Class1("127.0.0.1", "desktop-inventory", "zack", "santos");
        private string username;
        private int row;
        public inventoryform(string username)
        {
            InitializeComponent();
            this.username = username;
            panelNoData1.Hide();
        }
        //LOAD
        public void loadinventory()
        {
            Class1 db = new Class1("127.0.0.1", "desktop-inventory", "zack", "santos");
            DataTable dt = db.GetData("SELECT beverageid, beveragename, beveragecategory, beveragestock, beverageminstock, expirydate FROM tblbeverages");

            if (dt == null || dt.Rows.Count == 0)
            {
                panelNoData1.Show();
                return;
            }
            panelNoData1.Hide();
            dt.Columns["beverageid"].ColumnName = "ID";
            dt.Columns["beveragename"].ColumnName = "Name";
            dt.Columns["beveragecategory"].ColumnName = "Category";
            dt.Columns["beveragestock"].ColumnName = "Stock";
            dt.Columns["beverageminstock"].ColumnName = "Minimum Stock";
            dt.Columns["expirydate"].ColumnName = "Expiry Date";

            gridBeverageInventory.DataSource = dt;
        }
        public void inventoryform_Load(object sender, EventArgs e)
        {
            try
            {
                loadinventory();
            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message, "ERROR on inventoryform_Load", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void gridBeverageInventory_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                row = (int)e.RowIndex;
            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message, "ERROR on dataGridView1_CellClick", MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        private void txtsearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                btnsearch_Click(sender, e);
            }
        }
        //BUTTONS

        private void btnsearch_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = beverages.GetData("SELECT beverageid, beveragename, beveragecategory, beveragestock, beverageminstock, expirydate FROM tblbeverages WHERE beveragename LIKE '%" + txtsearch.Text +
                    "%' " + "OR beveragecategory LIKE '%" + txtsearch.Text + "%' ORDER BY beveragename");

                dt.Columns["beverageid"].ColumnName = "ID";
                dt.Columns["beveragename"].ColumnName = "Name";
                dt.Columns["beveragecategory"].ColumnName = "Category";
                dt.Columns["beveragestock"].ColumnName = "Stock";
                dt.Columns["beverageminstock"].ColumnName = "Minimum Stock";
                dt.Columns["expirydate"].ColumnName = "Expiry Date";

                gridBeverageInventory.DataSource = dt;
            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message, "btnsearch_Click", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnadd_Click(object sender, EventArgs e)
        {
            if (addbeverages == null || addbeverages.IsDisposed)
            {
                addbeverages = new addbeverages(this, username);
                addbeverages.Show();
            }
            else
            {
                addbeverages.BringToFront();
            }
        }
        private void btnrefresh_Click(object sender, EventArgs e)
        {
            loadinventory();
        }

        private void btnedit_Click(object sender, EventArgs e)
        {
            DataTable dt = beverages.GetData("SELECT beverageid, beveragename, beveragecategory, beveragestock, beverageminstock, expirydate FROM tblbeverages");
            if (gridBeverageInventory.Rows.Count == 0 || dt.Rows.Count == 0)
            {
                MessageBox.Show("No beverages to edit.", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (editbeverages == null || editbeverages.IsDisposed)
            {
                string edit_beverage_id = gridBeverageInventory.Rows[row].Cells[0].Value.ToString();
                string edit_beverage_name = gridBeverageInventory.Rows[row].Cells[1].Value.ToString();
                string edit_beverage_category = gridBeverageInventory.Rows[row].Cells[2].Value.ToString();
                int edit_beverage_stock = int.Parse(gridBeverageInventory.Rows[row].Cells[3].Value.ToString());
                int edit_beverage_minstock = int.Parse(gridBeverageInventory.Rows[row].Cells[4].Value.ToString());
                string edit_expiry_date = gridBeverageInventory.Rows[row].Cells[5].Value.ToString();
                editbeverages editbeverages = new editbeverages(this, edit_beverage_id, edit_beverage_name, edit_beverage_category, edit_beverage_stock, edit_beverage_minstock, edit_expiry_date, username);
                editbeverages.Show();
            }
            else
            {
                editbeverages.BringToFront();
            }
        }
        private void btndelete_Click(object sender, EventArgs e)
        {
            DataTable dt = beverages.GetData("SELECT beverageid, beveragename, beveragecategory, beveragestock, beverageminstock, expirydate FROM tblbeverages");
            if (gridBeverageInventory.Rows.Count == 0 || dt.Rows.Count == 0)
            {
                MessageBox.Show("No beverage to delete.", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            //DELETE
            try
            {
                //Delete beverage
                DialogResult dr = MessageBox.Show("Are you sure you want to delete this beverage?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dr == DialogResult.Yes)
                {
                    beverages.executeSQL("DELETE FROM tblbeverages WHERE beverageid = '" + gridBeverageInventory.Rows[row].Cells[0].Value.ToString() + "'");
                    if (beverages.rowAffected > 0)
                    {
                        MessageBox.Show("Beverage deleted.", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        beverages.executeSQL("INSERT tbllogs (datelog, timelog, action, module, performedto, performedby) VALUES ('" + DateTime.Now.ToString("dd/MM/yyyy") + "' , '" +
                            DateTime.Now.ToShortDateString() + "' , 'DELETE' , 'BEVERAGE SECTION', '" + gridBeverageInventory.Rows[row].Cells[0].Value.ToString() + "' , '" + username + "')");
                        loadinventory();
                    }
                }
            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message, "ERROR on btndelete_Click", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
