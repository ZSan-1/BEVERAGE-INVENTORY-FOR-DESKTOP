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
    public partial class editaccounts : Form
    {
        Class1 accounts = new Class1("127.0.0.1", "desktop-inventory", "zack", "santos");
        private string edit_username, edit_usertype, password, edit_status,  username;
        private int errorcount;
        private settingsform parentform;


        public editaccounts(settingsform parent, string edit_username, string edit_password, string edit_usertype, string edit_status, string username)
        {
            InitializeComponent();
            this.edit_username = edit_username;
            this.password = edit_password;
            this.edit_usertype = edit_usertype;
            this.edit_status = edit_status;
            this.username = username;
            this.parentform = parent;
            txtusername.ReadOnly = true;
            this.Select();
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
        //LOAD
        private void editaccounts_Load(object sender, EventArgs e)
        {
            txtusername.Text = edit_username;
            txtpassword.Text = password;
            cmbtype.SelectedIndex = cmbtype.FindStringExact(edit_usertype);
            switch (edit_status)
            {
                case "ACTIVE":
                    cmbstatus.SelectedIndex = 0;
                    break;
                case "INACTIVE":
                    cmbstatus.SelectedIndex = 1;
                    break;
                default:
                    cmbstatus.SelectedIndex = -1;
                    break;
            }
        }
        private void btnsave_Click(object sender, EventArgs e)
        {
            //VALIDATIONS
            errorcount = 0;
            errorProvider1.Clear();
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
                DialogResult dr = MessageBox.Show("Are you sure you want to update this account?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dr == DialogResult.Yes)
                {
                    accounts.executeSQL("UPDATE tblaccounts SET username = '" + txtusername.Text + "' , password = '" + txtpassword.Text + "' , usertype = '"
                        + cmbtype.SelectedItem.ToString() + "' , status = '" + cmbstatus.SelectedItem.ToString() + "' , createdby= '" + "' WHERE username = '" + edit_username + "'");
                    if (accounts.rowAffected > 0)
                    {
                        MessageBox.Show("Account is updated.", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        accounts.executeSQL("INSERT tbllogs (datelog, timelog, action, module, performedto, performedby) VALUES ('" + DateTime.Now.ToString("dd/MM/yyyy") + "' , '" +
                            DateTime.Now.ToShortDateString() + "' , 'EDIT' , 'ACCOUNT - SETTING SECTION', '" + edit_username + "' , '" + username + "')");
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
                MessageBox.Show(error.Message, "ERROR on updating account", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btncancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
