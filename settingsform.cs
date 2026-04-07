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
    public partial class settingsform : Form
    {
        addaccounts addaccounts;
        editaccounts editaccounts;
        Class1 accounts = new Class1("127.0.0.1", "desktop-inventory", "zack", "santos");
        private mainform parent;
        private string username;
        private int row, logoutTimer;
        private bool isDarkTheme;
        public settingsform(mainform parent, string username)
        {
            InitializeComponent();
            this.parent = parent;
            this.username = username;
            //panelNoData1.Hide();
        }
        public void loadaccounts()
        {
            Class1 db = new Class1("127.0.0.1", "desktop-inventory", "zack", "santos");
            DataTable dt = db.GetData("SELECT username, usertype, status FROM tblaccounts ORDER BY username");
            //if (dt == null || dt.Rows.Count == 0)
            //{
            //    panelNoData1.Show();
            //    return;
            //}
            //panelNoData1.Hide();
            dt.Columns["username"].ColumnName = "Username";
            dt.Columns["usertype"].ColumnName = "User Type";
            dt.Columns["status"].ColumnName = "Status";

            gridaccounts.DataSource = dt;
        }
        public void settingsform_Load(object sender, EventArgs e)
        {
            try
            {
                //if usertype is not admin, disable account management
                DataTable usertype = accounts.GetData("SELECT usertype FROM tblaccounts WHERE username = '" + username + "'");
                if (usertype.Rows.Count > 0 && usertype.Rows[0]["usertype"].ToString() != "ADMINISTRATOR")
                {
                    forAdminPanel.Hide();
                    panelpreferences.Location = new Point(3, 58);
                    label3.Text = "SYSTEM PREFERENCES";
                }
                loadaccounts();
                //LOAD PREFERENCES
                DataTable dt = accounts.GetData("SELECT username, usertimeout FROM tblpreferences WHERE username = '" + username + "'");
                if (dt.Rows.Count > 0)
                {
                    //LOG-OUT TIMER
                    int timeout = Convert.ToInt32(dt.Rows[0]["usertimeout"]);
                    switch (timeout)
                    {
                        case 15:
                            rb15.Checked = true;
                            break;
                        case 30:
                            rb30.Checked = true;
                            break;
                        case 60:
                            rb60.Checked = true;
                            break;
                        default:
                            rboff.Checked = true;
                            break;
                    }
                }
                else
                {
                    rboff.Checked = true;
                }
            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message, "ERROR on settingsform_Load", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void txtsearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                btnsearch_Click(sender, e);
            }
        }
        private void gridaccounts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                row = e.RowIndex;
        }

        //BUTTONS
        private void btnsearch_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = accounts.GetData("SELECT username, usertype, status FROM tblaccounts WHERE username LIKE '%" + txtsearch.Text +
                    "%' " + "OR usertype LIKE '%" + txtsearch.Text + "%' OR status LIKE '%" + txtsearch.Text + "%' ORDER BY username");

                dt.Columns["username"].ColumnName = "Username";
                dt.Columns["usertype"].ColumnName = "User Type";
                dt.Columns["status"].ColumnName = "Status";

                gridaccounts.DataSource = dt;
            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message, "btnsearch_Click", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnadd_Click(object sender, EventArgs e)
        {
            if (addaccounts == null || addaccounts.IsDisposed)
            {
                addaccounts = new addaccounts(this, username);
                addaccounts.Show();
            }
            else
            {
                addaccounts.BringToFront();
            }
        }
        private void btnedit_Click(object sender, EventArgs e)
        {
            DataTable dt = accounts.GetData("SELECT username, usertype, status FROM tblaccounts");
            if (gridaccounts.Rows.Count == 0 || dt.Rows.Count == 0)
            {
                MessageBox.Show("No account to edit.", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (editaccounts == null || editaccounts.IsDisposed)
            {

                string edit_username = gridaccounts.Rows[row].Cells[0].Value.ToString();
                string edittype = gridaccounts.Rows[row].Cells[1].Value.ToString();
                string editstatus = gridaccounts.Rows[row].Cells[2].Value.ToString();
                //FETCH PASSWORD
                DataTable password = accounts.GetData("SELECT password FROM tblaccounts WHERE username='" + edit_username + "'");
                string editpassword = password.Rows.Count > 0 ? password.Rows[0]["password"].ToString() : "";

                editaccounts = new editaccounts(this, edit_username, editpassword, edittype, editstatus, username);
                editaccounts.Show();
            }
            else
            {
                editaccounts.BringToFront();
            }
        }
        private void btnrefresh_Click(object sender, EventArgs e)
        {
            loadaccounts();
        }
        private void btndelete_Click(object sender, EventArgs e)
        {
            DataTable dt = accounts.GetData("SELECT supplierid, suppliername, contactperson, contactnumber, address FROM tblsuppliers");
            //DO NOT DELETE YOURSELF
            if (gridaccounts.Rows[row].Cells[0].Value.ToString() == username)
            {
                MessageBox.Show("You cannot delete your own account.", "Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (gridaccounts.Rows.Count == 0 || dt.Rows.Count == 0)
            {
                MessageBox.Show("No account to delete.", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            //DELETE
            try
            {
                //Delete account
                DialogResult dr = MessageBox.Show("Are you sure you want to delete this account?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dr == DialogResult.Yes)
                {
                    accounts.executeSQL("DELETE FROM tblaccounts WHERE username = '" + gridaccounts.Rows[row].Cells[0].Value.ToString() + "'");
                    if (accounts.rowAffected > 0)
                    {
                        MessageBox.Show("Account deleted.", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        accounts.executeSQL("INSERT tbllogs (datelog, timelog, action, module, performedto, performedby) VALUES ('" + DateTime.Now.ToString("dd/MM/yyyy") + "' , '" +
                            DateTime.Now.ToShortDateString() + "' , 'DELETE' , 'ACCOUNT SECTION', '" + gridaccounts.Rows[row].Cells[0].Value.ToString() + "' , '" + username + "')");
                        loadaccounts();
                    }
                }
            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message, "ERROR on btndelete_Click", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        //PREFERENCES

        private void btnSaveChanges_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult dr = MessageBox.Show("Are you sure you want to save changes?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dr == DialogResult.No)
                {
                    return;
                }
                //LOG-OUT TIMER
                if (rb15.Checked)
                {
                    logoutTimer = 15;
                }
                else if (rb30.Checked)
                {
                    logoutTimer = 30;
                }
                else if (rb60.Checked)
                {
                    logoutTimer = 60;
                }
                else
                {
                    logoutTimer = 0;
                }
                //If preferences exist, update. If not, insert.
                if (accounts.GetData("SELECT * FROM tblpreferences WHERE username = '" + username + "'").Rows.Count > 0)
                {
                    accounts.executeSQL("UPDATE tblpreferences SET usertimeout = " + logoutTimer + " WHERE username = '" + username + "'");
                }
                else
                {
                    accounts.executeSQL("INSERT INTO tblpreferences (username, usertimeout) VALUES ('" + username + "', " + logoutTimer + ")");
                }
                MessageBox.Show("Changes saved.", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                mainform mainform = (mainform)this.Owner;
                if (mainform != null)
                {
                    mainform.mainform_Load(sender, e);
                }
                parent.loadform();
                parent.loadsettingsform();
                this.Close();

            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message, "ERROR on btnSaveChanges_Click", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btndefault_Click(object sender, EventArgs e)
        {

            try
            {
                DialogResult dr = MessageBox.Show("Are you sure you want to reset to default?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dr == DialogResult.No)
                {
                    return;
                }
                rboff.Checked = true;
                //Reset in database
                accounts.executeSQL("UPDATE tblpreferences SET usertimeout = 0 WHERE username = '" + username + "'");
            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message, "ERROR on btndefault_Click", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
