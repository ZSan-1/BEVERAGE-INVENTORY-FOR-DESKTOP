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
    public partial class suppliersform : Form
    {
        addsuppliers addsuppliers;
        editsuppliers editsuppliers;
        Class1 suppliers = new Class1("127.0.0.1", "desktop-inventory", "zack", "santos");
        private string username;
        private int row;
        public suppliersform(string username)
        {
            InitializeComponent();
            this.username = username;
            panelNoData1.Hide();
        }
        //LOAD
        public void loadsuppliers()
        {
            Class1 db = new Class1("127.0.0.1", "desktop-inventory", "zack", "santos");
            DataTable dt = db.GetData("SELECT supplierid, suppliername, contactperson, contactnumber, address FROM tblsuppliers");

            if (dt == null || dt.Rows.Count == 0)
            {
                panelNoData1.Show();
                return;
            }
            panelNoData1.Hide();
            dt.Columns["supplierid"].ColumnName = "ID";
            dt.Columns["suppliername"].ColumnName = "Name";
            dt.Columns["contactperson"].ColumnName = "Contact Person";
            dt.Columns["contactnumber"].ColumnName = "Contact No.";
            dt.Columns["address"].ColumnName = "Address";

            gridsuppliers.DataSource = dt;
        }
        public void suppliersform_Load(object sender, EventArgs e)
        {
            try
            {
                loadsuppliers();
            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message, "ERROR on supplierform_Load", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void gridsuppliers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                row = (int)e.RowIndex;
                
            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message, "ERROR on gridsuppliers_CellContentClick", MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        //BUTTONS
        private void txtsearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                btnsearch_Click(sender, e);
            }
        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = suppliers.GetData("SELECT supplierid, suppliername, contactperson, contactnumber, address FROM tblsuppliers WHERE suppliername LIKE '%" + txtsearch.Text +
                    "%' " + "OR contactperson LIKE '%" + txtsearch.Text + "%' ORDER BY suppliername");

                dt.Columns["supplierid"].ColumnName = "ID";
                dt.Columns["suppliername"].ColumnName = "Name";
                dt.Columns["contactperson"].ColumnName = "Contact Person";
                dt.Columns["contactnumber"].ColumnName = "Contact No.";
                dt.Columns["address"].ColumnName = "Address";

                gridsuppliers.DataSource = dt;
            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message, "btnsearch_Click", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        //BUTTONS
        private void btnadd_Click(object sender, EventArgs e)
        {
            if (addsuppliers == null || addsuppliers.IsDisposed)
            {
                addsuppliers = new addsuppliers(this, username);
                addsuppliers.Show();
            }
            else
            {
                addsuppliers.BringToFront();
            }
        }

        private void btnedit_Click(object sender, EventArgs e)
        {
            Class1 db = new Class1("127.0.0.1", "desktop-inventory", "zack", "santos");
            DataTable dt = db.GetData("SELECT supplierid, suppliername, contactperson, contactnumber, address FROM tblsuppliers");
            if (gridsuppliers.Rows.Count == 0 || dt.Rows.Count == 0)
            {
                MessageBox.Show("No suppliers to edit.", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (editsuppliers == null || editsuppliers.IsDisposed)
            {
                string supplierid = gridsuppliers.Rows[row].Cells[0].Value.ToString();
                string suppliername = gridsuppliers.Rows[row].Cells[1].Value.ToString();
                string contactperson = gridsuppliers.Rows[row].Cells[2].Value.ToString();
                string contactnumber = gridsuppliers.Rows[row].Cells[3].Value.ToString();
                string address = gridsuppliers.Rows[row].Cells[4].Value.ToString();

                editsuppliers = new editsuppliers(this, supplierid, suppliername, contactperson, contactnumber, address, username);
                editsuppliers.Show();
            }
            else
            {
                editsuppliers.BringToFront();
            }
        }

        private void btnrefresh_Click(object sender, EventArgs e)
        {
            loadsuppliers();
        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            DataTable dt = suppliers.GetData("SELECT supplierid, suppliername, contactperson, contactnumber, address FROM tblsuppliers");
            if (gridsuppliers.Rows.Count == 0 || dt.Rows.Count == 0)
            {
                MessageBox.Show("No supplier to delete.", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            //DELETE
            try
            {
                //Delete supplier
                DialogResult dr = MessageBox.Show("Are you sure you want to delete this supplier?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dr == DialogResult.Yes)
                {
                    suppliers.executeSQL("DELETE FROM tblsuppliers WHERE supplierid = '" + gridsuppliers.Rows[row].Cells[0].Value.ToString() + "'");
                    if (suppliers.rowAffected > 0)
                    {
                        MessageBox.Show("Supplier deleted.", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        suppliers.executeSQL("INSERT tbllogs (datelog, timelog, action, module, performedto, performedby) VALUES ('" + DateTime.Now.ToString("dd/MM/yyyy") + "' , '" +
                            DateTime.Now.ToShortDateString() + "' , 'DELETE' , 'SUPPLIER SECTION', '" + gridsuppliers.Rows[row].Cells[0].Value.ToString() + "' , '" + username + "')");
                        loadsuppliers();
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
