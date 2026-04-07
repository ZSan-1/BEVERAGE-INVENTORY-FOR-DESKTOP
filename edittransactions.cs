using INVENTORY_MANAGEMENT_SYSTEM_FOR_CANTEEN_BEVERAGES;
using System;
using System.Collections;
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
    public partial class edittransactions : Form
    {
        Class1 transactions = new Class1("127.0.0.1", "desktop-inventory", "zack", "santos");
        private string edit_transactionid, edit_transactiontype, edit_transactionname, edit_quantity, edit_handledby, edit_note;
        private string username;
        private int errorcount, quantity=0;
        private transactionsform parentform;

        public edittransactions(transactionsform parent, string edit_transactionid, string edit_transactiontype, string edit_transactionname, string edit_quantity, string date, string edit_handledby, string edit_note, string username)
        {
            InitializeComponent();
            this.parentform = parent;
            this.edit_transactionid = edit_transactionid;
            this.edit_transactiontype = edit_transactiontype;
            this.edit_transactionname = edit_transactionname;
            this.edit_quantity = edit_quantity;
            this.edit_handledby = edit_handledby;
            this.edit_note = edit_note;
            this.username = username;
            this.Select();
        }
        //LOAD
        private void edittransactions_Load(object sender, EventArgs e)
        {
            txtTransactionID.Text = edit_transactionid;
            switch (edit_transactiontype)
            {
                case "STOCK-IN":
                    cmbtype.SelectedIndex = 0;
                    break;
                case "STOCK-OUT":
                    cmbtype.SelectedIndex = 1;
                    break;
                default:
                    cmbtype.SelectedIndex = -1;
                    break;
            }
            txtTransactionName.Text = edit_transactionname;
            txtquantity.Text = edit_quantity;
            // Load user into cmbHandledBy
            try
            {
                // Fetch all usernames from your table
                DataTable dt = transactions.GetData("SELECT username, usertype FROM tblaccounts");

                // Clear old items just in case
                cmbHandledBy.Items.Clear();

                // Loop through and add usernames to the ComboBox
                foreach (DataRow row in dt.Rows)
                {
                    cmbHandledBy.Items.Add(row["username"].ToString() + " - " + row["usertype"].ToString());
                }
                // After loading, find the matching index for the selected user
                int selectedIndex = cmbHandledBy.FindString(edit_handledby);

                if (selectedIndex != -1)
                {
                    cmbHandledBy.SelectedIndex = selectedIndex;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error loading users into combobox", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            txtnote.Text = edit_note;
        }
        //UPDATE
        private void btnsave_Click(object sender, EventArgs e)
        {
            //VALIDATIONS
            errorcount = 0;
            errorProvider1.Clear();
            if (string.IsNullOrEmpty(txtTransactionID.Text))
            {
                errorProvider1.SetError(txtTransactionID, "Transaction ID is empty.");
                errorcount++;
            }
            if (cmbtype.SelectedIndex == -1)
            {
                errorProvider1.SetError(cmbtype, "Please select a beverage type.");
                errorcount++;
            }
            if (string.IsNullOrEmpty(txtTransactionName.Text))
            {
                errorProvider1.SetError(txtTransactionName, "Beverage name is empty.");
                errorcount++;
            }
            if (cmbHandledBy.SelectedIndex == -1)
            {
                errorProvider1.SetError(cmbHandledBy, "Please select a handler.");
                errorcount++;
            }
            if (errorcount > 0)
            {
                return;
            }
            quantity = int.Parse(txtquantity.Text);
            if (errorcount == 0)
            {
                try
                {
                    DialogResult dr = MessageBox.Show("Are you sure you want to update this transaction?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (dr == DialogResult.Yes)
                    {
                        transactions.executeSQL("UPDATE tbltransactions SET transactionid = '" + txtTransactionID.Text + "', transactiontype = '" + cmbtype.SelectedItem.ToString() + "', transactionname = '" + txtTransactionName.Text + "', quantity = '" 
                            + quantity + "', handledby = '" + cmbHandledBy.SelectedItem.ToString() + "', note = '" + txtnote.Text + "' WHERE transactionid = '" + edit_transactionid + "'");
                        if (transactions.rowAffected > 0)
                        {
                            MessageBox.Show("Transaction updated.", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            transactions.executeSQL("INSERT tbllogs (datelog, timelog, action, module, performedto, performedby) VALUES ('" + DateTime.Now.ToString("dd/MM/yyyy") + "' , '" + DateTime.Now.ToShortDateString() + "' , 'UPDATE' , " +
                                "'TRANSACTION SECTION', '" + edit_transactionid + "' , '" + username + "')");
                            transactionsform transactionsform = (transactionsform)this.Owner;
                            if (transactionsform != null)
                            {
                                transactionsform.transactionsform_Load(sender, e);
                            }
                            parentform.loadtransactions();
                            this.Close();
                        }
                    }
                }
                catch (Exception error)
                {
                    MessageBox.Show(error.Message, "btnsave_Click", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void btncancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
