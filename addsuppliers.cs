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
    public partial class addsuppliers : Form
    {
        Class1 beverages = new Class1("127.0.0.1", "desktop-inventory", "zack", "santos");
        private suppliersform parentform;
        private string username;
        private int errorcount;

        public addsuppliers(suppliersform parentform, string username)
        {
            InitializeComponent();
            this.parentform = parentform;
            this.username = username;
            txtSupplierID.Text = "S" + DateTime.Now.ToString("yyyyMMddHHmmss");
            txtSupplierID.ReadOnly = true;
        }
        private void txtContactNumber_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
                return;
            }
        }
        private void btnsave_Click(object sender, EventArgs e)
        {
            errorcount = 0;
            errorProvider1.Clear();
            if (string.IsNullOrEmpty(txtSupplierID.Text))
            {
                errorProvider1.SetError(txtSupplierID, "Supplier ID is empty.");
                errorcount++;
            }
            if (string.IsNullOrEmpty(txtSupplierName.Text))
            {
                errorProvider1.SetError(txtSupplierName, "Supplier Name is empty.");
                errorcount++;
            }
            if (string.IsNullOrEmpty(txtContactPerson.Text))
            {
                errorProvider1.SetError(txtContactPerson, "Contact Person is empty.");
                errorcount++;
            }

            if (string.IsNullOrEmpty(txtContactNumber.Text))
            {
                errorProvider1.SetError(txtContactNumber, "Contact Number is empty.");
                errorcount++;
            }
            if (string.IsNullOrEmpty(txtaddress.Text))
            {
                errorProvider1.SetError(txtContactNumber, "Address is empty.");
                errorcount++;
            }
            if (errorcount > 0)
            {
                return;
            }
            try
            {
                DialogResult dr = MessageBox.Show("Are you sure you want to add this supplier?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dr == DialogResult.Yes)
                {
                    beverages.executeSQL("INSERT INTO tblsuppliers (supplierid, suppliername, contactperson, contactnumber, address, createdby, datecreated) VALUES ('"
                        + txtSupplierID.Text + "' , '" + txtSupplierName.Text + "' , '" + txtContactPerson.Text + "' , '" + txtContactNumber.Text + "' , '"
                        + txtaddress.Text + "' , '" + username + "' , '" + DateTime.Now.ToString("yyyy-MM-dd") + "')");
                    if (beverages.rowAffected > 0)
                    {
                        MessageBox.Show("New supplier is added.", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        suppliersform suppliersform = (suppliersform)this.Owner;
                        if (suppliersform != null)
                        {
                            suppliersform.suppliersform_Load(sender, e);
                        }
                        parentform.loadsuppliers();
                        this.Close();
                    }
                }
            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message, "ERROR on adding new supplier", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtaddress_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                btnsave_Click(sender, e);
            }
        }

        private void btncancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
