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

    public partial class editsuppliers : Form
    {
        Class1 suppliers = new Class1("127.0.0.1", "desktop-inventory", "zack", "santos");
        private string edit_supplierid, edit_suppliername, edit_contactperson, edit_contactnumber, edit_address, username;

        

        private int errorcount;

        private suppliersform parentform;
        public editsuppliers(suppliersform parent, string supplierid, string suppliername, string contactperson, string contactnumber, string address, string username)
        {
            InitializeComponent();
            parentform = parent;
            edit_supplierid = supplierid;
            edit_suppliername = suppliername;
            edit_contactperson = contactperson;
            edit_contactnumber = contactnumber;
            edit_address = address;
            this.username = username;
        }
        private void editsuppliers_Load(object sender, EventArgs e)
        {
            txtSupplierID.Text = edit_supplierid;
            txtSupplierName.Text = edit_suppliername;
            txtContactPerson.Text = edit_contactperson;
            txtContactNumber.Text = edit_contactnumber;
            txtaddress.Text = edit_address;
        }
        //UPDATE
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
                DialogResult dr = MessageBox.Show("Are you sure you want to update this supplier?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dr == DialogResult.Yes)
                {
                    suppliers.executeSQL("UPDATE tblsuppliers SET supplierid = '" + txtSupplierID.Text + "', suppliername = '" + txtSupplierName.Text + "', contactperson = '" + txtContactPerson.Text + "', contactnumber = '" +
                        txtContactNumber.Text + "', address = '" + txtaddress.Text + "', createdby = '" + username + "' WHERE supplierid = '" + edit_supplierid + "'");
                    if (suppliers.rowAffected > 0)
                    {
                        MessageBox.Show("Beverage updated.", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        suppliers.executeSQL("INSERT tbllogs (datelog, timelog, action, module, performedto, performedby) VALUES ('" + DateTime.Now.ToString("dd/MM/yyyy") + "' , '" + DateTime.Now.ToShortDateString() + "' , 'UPDATE' , 'SUPPLIER SECTION', '" + edit_supplierid + "' , '" + username + "')");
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
                MessageBox.Show(error.Message, "ERROR on btnsave_Click", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btncancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
