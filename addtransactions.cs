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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace V2_BEVERAGE_INVENTORY_FOR_DESKTOP
{
    public partial class addtransactions : Form
    {
        Class1 transactions = new Class1("127.0.0.1", "desktop-inventory", "zack", "santos");
        private transactionsform parentform;
        private string username;
        private int errorcount, quantity=0;
        public addtransactions(transactionsform parent, string username)
        {
            InitializeComponent();
            this.parentform = parent;
            this.username = username;
            txtquantity.Text = quantity.ToString();
            txtTransactionID.Text = "T" + DateTime.Now.ToString("yyyyMMddHHmmss");
            txtTransactionID.ReadOnly = true;
            this.Select();
        }
        //LOAD
        private void addtransactions_Load(object sender, EventArgs e)
        {
            try
            {
                // Fetch all usernames from your table
                DataTable dt = transactions.GetData("SELECT username, usertype FROM tblaccounts");

                // Clear old items just in case
                cmbHandledBy.Items.Clear();

                // Loop through and add usernames to the ComboBox
                foreach (DataRow row in dt.Rows)
                {
                    cmbHandledBy.Items.Add(row["username"].ToString()+" - "+row["usertype"].ToString());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error loading users", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbHandledBy_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
                return;
            }
        }
        private void txtnote_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                btnsave_Click(sender, e);
            }
        }
        //BUTTONS
        private void btnQuantityUp_Click(object sender, EventArgs e)
        {
            quantity++;
            txtquantity.Text = quantity.ToString();
        }

        private void btnQuantityDown_Click(object sender, EventArgs e)
        {
            if (quantity > 0)
            {
                quantity--;
            }
            txtquantity.Text = quantity.ToString();
        }
        private void btncancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtquantity_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
                return;
            }
        }
        //INPUTS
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
            try
            {
                DialogResult dr = MessageBox.Show("Are you sure you want to add this transaction?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dr == DialogResult.Yes)
                {
                    transactions.executeSQL("INSERT INTO tbltransactions (transactionid, transactiontype, transactionname, quantity, date, handledby, note, createdby, datecreated) VALUES ('"
                        + txtTransactionID.Text + "' , '" + cmbtype.SelectedItem.ToString() + "' , '" + txtTransactionName.Text + "' , '" + quantity + "' , '"
                        + DateTime.Now.ToString("yyyy-MM-dd") + "' , '" + cmbHandledBy.SelectedItem.ToString() + "' , '" + txtnote.Text + "' , '" + username + "' , '" + DateTime.Now.ToString("yyyy-MM-dd") + "')");
                    if (transactions.rowAffected > 0)
                    {
                        MessageBox.Show("New transaction is added.", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                MessageBox.Show(error.Message, "ERROR on adding new transaction", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        
        
    }
}
