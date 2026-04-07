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
    public partial class transactionsform : Form
    {
        addtransactions addtransactions;
        edittransactions edittransactions;
        Class1 transactions = new Class1("127.0.0.1", "desktop-inventory", "zack", "santos");
        private string username;
        private int row;
        public transactionsform(string username)
        {
            InitializeComponent();
            this.username = username;
            panelNoData1.Hide();
        }
        //LOAD
        public void loadtransactions()
        {
            Class1 db = new Class1("127.0.0.1", "desktop-inventory", "zack", "santos");
            DataTable dt = db.GetData("SELECT transactionid, transactiontype, transactionname, quantity, date, handledby, note FROM tbltransactions ORDER BY transactionname");
            if (dt == null || dt.Rows.Count == 0)
            {
                panelNoData1.Show();
                return;
            }

            panelNoData1.Hide();
            dt.Columns["transactionid"].ColumnName = "ID";
            dt.Columns["transactiontype"].ColumnName = "Type";
            dt.Columns["transactionname"].ColumnName = "Beverage Name";
            dt.Columns["quantity"].ColumnName = "Quantity";
            dt.Columns["date"].ColumnName = "Date";
            dt.Columns["handledby"].ColumnName = "Handled By";
            dt.Columns["note"].ColumnName = "Note";

            gridtransactions.DataSource = dt;
        }
        public void transactionsform_Load(object sender, EventArgs e)
        {
            try
            {
                loadtransactions();
            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message, "ERROR on transactionsform_Load", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void gridtransactions_CellContentClick(object sender, DataGridViewCellEventArgs e)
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
                DataTable dt = transactions.GetData("SELECT transactionid, transactiontype, transactionname, quantity, date, handledby, note FROM tbltransactions WHERE transactionname LIKE '%" + txtsearch.Text +
                    "%' " + "OR handledby LIKE '%" + txtsearch.Text + "%' ORDER BY transactionname");

                dt.Columns["transactionid"].ColumnName = "ID";
                dt.Columns["transactiontype"].ColumnName = "Type";
                dt.Columns["transactionname"].ColumnName = "Beverage Name";
                dt.Columns["quantity"].ColumnName = "Quantity";
                dt.Columns["date"].ColumnName = "Date";
                dt.Columns["handledby"].ColumnName = "Handled By";
                dt.Columns["note"].ColumnName = "Note";

                gridtransactions.DataSource = dt;
            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message, "btnsearch_Click", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnadd_Click(object sender, EventArgs e)
        {
            if (addtransactions == null || addtransactions.IsDisposed)
            {
                addtransactions = new addtransactions(this, username);
                addtransactions.Show();
            }
            else
            {
                addtransactions.BringToFront();
            }
        }

        private void btnedit_Click(object sender, EventArgs e)
        {
            DataTable dt = transactions.GetData("SELECT transactionid, transactiontype, transactionname, quantity, date, handledby, note FROM tbltransactions");
            if (gridtransactions.Rows.Count == 0 || dt.Rows.Count == 0)
            {
                MessageBox.Show("No transaction to edit.", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (edittransactions == null || edittransactions.IsDisposed)
            {
                string edit_transaction_id = gridtransactions.Rows[row].Cells[0].Value.ToString();
                string edit_transaction_type = gridtransactions.Rows[row].Cells[1].Value.ToString();
                string edit_transaction_name = gridtransactions.Rows[row].Cells[2].Value.ToString();
                string edit_quantity = gridtransactions.Rows[row].Cells[3].Value.ToString();
                string date = gridtransactions.Rows[row].Cells[4].Value.ToString();
                string edit_handledby = gridtransactions.Rows[row].Cells[5].Value.ToString();
                string edit_note = gridtransactions.Rows[row].Cells[6].Value.ToString();
                edittransactions = new edittransactions(this, edit_transaction_id, edit_transaction_type, edit_transaction_name, edit_quantity, date, edit_handledby, edit_note, username);

                edittransactions.Show();
            }
            else
            {
                edittransactions.BringToFront();
            }
        }

        private void btnrefresh_Click(object sender, EventArgs e)
        {
            loadtransactions();
        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            DataTable dt = transactions.GetData("SELECT transactionid, transactiontype, transactionname, quantity, date, handledby, note FROM tbltransactions");
            if (gridtransactions.Rows.Count == 0 || dt.Rows.Count == 0)
            {
                MessageBox.Show("No transaction to delete.", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            //DELETE
            try
            {
                //Delete beverage
                DialogResult dr = MessageBox.Show("Are you sure you want to delete this beverage?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dr == DialogResult.Yes)
                {
                    transactions.executeSQL("DELETE FROM tbltransactions WHERE transactionid = '" + gridtransactions.Rows[row].Cells[0].Value.ToString() + "'");
                    if (transactions.rowAffected > 0)
                    {
                        MessageBox.Show("Transaction deleted.", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        transactions.executeSQL("INSERT tbllogs (datelog, timelog, action, module, performedto, performedby) VALUES ('" + DateTime.Now.ToString("dd/MM/yyyy") + "' , '" +
                            DateTime.Now.ToShortDateString() + "' , 'DELETE' , 'TRANSACTION SECTION', '" + gridtransactions.Rows[row].Cells[0].Value.ToString() + "' , '" + username + "')");
                        loadtransactions();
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
