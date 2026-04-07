using INVENTORY_MANAGEMENT_SYSTEM_FOR_CANTEEN_BEVERAGES;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace V2_BEVERAGE_INVENTORY_FOR_DESKTOP
{
    public partial class editbeverages : Form
    {
        Class1 beverages = new Class1("127.0.0.1", "desktop-inventory", "zack", "santos");
        private string edit_beverageid, edit_beveragename, edit_beveragecategory, edit_expirydate, expiredate;
        private int edit_beveragestock, edit_beverageminstock, errorcount, stock, minstock;
        private string username;
        private inventoryform parentform;
        public editbeverages(inventoryform parent, string edit_beverageid, string edit_beveragename, string edit_beveragecategory, int edit_beveragestock, int edit_beverageminstock, string edit_expirydate, string username)
        {
            InitializeComponent();
            this.parentform = parent;
            this.edit_beverageid = edit_beverageid;
            this.edit_beveragename = edit_beveragename;
            this.edit_beveragecategory = edit_beveragecategory;
            this.edit_beveragestock = edit_beveragestock;
            this.edit_beverageminstock = edit_beverageminstock;
            this.edit_expirydate = edit_expirydate;
            this.username = username;
        }
        //LOAD
        private void editbeverages_Load(object sender, EventArgs e)
        {
            txtBeverageID.Text = edit_beverageid;
            txtBeverageName.Text = edit_beveragename;
            txtBeverageCategory.Text = edit_beveragecategory;
            txtBeverageStock.Text = edit_beveragestock.ToString();
            txtBeverageMinStock.Text = edit_beverageminstock.ToString();
            dateExpireDate.Value = DateTime.Parse(edit_expirydate);
        }
        //UPDATE
        private void btnsave_Click(object sender, EventArgs e)
        {
            //VALIDATION
            errorcount = 0;
            errorProvider1.Clear();
            if (string.IsNullOrEmpty(txtBeverageID.Text))
            {
                errorProvider1.SetError(txtBeverageID, "Beverage ID is empty.");
                errorcount++;
            }
            if (string.IsNullOrEmpty(txtBeverageName.Text))
            {
                errorProvider1.SetError(txtBeverageName, "Beverage Name is empty.");
                errorcount++;
            }
            if (string.IsNullOrEmpty(txtBeverageCategory.Text))
            {
                errorProvider1.SetError(txtBeverageCategory, "Beverage Category is empty.");
                errorcount++;
            }
            if (errorcount > 0)
            {
                return;
            }
            if (errorcount == 0)
            {
                stock = int.Parse(txtBeverageStock.Text);
                minstock = int.Parse(txtBeverageMinStock.Text);
                expiredate = dateExpireDate.Value.ToString("yyyy-MM-dd");
                try
                {
                    DialogResult dr = MessageBox.Show("Are you sure you want to update this beverage?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (dr == DialogResult.Yes)
                    {
                        beverages.executeSQL("UPDATE tblbeverages SET beverageid = '" + txtBeverageID.Text + "', beveragename = '" + txtBeverageName.Text + "', beveragecategory = '" + txtBeverageCategory.Text + "', beveragestock = '" +
                            stock + "', beverageminstock = '" + minstock + "', expirydate = '" + expiredate + "', createdby = '" + username + "' WHERE beverageid = '" + edit_beverageid + "'");
                        if (beverages.rowAffected > 0)
                        {
                            MessageBox.Show("Beverage updated.", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            beverages.executeSQL("INSERT tbllogs (datelog, timelog, action, module, performedto, performedby) VALUES ('" + DateTime.Now.ToString("dd/MM/yyyy") + "' , '" + DateTime.Now.ToShortDateString() + "' , 'UPDATE' , 'EQUIPMENT MANAGEMENT', '" + edit_beverageid + "' , '" + username + "')");
                            inventoryform inventoryform = (inventoryform)this.Owner;
                            if (inventoryform != null)
                            {
                                inventoryform.inventoryform_Load(sender, e);
                            }
                            parentform.loadinventory();
                            this.Close();
                        }
                    }
                }
                catch (Exception error)
                {
                    MessageBox.Show(error.Message, "ERROR on btnsave_Click", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void btncancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
