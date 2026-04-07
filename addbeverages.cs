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
    public partial class addbeverages : Form
    {
        Class1 beverages = new Class1("127.0.0.1", "desktop-inventory", "zack", "santos");
        private inventoryform parentform;
        private string username, expiredate;
        private int errorcount, stock=0, minstock=0;
        public addbeverages(inventoryform parent, string username)
        {
            InitializeComponent();
            this.parentform = parent;
            this.username = username;
            txtBeverageStock.Text = stock.ToString();
            txtBeverageMinStock.Text = minstock.ToString();
            txtBeverageID.Text = "ID" + DateTime.Now.ToString("yyyyMMddHHmmss");
            txtBeverageID.ReadOnly = true;
            this.Select();
        }

        //LOAD
        private void addbeverages_Load(object sender, EventArgs e)
        {

        }
        //BUTTONS
        private void txtBeverageStock_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
                return;
            }
        }

        private void btnStockUp_Click(object sender, EventArgs e)
        {
            stock++;
            txtBeverageStock.Text = stock.ToString();
            addbeverages_Load(sender, e);
        }

        private void btnStockDown_Click(object sender, EventArgs e)
        {
            if (stock > 0)
            {
                stock--;
            }
            txtBeverageStock.Text = stock.ToString();
            addbeverages_Load(sender, e);
        }

        private void btnMinStockUp_Click(object sender, EventArgs e)
        {
            minstock++;
            txtBeverageMinStock.Text = minstock.ToString();
            addbeverages_Load(sender, e);
        }

        private void btnMinStockDown_Click(object sender, EventArgs e)
        {
            if (minstock > 0)
            {
                minstock--;
            }
            txtBeverageMinStock.Text = minstock.ToString();
            addbeverages_Load(sender, e);
        }

        private void dateExpireDate_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                btnsave_Click(sender, e);
            }
        }

        private void txtBeverageMinStock_KeyPress(object sender, KeyPressEventArgs e)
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
            stock = int.Parse(txtBeverageStock.Text);
            minstock = int.Parse(txtBeverageMinStock.Text);
            expiredate = dateExpireDate.Value.ToString("yyyy-MM-dd");
            try
            {
                DialogResult dr = MessageBox.Show("Are you sure you want to add this beverage?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dr == DialogResult.Yes)
                {
                    beverages.executeSQL("INSERT INTO tblbeverages (beverageid, beveragename, beveragecategory, beveragestock, beverageminstock, expirydate, createdby, datecreated) VALUES ('"
                        + txtBeverageID.Text + "' , '" + txtBeverageName.Text + "' , '" + txtBeverageCategory.Text + "' , '" + stock + "' , '"
                        + minstock + "' , '" + expiredate + "' , '" + username + "' , '" + DateTime.Now.ToString("yyyy-MM-dd") + "')");
                    if (beverages.rowAffected > 0)
                    {
                        MessageBox.Show("New beverage is added.", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                MessageBox.Show(error.Message, "ERROR on adding new beverage", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btncancel_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
