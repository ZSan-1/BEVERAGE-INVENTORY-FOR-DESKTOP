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
    public partial class addaccounts : Form
    {
        Class1 accounts = new Class1("127.0.0.1", "desktop-inventory", "zack", "santos");
        private settingsform parentform;
        private string username;
        private int errorcount;
        public addaccounts(settingsform parentform, string username)
        {
            InitializeComponent();
            this.parentform = parentform;
            this.username = username;
            this.Select();
        }
        //LOAD
        private void addaccounts_Load(object sender, EventArgs e)
        {

        }
        private void cmbstatus_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                btnsave_Click(sender, e);
            }
        }
        private void cmbshow_CheckedChanged(object sender, EventArgs e)
        {
            if (cbshow.Checked)
            {
                txtpassword.PasswordChar = '\0';
                cbshow.ImageIndex = 1;
            }
            else
            {
                txtpassword.PasswordChar = '*';
                cbshow.ImageIndex = 0;
            }
        }
        //INPUTS
        private void btnsave_Click(object sender, EventArgs e)
        {
            //VALIDATIONS
            errorcount = 0;
            errorProvider1.Clear();
            if (string.IsNullOrEmpty(txtusername.Text))
            {
                errorProvider1.SetError(txtusername, "Username is empty.");
                errorcount++;
            }
            try
            {
                DataTable dt = accounts.GetData("SELECT * FROM tblaccounts WHERE username = '" + txtusername.Text + "'");
                if (dt.Rows.Count > 0)
                {
                    errorProvider1.SetError(txtusername, "Username is already in use.");
                    errorcount++;
                }
            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message, "ERROR on validating existing username", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            if (string.IsNullOrEmpty(txtpassword.Text))
            {
                cbshow.Location = new Point(657, 114);
                errorProvider1.SetError(txtpassword, "Password is empty.");
                errorcount++;
            }
            else
            {
                cbshow.Location = new Point(627, 114);
            }
            if (cmbtype.SelectedIndex == -1)
            {
                errorProvider1.SetError(cmbtype, "Please select a user type.");
                errorcount++;
            }
            if (cmbstatus.SelectedIndex == -1)
            {
                errorProvider1.SetError(cmbstatus, "Please select a status.");
                errorcount++;
            }
            if (errorcount > 0)
            {
                return;
            }
            try
            {
                DialogResult dr = MessageBox.Show("Are you sure you want to add this account?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dr == DialogResult.Yes)
                {
                    accounts.executeSQL("INSERT INTO tblaccounts (username, password, usertype, status, createdby, datecreated) VALUES ('"
                        + txtusername.Text + "' , '" + "password" + "' , '" + cmbtype.SelectedItem.ToString() + "' , '" + cmbstatus.SelectedItem.ToString() + "' , '" + username + "' , '" + DateTime.Now.ToString("yyyy-MM-dd") + "')");
                    if (accounts.rowAffected > 0)
                    {
                        MessageBox.Show("New account is added.", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        settingsform settingsform = (settingsform)this.Owner;
                        if (settingsform != null)
                        {
                            settingsform.settingsform_Load(sender, e);
                        }
                        parentform.loadaccounts();
                        this.Close();
                    }
                }
            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message, "ERROR on adding new account", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btncancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        
    }
}
