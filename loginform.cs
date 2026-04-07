using INVENTORY_MANAGEMENT_SYSTEM_FOR_CANTEEN_BEVERAGES;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace V2_BEVERAGE_INVENTORY_FOR_DESKTOP
{
    public partial class loginform : Form
    {
        //Console.WriteLine("Successfull");
        Class1 login = new Class1("127.0.0.1", "desktop-inventory", "zack", "santos");
        private string version = "v2.0.1";
        private string username, password;
        private string typedText = "";
        private int errorcount;
        private bool showpass, doshow;
        public loginform()
        {
            InitializeComponent();
            labelversion.Text = version;
        }
        private void loginform_KeyPress(object sender, KeyPressEventArgs e)
        {
        }
        //VALIDATION FUNCTIONS
        private void validateUsername()
        {
            if (string.IsNullOrEmpty(username))
            {
                errorProvider1.SetError(txtusername, "Username is empty.");
                errorcount++;
            }
            else
            {
                errorProvider1.SetError(txtusername, "");
            }
        }
        private void validatePassword()
        {
            if (string.IsNullOrEmpty(password))
            {
                cbshow.Location = new Point(390, 238);
                errorProvider1.SetError(txtpassword, "Password is empty.");
                errorcount++;
            }
            else
            {
                errorProvider1.SetError(txtpassword, "");
                cbshow.Location = new Point(371, 238);
            }
        }
        //INPUT LABELS
        private void txtusername_Enter(object sender, EventArgs e)
        {
            if (txtusername.Text == "Username")
            {
                txtusername.Text = "";
                txtusername.ForeColor = Color.Black;
            }
            
        }

        private void txtusername_Leave(object sender, EventArgs e)
        {
            if (txtusername.Text == "")
            {
                txtusername.Text = "Username";
                txtusername.ForeColor = Color.DimGray;
                username = "";
            }
            else
            {
                username = txtusername.Text.ToString();
            }
        }

        private void txtpassword_Enter(object sender, EventArgs e)
        {
            if (txtpassword.Text == "Password")
            {
                txtpassword.Text = "";
                txtpassword.ForeColor = Color.Black;
                if (!showpass)
                    txtpassword.PasswordChar = '*';
            }
        }
        private void txtpassword_Leave(object sender, EventArgs e)
        {
            
            if (txtpassword.Text == "")
            {
                txtpassword.Text = "Password";
                txtpassword.ForeColor = Color.DimGray;
                password = "";
                doshow = false;
                txtpassword.PasswordChar = '\0';
            }
            else
            {
                password = txtpassword.Text.ToString();
                doshow = true;
            }
        }

        private void cmbshow_CheckedChanged(object sender, EventArgs e)
        {
            if (cbshow.Checked)
            {
                if (doshow)
                    txtpassword.PasswordChar = '\0';
                cbshow.ImageIndex = 1;
                showpass = true;
            }
            else
            {
                if (doshow)
                    txtpassword.PasswordChar = '*';
                cbshow.ImageIndex = 0;
                showpass = false;
            }
        }

        private void loginform_Load(object sender, EventArgs e)
        {

        }

        //ENTER LOGIN
        private void btnlogin_Click(object sender, EventArgs e)
        {
            errorcount = 0;
            validateUsername();
            validatePassword();
            
            if (errorcount == 0)
            {
                //validate if password is incorrect
                try
                {
                    DataTable dtpass = login.GetData("SELECT * FROM tblaccounts WHERE username = '" + username + "' AND password = '" + password + "'");
                    if (dtpass.Rows.Count == 0)
                    {
                        MessageBox.Show("Password is incorrect", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
                catch (Exception error)
                {
                    MessageBox.Show(error.Message, "ERROR on validating if password is incorrect", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                //validate if status is inactive
                try
                {
                    DataTable dtstatus = login.GetData("SELECT * FROM tblaccounts WHERE username = '" + username + "' AND password = '" + password + "' AND STATUS = 'INACTIVE'");
                    if (dtstatus.Rows.Count > 0)
                    {
                        MessageBox.Show("Account is inactive. Please contact the administrator.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
                catch (Exception error)
                {
                    MessageBox.Show(error.Message, "ERROR on validating if status is inactive", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                try
                {
                    DataTable dt = login.GetData("SELECT * FROM tblaccounts WHERE username = '" + username + "' AND password = '" + password + "' AND STATUS = 'ACTIVE'");
                    if (dt.Rows.Count > 0)
                    {
                        mainform mainForm = new mainform(username, dt.Rows[0].Field<string>("usertype"), version);
                        mainForm.Show();
                        this.Hide();
                    }
                }
                catch (Exception error)
                {
                    MessageBox.Show(error.Message, "ERROR on btnlogin_click", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
        }
        private void txtpassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                password = txtpassword.Text.ToString();
                btnlogin_Click(sender, e);
            }
        }
    }
}
