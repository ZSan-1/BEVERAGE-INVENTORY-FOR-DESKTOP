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
    public partial class mainform : Form
    {
        Class1 preferences = new Class1("127.0.0.1", "desktop-inventory", "zack", "santos");
        private string username, usertype, version;
        private int seconds, userTimeoutMinutes;

        public mainform(string username, string usertype, string version)
        {
            InitializeComponent();
            AttachMouseMoveEvent(this);
            WindowState = FormWindowState.Maximized;
            timer1.Start();
            this.username = username;
            this.usertype = usertype;
            this.version = version;
            labelusername.Text = username;
            labelusertype.Text = usertype;
            labelversion.Text = version;

            //HOVER EFFECTS
            btndashboard.MouseEnter += (s, e) => Cursor = Cursors.Hand;
            btndashboard.MouseLeave += (s, e) => Cursor = Cursors.Default;
            btninventory.MouseEnter += (s, e) => Cursor = Cursors.Hand;
            btninventory.MouseLeave += (s, e) => Cursor = Cursors.Default;
            btnsuppliers.MouseEnter += (s, e) => Cursor = Cursors.Hand;
            btnsuppliers.MouseLeave += (s, e) => Cursor = Cursors.Default;
            btntransactions.MouseEnter += (s, e) => Cursor = Cursors.Hand;
            btntransactions.MouseLeave += (s, e) => Cursor = Cursors.Default;
            btnreports.MouseEnter += (s, e) => Cursor = Cursors.Hand;
            btnreports.MouseLeave += (s, e) => Cursor = Cursors.Default;
            btnsettings.MouseEnter += (s, e) => Cursor = Cursors.Hand;
            btnsettings.MouseLeave += (s, e) => Cursor = Cursors.Default;
            btnlogout.MouseEnter += (s, e) => Cursor = Cursors.Hand;
            btnlogout.MouseLeave += (s, e) => Cursor = Cursors.Default;

            //MDI BACKGROUND COLOR
            foreach (Control control in this.Controls)
            {
                // #2
                MdiClient client = control as MdiClient;
                if (!(client == null))
                {
                    // #3
                    client.BackColor = Color.PowderBlue;
                    // 4#
                    break;
                }
            }

            dashboardform dashboardform = new dashboardform();
            dashboardform.MdiParent = this;
            dashboardform.Show();
        }
        //LOAD
        public void loadsettingsform()
        {
            if (this.ActiveMdiChild != null)
            {
                this.ActiveMdiChild.Hide();
            }
            settingsform settingsform = new settingsform(this, username);
            settingsform.MdiParent = this;
            settingsform.Show();
        }
        public void loadform()
        {
            try
            {
                // Reset timer when the user moves the mouse
                DataTable dt = preferences.GetData("SELECT usertimeout FROM tblpreferences WHERE username = '" + username + "'");
                if (dt.Rows.Count > 0)
                {
                    int timeout = Convert.ToInt32(dt.Rows[0]["usertimeout"]);
                    if (timeout > 0)
                    {
                        userTimeoutMinutes = Convert.ToInt32(dt.Rows[0]["usertimeout"]);
                        seconds = userTimeoutMinutes * 60;
                        Console.WriteLine("Timer reset: " + seconds + " seconds remaining");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error resetting timer: " + ex.Message);
            }
        }
        public void mainform_Load(object sender, EventArgs e)
        {
            loadform();
        }
        //IF theres any activity reset timer

        //TIMER
        private void timer1_Tick(object sender, EventArgs e)
        {
            seconds--;
            if (seconds == 0)
            {
                timer1.Stop();
                MessageBox.Show("You have been logged out due to inactivity.", "Auto Logout", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
                loginform loginform = new loginform();
                loginform.Show();
            }
        }
        //SIDEBAR BUTTONS
        private void btndashboard_Click(object sender, EventArgs e)
        {
            if (this.ActiveMdiChild != null)
            {
                this.ActiveMdiChild.Hide();
            }
            dashboardform dashboardform = new dashboardform();
            dashboardform.MdiParent = this;
            dashboardform.Show();
        }

        private void btninventory_Click(object sender, EventArgs e)
        {
            if (this.ActiveMdiChild != null)
            {
                this.ActiveMdiChild.Hide();
            }
            inventoryform inventoryform = new inventoryform(username);
            inventoryform.MdiParent = this;
            inventoryform.Show();
        }

        private void btnsuppliers_Click(object sender, EventArgs e)
        {
            if (this.ActiveMdiChild != null)
            {
                this.ActiveMdiChild.Hide();
            }
            suppliersform suppliersform = new suppliersform(username);
            suppliersform.MdiParent = this;
            suppliersform.Show();
        }

        private void btntransactions_Click(object sender, EventArgs e)
        {
            if (this.ActiveMdiChild != null)
            {
                this.ActiveMdiChild.Hide();
            }
            transactionsform transactionsform = new transactionsform(username);
            transactionsform.MdiParent = this;
            transactionsform.Show();
        }

        private void btnreports_Click(object sender, EventArgs e)
        {
            if (this.ActiveMdiChild != null)
            {
                this.ActiveMdiChild.Hide();
            }
            reportsform reportsform = new reportsform(username);
            reportsform.MdiParent = this;
            reportsform.Show();
        }

        private void labelusername_Click(object sender, EventArgs e)
        {
            btnsettings_Click(sender, e);
        }
        private void AttachMouseMoveEvent(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                c.MouseMove += mainform_MouseMove;
                if (c.HasChildren)
                    AttachMouseMoveEvent(c);
            }
        }
        private void mainform_MouseMove(object sender, MouseEventArgs e)
        {
            if (userTimeoutMinutes > 0)
            {
                seconds = userTimeoutMinutes * 60;
            }
        }

        private void btnsettings_Click(object sender, EventArgs e)
        {
            if (this.ActiveMdiChild != null)
            {
                this.ActiveMdiChild.Hide();
            }
            settingsform settingsform = new settingsform(this, username);
            settingsform.MdiParent = this;
            settingsform.Show();
        }
        //EXIT MAINFORM
        private void btnlogout_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("Are you sure you want to logout?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                this.Close();   
                loginform loginform = new loginform();
                loginform.Show();
                
            }
        }
    }
}
