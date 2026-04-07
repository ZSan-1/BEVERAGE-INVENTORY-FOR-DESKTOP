namespace V2_BEVERAGE_INVENTORY_FOR_DESKTOP
{
    partial class mainform
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(mainform));
            this.status = new System.Windows.Forms.StatusStrip();
            this.labelversion = new System.Windows.Forms.ToolStripStatusLabel();
            this.sidebar = new System.Windows.Forms.MenuStrip();
            this.btndashboard = new System.Windows.Forms.ToolStripMenuItem();
            this.btninventory = new System.Windows.Forms.ToolStripMenuItem();
            this.btnsuppliers = new System.Windows.Forms.ToolStripMenuItem();
            this.btntransactions = new System.Windows.Forms.ToolStripMenuItem();
            this.btnreports = new System.Windows.Forms.ToolStripMenuItem();
            this.btnsettings = new System.Windows.Forms.ToolStripMenuItem();
            this.btnlogout = new System.Windows.Forms.ToolStripMenuItem();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.labelusername = new System.Windows.Forms.ToolStripMenuItem();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.labelusertype = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.status.SuspendLayout();
            this.sidebar.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // status
            // 
            this.status.BackColor = System.Drawing.Color.DarkSeaGreen;
            this.status.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.labelversion});
            this.status.Location = new System.Drawing.Point(209, 620);
            this.status.Name = "status";
            this.status.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.status.Size = new System.Drawing.Size(893, 22);
            this.status.TabIndex = 1;
            this.status.Text = "statusStrip1";
            // 
            // labelversion
            // 
            this.labelversion.Name = "labelversion";
            this.labelversion.Size = new System.Drawing.Size(45, 17);
            this.labelversion.Text = "version";
            // 
            // sidebar
            // 
            this.sidebar.BackColor = System.Drawing.Color.LightGreen;
            this.sidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.sidebar.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.sidebar.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.sidebar.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btndashboard,
            this.btninventory,
            this.btnsuppliers,
            this.btntransactions,
            this.btnreports,
            this.btnsettings,
            this.btnlogout});
            this.sidebar.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.VerticalStackWithOverflow;
            this.sidebar.Location = new System.Drawing.Point(0, 48);
            this.sidebar.Name = "sidebar";
            this.sidebar.Size = new System.Drawing.Size(209, 594);
            this.sidebar.TabIndex = 2;
            this.sidebar.Text = "menuStrip1";
            // 
            // btndashboard
            // 
            this.btndashboard.BackColor = System.Drawing.Color.Azure;
            this.btndashboard.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btndashboard.Margin = new System.Windows.Forms.Padding(0, 50, 0, 5);
            this.btndashboard.Name = "btndashboard";
            this.btndashboard.Padding = new System.Windows.Forms.Padding(4);
            this.btndashboard.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.btndashboard.Size = new System.Drawing.Size(196, 42);
            this.btndashboard.Text = "&Dashboard";
            this.btndashboard.Click += new System.EventHandler(this.btndashboard_Click);
            // 
            // btninventory
            // 
            this.btninventory.BackColor = System.Drawing.Color.Azure;
            this.btninventory.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btninventory.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.btninventory.Name = "btninventory";
            this.btninventory.Padding = new System.Windows.Forms.Padding(4);
            this.btninventory.Size = new System.Drawing.Size(196, 42);
            this.btninventory.Text = "&Beverage Inventory";
            this.btninventory.Click += new System.EventHandler(this.btninventory_Click);
            // 
            // btnsuppliers
            // 
            this.btnsuppliers.BackColor = System.Drawing.Color.Azure;
            this.btnsuppliers.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnsuppliers.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.btnsuppliers.Name = "btnsuppliers";
            this.btnsuppliers.Padding = new System.Windows.Forms.Padding(4);
            this.btnsuppliers.Size = new System.Drawing.Size(196, 42);
            this.btnsuppliers.Text = "&Suppliers";
            this.btnsuppliers.Click += new System.EventHandler(this.btnsuppliers_Click);
            // 
            // btntransactions
            // 
            this.btntransactions.BackColor = System.Drawing.Color.Azure;
            this.btntransactions.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btntransactions.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.btntransactions.Name = "btntransactions";
            this.btntransactions.Padding = new System.Windows.Forms.Padding(4);
            this.btntransactions.Size = new System.Drawing.Size(196, 42);
            this.btntransactions.Text = "&Transactions";
            this.btntransactions.Click += new System.EventHandler(this.btntransactions_Click);
            // 
            // btnreports
            // 
            this.btnreports.BackColor = System.Drawing.Color.Azure;
            this.btnreports.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnreports.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.btnreports.Name = "btnreports";
            this.btnreports.Padding = new System.Windows.Forms.Padding(4);
            this.btnreports.Size = new System.Drawing.Size(196, 42);
            this.btnreports.Text = "&Reports";
            this.btnreports.Click += new System.EventHandler(this.btnreports_Click);
            // 
            // btnsettings
            // 
            this.btnsettings.BackColor = System.Drawing.Color.Azure;
            this.btnsettings.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnsettings.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.btnsettings.Name = "btnsettings";
            this.btnsettings.Padding = new System.Windows.Forms.Padding(4);
            this.btnsettings.Size = new System.Drawing.Size(196, 42);
            this.btnsettings.Text = "&Settings";
            this.btnsettings.Click += new System.EventHandler(this.btnsettings_Click);
            // 
            // btnlogout
            // 
            this.btnlogout.BackColor = System.Drawing.Color.MistyRose;
            this.btnlogout.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnlogout.Margin = new System.Windows.Forms.Padding(0, 100, 0, 5);
            this.btnlogout.Name = "btnlogout";
            this.btnlogout.Padding = new System.Windows.Forms.Padding(4);
            this.btnlogout.Size = new System.Drawing.Size(196, 42);
            this.btnlogout.Text = "&Logout";
            this.btnlogout.Click += new System.EventHandler(this.btnlogout_Click);
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.AutoSize = true;
            this.tableLayoutPanel1.BackColor = System.Drawing.Color.DarkSeaGreen;
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Location = new System.Drawing.Point(13, 454);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(3, 10, 3, 10);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(181, 5);
            this.tableLayoutPanel1.TabIndex = 3;
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.Color.Honeydew;
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.labelusername});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.menuStrip1.Size = new System.Drawing.Size(1102, 48);
            this.menuStrip1.TabIndex = 5;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // labelusername
            // 
            this.labelusername.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelusername.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.labelusername.Name = "labelusername";
            this.labelusername.Padding = new System.Windows.Forms.Padding(10);
            this.labelusername.Size = new System.Drawing.Size(104, 44);
            this.labelusername.Text = "username";
            this.labelusername.Click += new System.EventHandler(this.labelusername_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Honeydew;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(65, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(475, 20);
            this.label1.TabIndex = 6;
            this.label1.Text = "CANTEEN BEVERAGES INVENTORY MANAGEMENT SYSTEM";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Honeydew;
            this.pictureBox1.Image = global::V2_BEVERAGE_INVENTORY_FOR_DESKTOP.Properties.Resources.inv_icon;
            this.pictureBox1.Location = new System.Drawing.Point(13, 7);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(4);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(30, 30);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            // 
            // labelusertype
            // 
            this.labelusertype.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelusertype.AutoSize = true;
            this.labelusertype.BackColor = System.Drawing.Color.Honeydew;
            this.labelusertype.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelusertype.Location = new System.Drawing.Point(798, 13);
            this.labelusertype.Name = "labelusertype";
            this.labelusertype.Size = new System.Drawing.Size(70, 20);
            this.labelusertype.TabIndex = 8;
            this.labelusertype.Text = "usertype";
            // 
            // timer1
            // 
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // mainform
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(1102, 642);
            this.Controls.Add(this.labelusertype);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this.status);
            this.Controls.Add(this.sidebar);
            this.Controls.Add(this.menuStrip1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.IsMdiContainer = true;
            this.Name = "mainform";
            this.Text = "Main";
            this.Load += new System.EventHandler(this.mainform_Load);
            this.MouseMove += new System.Windows.Forms.MouseEventHandler(this.mainform_MouseMove);
            this.status.ResumeLayout(false);
            this.status.PerformLayout();
            this.sidebar.ResumeLayout(false);
            this.sidebar.PerformLayout();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.StatusStrip status;
        private System.Windows.Forms.ToolStripStatusLabel labelversion;
        private System.Windows.Forms.MenuStrip sidebar;
        private System.Windows.Forms.ToolStripMenuItem btndashboard;
        private System.Windows.Forms.ToolStripMenuItem btninventory;
        private System.Windows.Forms.ToolStripMenuItem btnsuppliers;
        private System.Windows.Forms.ToolStripMenuItem btntransactions;
        private System.Windows.Forms.ToolStripMenuItem btnreports;
        private System.Windows.Forms.ToolStripMenuItem btnsettings;
        private System.Windows.Forms.ToolStripMenuItem btnlogout;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem labelusername;
        private System.Windows.Forms.Label labelusertype;
        private System.Windows.Forms.Timer timer1;
    }
}