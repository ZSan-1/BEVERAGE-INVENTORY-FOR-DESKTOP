namespace V2_BEVERAGE_INVENTORY_FOR_DESKTOP
{
    partial class addbeverages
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(addbeverages));
            this.btnMinStockDown = new System.Windows.Forms.Button();
            this.btnMinStockUp = new System.Windows.Forms.Button();
            this.btnStockDown = new System.Windows.Forms.Button();
            this.btnStockUp = new System.Windows.Forms.Button();
            this.btncancel = new System.Windows.Forms.Button();
            this.btnsave = new System.Windows.Forms.Button();
            this.txtBeverageMinStock = new System.Windows.Forms.TextBox();
            this.txtBeverageStock = new System.Windows.Forms.TextBox();
            this.txtBeverageCategory = new System.Windows.Forms.TextBox();
            this.txtBeverageName = new System.Windows.Forms.TextBox();
            this.txtBeverageID = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.dateExpireDate = new System.Windows.Forms.DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnMinStockDown
            // 
            this.btnMinStockDown.BackColor = System.Drawing.Color.LightCyan;
            this.btnMinStockDown.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMinStockDown.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnMinStockDown.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMinStockDown.Location = new System.Drawing.Point(448, 250);
            this.btnMinStockDown.Name = "btnMinStockDown";
            this.btnMinStockDown.Size = new System.Drawing.Size(27, 26);
            this.btnMinStockDown.TabIndex = 41;
            this.btnMinStockDown.Text = "▼";
            this.btnMinStockDown.UseVisualStyleBackColor = false;
            this.btnMinStockDown.Click += new System.EventHandler(this.btnMinStockDown_Click);
            // 
            // btnMinStockUp
            // 
            this.btnMinStockUp.BackColor = System.Drawing.Color.LightCyan;
            this.btnMinStockUp.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMinStockUp.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnMinStockUp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMinStockUp.Location = new System.Drawing.Point(415, 250);
            this.btnMinStockUp.Name = "btnMinStockUp";
            this.btnMinStockUp.Size = new System.Drawing.Size(27, 26);
            this.btnMinStockUp.TabIndex = 40;
            this.btnMinStockUp.Text = "▲";
            this.btnMinStockUp.UseVisualStyleBackColor = false;
            this.btnMinStockUp.Click += new System.EventHandler(this.btnMinStockUp_Click);
            // 
            // btnStockDown
            // 
            this.btnStockDown.BackColor = System.Drawing.Color.LightCyan;
            this.btnStockDown.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStockDown.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnStockDown.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStockDown.Location = new System.Drawing.Point(448, 206);
            this.btnStockDown.Name = "btnStockDown";
            this.btnStockDown.Size = new System.Drawing.Size(27, 26);
            this.btnStockDown.TabIndex = 39;
            this.btnStockDown.Text = "▼";
            this.btnStockDown.UseVisualStyleBackColor = false;
            this.btnStockDown.Click += new System.EventHandler(this.btnStockDown_Click);
            // 
            // btnStockUp
            // 
            this.btnStockUp.BackColor = System.Drawing.Color.LightCyan;
            this.btnStockUp.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStockUp.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnStockUp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStockUp.Location = new System.Drawing.Point(415, 206);
            this.btnStockUp.Name = "btnStockUp";
            this.btnStockUp.Size = new System.Drawing.Size(27, 26);
            this.btnStockUp.TabIndex = 38;
            this.btnStockUp.Text = "▲";
            this.btnStockUp.UseVisualStyleBackColor = false;
            this.btnStockUp.Click += new System.EventHandler(this.btnStockUp_Click);
            // 
            // btncancel
            // 
            this.btncancel.BackColor = System.Drawing.Color.WhiteSmoke;
            this.btncancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btncancel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btncancel.FlatAppearance.BorderSize = 2;
            this.btncancel.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btncancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btncancel.Location = new System.Drawing.Point(678, 411);
            this.btncancel.Margin = new System.Windows.Forms.Padding(3, 3, 24, 3);
            this.btncancel.Name = "btncancel";
            this.btncancel.Size = new System.Drawing.Size(88, 34);
            this.btncancel.TabIndex = 37;
            this.btncancel.Text = "&Cancel";
            this.btncancel.UseVisualStyleBackColor = false;
            this.btncancel.Click += new System.EventHandler(this.btncancel_Click);
            // 
            // btnsave
            // 
            this.btnsave.BackColor = System.Drawing.Color.LightGreen;
            this.btnsave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnsave.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnsave.FlatAppearance.BorderSize = 2;
            this.btnsave.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnsave.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnsave.Location = new System.Drawing.Point(563, 411);
            this.btnsave.Margin = new System.Windows.Forms.Padding(3, 3, 24, 3);
            this.btnsave.Name = "btnsave";
            this.btnsave.Size = new System.Drawing.Size(88, 34);
            this.btnsave.TabIndex = 36;
            this.btnsave.Text = "&Save";
            this.btnsave.UseVisualStyleBackColor = false;
            this.btnsave.Click += new System.EventHandler(this.btnsave_Click);
            // 
            // txtBeverageMinStock
            // 
            this.txtBeverageMinStock.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBeverageMinStock.Location = new System.Drawing.Point(346, 250);
            this.txtBeverageMinStock.Margin = new System.Windows.Forms.Padding(45, 9, 3, 9);
            this.txtBeverageMinStock.Name = "txtBeverageMinStock";
            this.txtBeverageMinStock.Size = new System.Drawing.Size(63, 26);
            this.txtBeverageMinStock.TabIndex = 34;
            this.txtBeverageMinStock.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtBeverageMinStock_KeyPress);
            // 
            // txtBeverageStock
            // 
            this.txtBeverageStock.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBeverageStock.Location = new System.Drawing.Point(346, 206);
            this.txtBeverageStock.Margin = new System.Windows.Forms.Padding(45, 9, 3, 9);
            this.txtBeverageStock.Name = "txtBeverageStock";
            this.txtBeverageStock.Size = new System.Drawing.Size(63, 26);
            this.txtBeverageStock.TabIndex = 33;
            this.txtBeverageStock.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtBeverageStock_KeyPress);
            // 
            // txtBeverageCategory
            // 
            this.txtBeverageCategory.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBeverageCategory.Location = new System.Drawing.Point(346, 162);
            this.txtBeverageCategory.Margin = new System.Windows.Forms.Padding(45, 9, 3, 9);
            this.txtBeverageCategory.Name = "txtBeverageCategory";
            this.txtBeverageCategory.Size = new System.Drawing.Size(275, 26);
            this.txtBeverageCategory.TabIndex = 32;
            // 
            // txtBeverageName
            // 
            this.txtBeverageName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBeverageName.Location = new System.Drawing.Point(346, 118);
            this.txtBeverageName.Margin = new System.Windows.Forms.Padding(45, 9, 3, 9);
            this.txtBeverageName.Name = "txtBeverageName";
            this.txtBeverageName.Size = new System.Drawing.Size(275, 26);
            this.txtBeverageName.TabIndex = 31;
            // 
            // txtBeverageID
            // 
            this.txtBeverageID.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBeverageID.Location = new System.Drawing.Point(346, 74);
            this.txtBeverageID.Margin = new System.Windows.Forms.Padding(45, 9, 3, 9);
            this.txtBeverageID.Name = "txtBeverageID";
            this.txtBeverageID.Size = new System.Drawing.Size(275, 26);
            this.txtBeverageID.TabIndex = 30;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(110, 300);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(162, 20);
            this.label9.TabIndex = 29;
            this.label9.Text = "Beverage Expiry Date\r\n";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(109, 256);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(189, 20);
            this.label8.TabIndex = 28;
            this.label8.Text = "Beverage Minimum Stock";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(109, 212);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(122, 20);
            this.label7.TabIndex = 27;
            this.label7.Text = "Beverage Stock";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(109, 170);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(145, 20);
            this.label6.TabIndex = 26;
            this.label6.Text = "Beverage Category";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(109, 124);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(123, 20);
            this.label5.TabIndex = 25;
            this.label5.Text = "Beverage Name";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(110, 80);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(98, 20);
            this.label4.TabIndex = 24;
            this.label4.Text = "Beverage ID";
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.SystemColors.ControlLight;
            this.label3.Location = new System.Drawing.Point(-2, 398);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(804, 4);
            this.label3.TabIndex = 23;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(12, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(224, 25);
            this.label2.TabIndex = 22;
            this.label2.Text = "Add New Beverages";
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.SystemColors.ControlLight;
            this.label1.Location = new System.Drawing.Point(-2, 38);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(804, 4);
            this.label1.TabIndex = 21;
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            this.errorProvider1.Icon = ((System.Drawing.Icon)(resources.GetObject("errorProvider1.Icon")));
            // 
            // dateExpireDate
            // 
            this.dateExpireDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateExpireDate.Location = new System.Drawing.Point(346, 295);
            this.dateExpireDate.Name = "dateExpireDate";
            this.dateExpireDate.Size = new System.Drawing.Size(275, 26);
            this.dateExpireDate.TabIndex = 42;
            this.dateExpireDate.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.dateExpireDate_KeyPress);
            // 
            // addbeverages
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Azure;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dateExpireDate);
            this.Controls.Add(this.btnMinStockDown);
            this.Controls.Add(this.btnMinStockUp);
            this.Controls.Add(this.btnStockDown);
            this.Controls.Add(this.btnStockUp);
            this.Controls.Add(this.btncancel);
            this.Controls.Add(this.btnsave);
            this.Controls.Add(this.txtBeverageMinStock);
            this.Controls.Add(this.txtBeverageStock);
            this.Controls.Add(this.txtBeverageCategory);
            this.Controls.Add(this.txtBeverageName);
            this.Controls.Add(this.txtBeverageID);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "addbeverages";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Add Beverages";
            this.Load += new System.EventHandler(this.addbeverages_Load);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnMinStockDown;
        private System.Windows.Forms.Button btnMinStockUp;
        private System.Windows.Forms.Button btnStockDown;
        private System.Windows.Forms.Button btnStockUp;
        private System.Windows.Forms.Button btncancel;
        private System.Windows.Forms.Button btnsave;
        private System.Windows.Forms.TextBox txtBeverageMinStock;
        private System.Windows.Forms.TextBox txtBeverageStock;
        private System.Windows.Forms.TextBox txtBeverageCategory;
        private System.Windows.Forms.TextBox txtBeverageName;
        private System.Windows.Forms.TextBox txtBeverageID;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.DateTimePicker dateExpireDate;
    }
}