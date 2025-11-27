namespace WareHouse.Users
{
    partial class frmAddNewUser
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
            this.lblFormAddress = new System.Windows.Forms.Label();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.lblUserID = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.gbPermissions = new System.Windows.Forms.GroupBox();
            this.rbAllExecptUsers = new System.Windows.Forms.RadioButton();
            this.rbProductsSuppStockIn = new System.Windows.Forms.RadioButton();
            this.rbProductAndSuppliers = new System.Windows.Forms.RadioButton();
            this.rbProductsOnly = new System.Windows.Forms.RadioButton();
            this.rbAll = new System.Windows.Forms.RadioButton();
            this.button1 = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.txtUserName = new System.Windows.Forms.TextBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.gbPermissions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // lblFormAddress
            // 
            this.lblFormAddress.AutoSize = true;
            this.lblFormAddress.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFormAddress.ForeColor = System.Drawing.Color.Red;
            this.lblFormAddress.Location = new System.Drawing.Point(305, 119);
            this.lblFormAddress.Name = "lblFormAddress";
            this.lblFormAddress.Size = new System.Drawing.Size(133, 24);
            this.lblFormAddress.TabIndex = 4;
            this.lblFormAddress.Text = "Add New User";
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // lblUserID
            // 
            this.lblUserID.AutoSize = true;
            this.lblUserID.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUserID.Location = new System.Drawing.Point(106, 153);
            this.lblUserID.Name = "lblUserID";
            this.lblUserID.Size = new System.Drawing.Size(40, 24);
            this.lblUserID.TabIndex = 15;
            this.lblUserID.Text = "???";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 157);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(72, 20);
            this.label1.TabIndex = 14;
            this.label1.Text = "UserID : ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(12, 211);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(97, 20);
            this.label2.TabIndex = 16;
            this.label2.Text = "UserName : ";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(12, 271);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(90, 20);
            this.label3.TabIndex = 17;
            this.label3.Text = "Password : ";
            // 
            // gbPermissions
            // 
            this.gbPermissions.Controls.Add(this.rbAllExecptUsers);
            this.gbPermissions.Controls.Add(this.rbProductsSuppStockIn);
            this.gbPermissions.Controls.Add(this.rbProductAndSuppliers);
            this.gbPermissions.Controls.Add(this.rbProductsOnly);
            this.gbPermissions.Controls.Add(this.rbAll);
            this.gbPermissions.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbPermissions.Location = new System.Drawing.Point(504, 12);
            this.gbPermissions.Name = "gbPermissions";
            this.gbPermissions.Size = new System.Drawing.Size(432, 251);
            this.gbPermissions.TabIndex = 18;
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
            // button1
            // 
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(681, 291);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(154, 35);
            this.button1.TabIndex = 22;
            this.button1.Text = "Add New User";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnClose
            // 
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Location = new System.Drawing.Point(841, 291);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(100, 35);
            this.btnClose.TabIndex = 21;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // txtUserName
            // 
            this.txtUserName.Location = new System.Drawing.Point(115, 213);
            this.txtUserName.Name = "txtUserName";
            this.txtUserName.Size = new System.Drawing.Size(165, 20);
            this.txtUserName.TabIndex = 23;
            this.txtUserName.Validating += new System.ComponentModel.CancelEventHandler(this.txtUserName_Validating);
            // 
            // txtPassword
            // 
            this.txtPassword.Location = new System.Drawing.Point(115, 271);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '*';
            this.txtPassword.Size = new System.Drawing.Size(165, 20);
            this.txtPassword.TabIndex = 24;
            this.txtPassword.Validating += new System.ComponentModel.CancelEventHandler(this.txtPassword_Validating);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pictureBox1.Image = global::WareHouse.Properties.Resources.Add_New_User;
            this.pictureBox1.Location = new System.Drawing.Point(296, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(155, 104);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 5;
            this.pictureBox1.TabStop = false;
            // 
            // frmAddNewUser
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(950, 375);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.txtUserName);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.gbPermissions);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lblUserID);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.lblFormAddress);
            this.Name = "frmAddNewUser";
            this.Text = "frmAddNewUser";
            this.Load += new System.EventHandler(this.frmAddNewUser_Load);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.gbPermissions.ResumeLayout(false);
            this.gbPermissions.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lblFormAddress;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.GroupBox gbPermissions;
        private System.Windows.Forms.RadioButton rbProductsOnly;
        private System.Windows.Forms.RadioButton rbAll;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblUserID;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.RadioButton rbProductAndSuppliers;
        private System.Windows.Forms.RadioButton rbAllExecptUsers;
        private System.Windows.Forms.RadioButton rbProductsSuppStockIn;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.TextBox txtUserName;
    }
}