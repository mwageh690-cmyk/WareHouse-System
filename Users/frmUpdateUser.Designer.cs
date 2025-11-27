namespace WareHouse.Users
{
    partial class frmUpdateUser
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
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.txtUserName = new System.Windows.Forms.TextBox();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.gbPermissions = new System.Windows.Forms.GroupBox();
            this.rbAllExecptUsers = new System.Windows.Forms.RadioButton();
            this.rbProductsSuppStockIn = new System.Windows.Forms.RadioButton();
            this.rbProductAndSuppliers = new System.Windows.Forms.RadioButton();
            this.rbProductsOnly = new System.Windows.Forms.RadioButton();
            this.rbAll = new System.Windows.Forms.RadioButton();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblFormAddress = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.button2 = new System.Windows.Forms.Button();
            this.txtID = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.rbYesIsActive = new System.Windows.Forms.RadioButton();
            this.rbNoIsActive = new System.Windows.Forms.RadioButton();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.gbPermissions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // txtPassword
            // 
            this.txtPassword.Location = new System.Drawing.Point(115, 295);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '*';
            this.txtPassword.Size = new System.Drawing.Size(165, 20);
            this.txtPassword.TabIndex = 35;
            this.txtPassword.Validating += new System.ComponentModel.CancelEventHandler(this.txtPassword_Validating);
            // 
            // txtUserName
            // 
            this.txtUserName.Location = new System.Drawing.Point(115, 237);
            this.txtUserName.Name = "txtUserName";
            this.txtUserName.Size = new System.Drawing.Size(165, 20);
            this.txtUserName.TabIndex = 34;
            this.txtUserName.Validating += new System.ComponentModel.CancelEventHandler(this.txtUserName_Validating);
            // 
            // btnUpdate
            // 
            this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnUpdate.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdate.Location = new System.Drawing.Point(675, 384);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(154, 35);
            this.btnUpdate.TabIndex = 33;
            this.btnUpdate.Text = "Update User";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnClose
            // 
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Location = new System.Drawing.Point(835, 384);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(100, 35);
            this.btnClose.TabIndex = 32;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // gbPermissions
            // 
            this.gbPermissions.Controls.Add(this.rbAllExecptUsers);
            this.gbPermissions.Controls.Add(this.rbProductsSuppStockIn);
            this.gbPermissions.Controls.Add(this.rbProductAndSuppliers);
            this.gbPermissions.Controls.Add(this.rbProductsOnly);
            this.gbPermissions.Controls.Add(this.rbAll);
            this.gbPermissions.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbPermissions.Location = new System.Drawing.Point(489, 12);
            this.gbPermissions.Name = "gbPermissions";
            this.gbPermissions.Size = new System.Drawing.Size(432, 251);
            this.gbPermissions.TabIndex = 31;
            this.gbPermissions.TabStop = false;
            this.gbPermissions.Text = "Permissions";
            // 
            // rbAllExecptUsers
            // 
            this.rbAllExecptUsers.AutoSize = true;
            this.rbAllExecptUsers.Location = new System.Drawing.Point(6, 199);
            this.rbAllExecptUsers.Name = "rbAllExecptUsers";
            this.rbAllExecptUsers.Size = new System.Drawing.Size(424, 44);
            this.rbAllExecptUsers.TabIndex = 22;
            this.rbAllExecptUsers.TabStop = true;
            this.rbAllExecptUsers.Tag = "8";
            this.rbAllExecptUsers.Text = "Manage Products , Suppliers , StockIn , StockOut\r\n Only";
            this.rbAllExecptUsers.UseVisualStyleBackColor = true;
            // 
            // rbProductsSuppStockIn
            // 
            this.rbProductsSuppStockIn.AutoSize = true;
            this.rbProductsSuppStockIn.Location = new System.Drawing.Point(6, 145);
            this.rbProductsSuppStockIn.Name = "rbProductsSuppStockIn";
            this.rbProductsSuppStockIn.Size = new System.Drawing.Size(334, 44);
            this.rbProductsSuppStockIn.TabIndex = 21;
            this.rbProductsSuppStockIn.TabStop = true;
            this.rbProductsSuppStockIn.Tag = "4";
            this.rbProductsSuppStockIn.Text = "Manage Products , Suppliers , StockIn\r\n Only";
            this.rbProductsSuppStockIn.UseVisualStyleBackColor = true;
            // 
            // rbProductAndSuppliers
            // 
            this.rbProductAndSuppliers.AutoSize = true;
            this.rbProductAndSuppliers.Location = new System.Drawing.Point(6, 107);
            this.rbProductAndSuppliers.Name = "rbProductAndSuppliers";
            this.rbProductAndSuppliers.Size = new System.Drawing.Size(297, 24);
            this.rbProductAndSuppliers.TabIndex = 20;
            this.rbProductAndSuppliers.TabStop = true;
            this.rbProductAndSuppliers.Tag = "2";
            this.rbProductAndSuppliers.Text = "Manage Products , Suppliers Only";
            this.rbProductAndSuppliers.UseVisualStyleBackColor = true;
            // 
            // rbProductsOnly
            // 
            this.rbProductsOnly.AutoSize = true;
            this.rbProductsOnly.Location = new System.Drawing.Point(6, 67);
            this.rbProductsOnly.Name = "rbProductsOnly";
            this.rbProductsOnly.Size = new System.Drawing.Size(207, 24);
            this.rbProductsOnly.TabIndex = 19;
            this.rbProductsOnly.TabStop = true;
            this.rbProductsOnly.Tag = "1";
            this.rbProductsOnly.Text = "Manage Products Only";
            this.rbProductsOnly.UseVisualStyleBackColor = true;
            // 
            // rbAll
            // 
            this.rbAll.AutoSize = true;
            this.rbAll.Location = new System.Drawing.Point(6, 31);
            this.rbAll.Name = "rbAll";
            this.rbAll.Size = new System.Drawing.Size(47, 24);
            this.rbAll.TabIndex = 0;
            this.rbAll.TabStop = true;
            this.rbAll.Tag = "-1";
            this.rbAll.Text = "All";
            this.rbAll.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(12, 295);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(90, 20);
            this.label3.TabIndex = 30;
            this.label3.Text = "Password : ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(12, 235);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(97, 20);
            this.label2.TabIndex = 29;
            this.label2.Text = "UserName : ";
            // 
            // lblFormAddress
            // 
            this.lblFormAddress.AutoSize = true;
            this.lblFormAddress.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFormAddress.ForeColor = System.Drawing.Color.Red;
            this.lblFormAddress.Location = new System.Drawing.Point(308, 119);
            this.lblFormAddress.Name = "lblFormAddress";
            this.lblFormAddress.Size = new System.Drawing.Size(114, 24);
            this.lblFormAddress.TabIndex = 25;
            this.lblFormAddress.Text = "Update User";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pictureBox1.Image = global::WareHouse.Properties.Resources.reload;
            this.pictureBox1.Location = new System.Drawing.Point(281, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(155, 104);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 26;
            this.pictureBox1.TabStop = false;
            // 
            // button2
            // 
            this.button2.BackgroundImage = global::WareHouse.Properties.Resources.person;
            this.button2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.button2.ImageAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.button2.Location = new System.Drawing.Point(214, 170);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(97, 44);
            this.button2.TabIndex = 51;
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // txtID
            // 
            this.txtID.Location = new System.Drawing.Point(90, 181);
            this.txtID.Name = "txtID";
            this.txtID.Size = new System.Drawing.Size(100, 20);
            this.txtID.TabIndex = 50;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(12, 181);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(72, 20);
            this.label4.TabIndex = 49;
            this.label4.Text = "UserID : ";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.rbNoIsActive);
            this.groupBox1.Controls.Add(this.rbYesIsActive);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(16, 357);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(350, 62);
            this.groupBox1.TabIndex = 52;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Is Active ";
            // 
            // rbYesIsActive
            // 
            this.rbYesIsActive.AutoSize = true;
            this.rbYesIsActive.Location = new System.Drawing.Point(127, 25);
            this.rbYesIsActive.Name = "rbYesIsActive";
            this.rbYesIsActive.Size = new System.Drawing.Size(58, 24);
            this.rbYesIsActive.TabIndex = 1;
            this.rbYesIsActive.TabStop = true;
            this.rbYesIsActive.Tag = "";
            this.rbYesIsActive.Text = "Yes";
            this.rbYesIsActive.UseVisualStyleBackColor = true;
            // 
            // rbNoIsActive
            // 
            this.rbNoIsActive.AutoSize = true;
            this.rbNoIsActive.Location = new System.Drawing.Point(254, 25);
            this.rbNoIsActive.Name = "rbNoIsActive";
            this.rbNoIsActive.Size = new System.Drawing.Size(49, 24);
            this.rbNoIsActive.TabIndex = 2;
            this.rbNoIsActive.TabStop = true;
            this.rbNoIsActive.Tag = "";
            this.rbNoIsActive.Text = "No";
            this.rbNoIsActive.UseVisualStyleBackColor = true;
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // frmUpdateUser
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(951, 450);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.txtID);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.txtUserName);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.gbPermissions);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.lblFormAddress);
            this.Name = "frmUpdateUser";
            this.Text = "frmUpdateUser";
            this.Load += new System.EventHandler(this.frmUpdateUser_Load);
            this.gbPermissions.ResumeLayout(false);
            this.gbPermissions.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.TextBox txtUserName;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.GroupBox gbPermissions;
        private System.Windows.Forms.RadioButton rbAllExecptUsers;
        private System.Windows.Forms.RadioButton rbProductsSuppStockIn;
        private System.Windows.Forms.RadioButton rbProductAndSuppliers;
        private System.Windows.Forms.RadioButton rbProductsOnly;
        private System.Windows.Forms.RadioButton rbAll;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lblFormAddress;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.TextBox txtID;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton rbYesIsActive;
        private System.Windows.Forms.RadioButton rbNoIsActive;
        private System.Windows.Forms.ErrorProvider errorProvider1;
    }
}