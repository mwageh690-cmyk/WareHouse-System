namespace WareHouse
{
    partial class frmMain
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
            this.msMainMenue = new System.Windows.Forms.MenuStrip();
            this.productsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.addNewProductToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.updateProductToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.deleteProductToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.findProductToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.showProductsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.suppliersToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.addNewSupplierToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.updateSupplierToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.deleteSupplierToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.finToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.showSuppliersToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.stockInToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.supplyProductToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.showAllToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.stockOutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.issuingProductToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.showAllIssuingOperationsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.usersToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.AddNewUser = new System.Windows.Forms.ToolStripMenuItem();
            this.UpdateUser = new System.Windows.Forms.ToolStripMenuItem();
            this.FindUser = new System.Windows.Forms.ToolStripMenuItem();
            this.DeleteUser = new System.Windows.Forms.ToolStripMenuItem();
            this.showUsersListToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.signOutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.currentUserInfoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.signOutToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.msMainMenue.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // msMainMenue
            // 
            this.msMainMenue.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.productsToolStripMenuItem,
            this.suppliersToolStripMenuItem,
            this.toolStripMenuItem1,
            this.stockInToolStripMenuItem,
            this.stockOutToolStripMenuItem,
            this.usersToolStripMenuItem,
            this.signOutToolStripMenuItem});
            this.msMainMenue.Location = new System.Drawing.Point(0, 0);
            this.msMainMenue.Name = "msMainMenue";
            this.msMainMenue.Size = new System.Drawing.Size(1370, 72);
            this.msMainMenue.TabIndex = 1;
            this.msMainMenue.Text = "msMainMenue";
            // 
            // productsToolStripMenuItem
            // 
            this.productsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.addNewProductToolStripMenuItem,
            this.updateProductToolStripMenuItem,
            this.deleteProductToolStripMenuItem,
            this.findProductToolStripMenuItem,
            this.showProductsToolStripMenuItem});
            this.productsToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.productsToolStripMenuItem.Image = global::WareHouse.Properties.Resources.box__1_;
            this.productsToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.productsToolStripMenuItem.Name = "productsToolStripMenuItem";
            this.productsToolStripMenuItem.Size = new System.Drawing.Size(153, 68);
            this.productsToolStripMenuItem.Tag = "1";
            this.productsToolStripMenuItem.Text = "Products";
            // 
            // addNewProductToolStripMenuItem
            // 
            this.addNewProductToolStripMenuItem.Image = global::WareHouse.Properties.Resources.Add_New_Product_32;
            this.addNewProductToolStripMenuItem.Name = "addNewProductToolStripMenuItem";
            this.addNewProductToolStripMenuItem.Size = new System.Drawing.Size(214, 26);
            this.addNewProductToolStripMenuItem.Text = "&Add New Product";
            this.addNewProductToolStripMenuItem.Click += new System.EventHandler(this.addNewProductToolStripMenuItem_Click);
            // 
            // updateProductToolStripMenuItem
            // 
            this.updateProductToolStripMenuItem.Image = global::WareHouse.Properties.Resources.Update_Product;
            this.updateProductToolStripMenuItem.Name = "updateProductToolStripMenuItem";
            this.updateProductToolStripMenuItem.Size = new System.Drawing.Size(214, 26);
            this.updateProductToolStripMenuItem.Text = "&Update Product";
            this.updateProductToolStripMenuItem.Click += new System.EventHandler(this.updateProductToolStripMenuItem_Click);
            // 
            // deleteProductToolStripMenuItem
            // 
            this.deleteProductToolStripMenuItem.Image = global::WareHouse.Properties.Resources.remove_product;
            this.deleteProductToolStripMenuItem.Name = "deleteProductToolStripMenuItem";
            this.deleteProductToolStripMenuItem.Size = new System.Drawing.Size(214, 26);
            this.deleteProductToolStripMenuItem.Text = "&Delete Product";
            this.deleteProductToolStripMenuItem.Click += new System.EventHandler(this.deleteProductToolStripMenuItem_Click);
            // 
            // findProductToolStripMenuItem
            // 
            this.findProductToolStripMenuItem.Image = global::WareHouse.Properties.Resources.search;
            this.findProductToolStripMenuItem.Name = "findProductToolStripMenuItem";
            this.findProductToolStripMenuItem.Size = new System.Drawing.Size(214, 26);
            this.findProductToolStripMenuItem.Text = "&Find Product";
            this.findProductToolStripMenuItem.Click += new System.EventHandler(this.findProductToolStripMenuItem_Click);
            // 
            // showProductsToolStripMenuItem
            // 
            this.showProductsToolStripMenuItem.Image = global::WareHouse.Properties.Resources.box;
            this.showProductsToolStripMenuItem.Name = "showProductsToolStripMenuItem";
            this.showProductsToolStripMenuItem.Size = new System.Drawing.Size(214, 26);
            this.showProductsToolStripMenuItem.Text = "&Show Products";
            this.showProductsToolStripMenuItem.Click += new System.EventHandler(this.showProductsToolStripMenuItem_Click);
            // 
            // suppliersToolStripMenuItem
            // 
            this.suppliersToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.addNewSupplierToolStripMenuItem,
            this.updateSupplierToolStripMenuItem,
            this.deleteSupplierToolStripMenuItem,
            this.finToolStripMenuItem,
            this.showSuppliersToolStripMenuItem});
            this.suppliersToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.suppliersToolStripMenuItem.Image = global::WareHouse.Properties.Resources.organization_structure;
            this.suppliersToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.suppliersToolStripMenuItem.Name = "suppliersToolStripMenuItem";
            this.suppliersToolStripMenuItem.Size = new System.Drawing.Size(157, 68);
            this.suppliersToolStripMenuItem.Tag = "2";
            this.suppliersToolStripMenuItem.Text = "Suppliers";
            // 
            // addNewSupplierToolStripMenuItem
            // 
            this.addNewSupplierToolStripMenuItem.Image = global::WareHouse.Properties.Resources.people;
            this.addNewSupplierToolStripMenuItem.Name = "addNewSupplierToolStripMenuItem";
            this.addNewSupplierToolStripMenuItem.Size = new System.Drawing.Size(218, 26);
            this.addNewSupplierToolStripMenuItem.Text = "Add New Supplier";
            this.addNewSupplierToolStripMenuItem.Click += new System.EventHandler(this.addNewSupplierToolStripMenuItem_Click);
            // 
            // updateSupplierToolStripMenuItem
            // 
            this.updateSupplierToolStripMenuItem.Image = global::WareHouse.Properties.Resources.reload;
            this.updateSupplierToolStripMenuItem.Name = "updateSupplierToolStripMenuItem";
            this.updateSupplierToolStripMenuItem.Size = new System.Drawing.Size(218, 26);
            this.updateSupplierToolStripMenuItem.Text = "Update Supplier";
            this.updateSupplierToolStripMenuItem.Click += new System.EventHandler(this.updateSupplierToolStripMenuItem_Click);
            // 
            // deleteSupplierToolStripMenuItem
            // 
            this.deleteSupplierToolStripMenuItem.Image = global::WareHouse.Properties.Resources.user;
            this.deleteSupplierToolStripMenuItem.Name = "deleteSupplierToolStripMenuItem";
            this.deleteSupplierToolStripMenuItem.Size = new System.Drawing.Size(218, 26);
            this.deleteSupplierToolStripMenuItem.Text = "Delete Supplier";
            this.deleteSupplierToolStripMenuItem.Click += new System.EventHandler(this.deleteSupplierToolStripMenuItem_Click);
            // 
            // finToolStripMenuItem
            // 
            this.finToolStripMenuItem.Image = global::WareHouse.Properties.Resources.person;
            this.finToolStripMenuItem.Name = "finToolStripMenuItem";
            this.finToolStripMenuItem.Size = new System.Drawing.Size(218, 26);
            this.finToolStripMenuItem.Text = "Find Supplier";
            this.finToolStripMenuItem.Click += new System.EventHandler(this.finToolStripMenuItem_Click);
            // 
            // showSuppliersToolStripMenuItem
            // 
            this.showSuppliersToolStripMenuItem.Image = global::WareHouse.Properties.Resources.Users;
            this.showSuppliersToolStripMenuItem.Name = "showSuppliersToolStripMenuItem";
            this.showSuppliersToolStripMenuItem.Size = new System.Drawing.Size(218, 26);
            this.showSuppliersToolStripMenuItem.Text = "Show Suppliers";
            this.showSuppliersToolStripMenuItem.Click += new System.EventHandler(this.showSuppliersToolStripMenuItem_Click);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(22, 68);
            this.toolStripMenuItem1.Text = " ";
            // 
            // stockInToolStripMenuItem
            // 
            this.stockInToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.supplyProductToolStripMenuItem,
            this.showAllToolStripMenuItem});
            this.stockInToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.stockInToolStripMenuItem.Image = global::WareHouse.Properties.Resources.importation;
            this.stockInToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.stockInToolStripMenuItem.Name = "stockInToolStripMenuItem";
            this.stockInToolStripMenuItem.Size = new System.Drawing.Size(147, 68);
            this.stockInToolStripMenuItem.Tag = "4";
            this.stockInToolStripMenuItem.Text = "Stock In";
            // 
            // supplyProductToolStripMenuItem
            // 
            this.supplyProductToolStripMenuItem.Image = global::WareHouse.Properties.Resources.SupplyProduct;
            this.supplyProductToolStripMenuItem.Name = "supplyProductToolStripMenuItem";
            this.supplyProductToolStripMenuItem.Size = new System.Drawing.Size(290, 26);
            this.supplyProductToolStripMenuItem.Text = "Supply Product";
            this.supplyProductToolStripMenuItem.Click += new System.EventHandler(this.supplyProductToolStripMenuItem_Click);
            // 
            // showAllToolStripMenuItem
            // 
            this.showAllToolStripMenuItem.Image = global::WareHouse.Properties.Resources.importation;
            this.showAllToolStripMenuItem.Name = "showAllToolStripMenuItem";
            this.showAllToolStripMenuItem.Size = new System.Drawing.Size(290, 26);
            this.showAllToolStripMenuItem.Text = "Show All Supply operations";
            this.showAllToolStripMenuItem.Click += new System.EventHandler(this.showAllToolStripMenuItem_Click);
            // 
            // stockOutToolStripMenuItem
            // 
            this.stockOutToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.issuingProductToolStripMenuItem,
            this.showAllIssuingOperationsToolStripMenuItem});
            this.stockOutToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.stockOutToolStripMenuItem.Image = global::WareHouse.Properties.Resources.exportation;
            this.stockOutToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.stockOutToolStripMenuItem.Name = "stockOutToolStripMenuItem";
            this.stockOutToolStripMenuItem.Size = new System.Drawing.Size(160, 68);
            this.stockOutToolStripMenuItem.Tag = "8";
            this.stockOutToolStripMenuItem.Text = "Stock Out";
            // 
            // issuingProductToolStripMenuItem
            // 
            this.issuingProductToolStripMenuItem.Image = global::WareHouse.Properties.Resources.export_Product;
            this.issuingProductToolStripMenuItem.Name = "issuingProductToolStripMenuItem";
            this.issuingProductToolStripMenuItem.Size = new System.Drawing.Size(293, 26);
            this.issuingProductToolStripMenuItem.Text = "Issuing Product";
            this.issuingProductToolStripMenuItem.Click += new System.EventHandler(this.issuingProductToolStripMenuItem_Click);
            // 
            // showAllIssuingOperationsToolStripMenuItem
            // 
            this.showAllIssuingOperationsToolStripMenuItem.Image = global::WareHouse.Properties.Resources.exportation;
            this.showAllIssuingOperationsToolStripMenuItem.Name = "showAllIssuingOperationsToolStripMenuItem";
            this.showAllIssuingOperationsToolStripMenuItem.Size = new System.Drawing.Size(293, 26);
            this.showAllIssuingOperationsToolStripMenuItem.Text = "Show All Issuing Operations";
            this.showAllIssuingOperationsToolStripMenuItem.Click += new System.EventHandler(this.showAllIssuingOperationsToolStripMenuItem_Click);
            // 
            // usersToolStripMenuItem
            // 
            this.usersToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.AddNewUser,
            this.UpdateUser,
            this.FindUser,
            this.DeleteUser,
            this.showUsersListToolStripMenuItem});
            this.usersToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.usersToolStripMenuItem.Image = global::WareHouse.Properties.Resources.Users;
            this.usersToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.usersToolStripMenuItem.Name = "usersToolStripMenuItem";
            this.usersToolStripMenuItem.Size = new System.Drawing.Size(127, 68);
            this.usersToolStripMenuItem.Text = "Users";
            // 
            // AddNewUser
            // 
            this.AddNewUser.Image = global::WareHouse.Properties.Resources.Add_New_User;
            this.AddNewUser.Name = "AddNewUser";
            this.AddNewUser.Size = new System.Drawing.Size(197, 26);
            this.AddNewUser.Text = "Add New User";
            this.AddNewUser.Click += new System.EventHandler(this.AddNewUser_Click);
            // 
            // UpdateUser
            // 
            this.UpdateUser.Image = global::WareHouse.Properties.Resources.user_refresh_17701835;
            this.UpdateUser.Name = "UpdateUser";
            this.UpdateUser.Size = new System.Drawing.Size(197, 26);
            this.UpdateUser.Text = "Update User";
            this.UpdateUser.Click += new System.EventHandler(this.UpdateUser_Click);
            // 
            // FindUser
            // 
            this.FindUser.Image = global::WareHouse.Properties.Resources.person;
            this.FindUser.Name = "FindUser";
            this.FindUser.Size = new System.Drawing.Size(197, 26);
            this.FindUser.Text = "Find User";
            this.FindUser.Click += new System.EventHandler(this.FindUser_Click);
            // 
            // DeleteUser
            // 
            this.DeleteUser.Image = global::WareHouse.Properties.Resources.user;
            this.DeleteUser.Name = "DeleteUser";
            this.DeleteUser.Size = new System.Drawing.Size(197, 26);
            this.DeleteUser.Text = "Delete User";
            this.DeleteUser.Click += new System.EventHandler(this.DeleteUser_Click);
            // 
            // showUsersListToolStripMenuItem
            // 
            this.showUsersListToolStripMenuItem.Image = global::WareHouse.Properties.Resources.Users;
            this.showUsersListToolStripMenuItem.Name = "showUsersListToolStripMenuItem";
            this.showUsersListToolStripMenuItem.Size = new System.Drawing.Size(197, 26);
            this.showUsersListToolStripMenuItem.Text = "Show Users List";
            this.showUsersListToolStripMenuItem.Click += new System.EventHandler(this.showUsersListToolStripMenuItem_Click);
            // 
            // signOutToolStripMenuItem
            // 
            this.signOutToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.currentUserInfoToolStripMenuItem,
            this.signOutToolStripMenuItem1});
            this.signOutToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.signOutToolStripMenuItem.Image = global::WareHouse.Properties.Resources.Account_Settings;
            this.signOutToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.signOutToolStripMenuItem.Name = "signOutToolStripMenuItem";
            this.signOutToolStripMenuItem.Size = new System.Drawing.Size(215, 68);
            this.signOutToolStripMenuItem.Text = "Account Settings";
            // 
            // currentUserInfoToolStripMenuItem
            // 
            this.currentUserInfoToolStripMenuItem.Image = global::WareHouse.Properties.Resources.Users;
            this.currentUserInfoToolStripMenuItem.Name = "currentUserInfoToolStripMenuItem";
            this.currentUserInfoToolStripMenuItem.Size = new System.Drawing.Size(210, 26);
            this.currentUserInfoToolStripMenuItem.Text = "Current User Info";
            this.currentUserInfoToolStripMenuItem.Click += new System.EventHandler(this.currentUserInfoToolStripMenuItem_Click);
            // 
            // signOutToolStripMenuItem1
            // 
            this.signOutToolStripMenuItem1.Image = global::WareHouse.Properties.Resources.exit;
            this.signOutToolStripMenuItem1.Name = "signOutToolStripMenuItem1";
            this.signOutToolStripMenuItem1.Size = new System.Drawing.Size(210, 26);
            this.signOutToolStripMenuItem1.Text = "Sign Out";
            this.signOutToolStripMenuItem1.Click += new System.EventHandler(this.signOutToolStripMenuItem1_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox1.Image = global::WareHouse.Properties.Resources.WarehouseSystemPic;
            this.pictureBox1.Location = new System.Drawing.Point(0, 72);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1370, 677);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.HotTrack;
            this.ClientSize = new System.Drawing.Size(1370, 749);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.msMainMenue);
            this.MainMenuStrip = this.msMainMenue;
            this.Name = "frmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Main";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmMain_Load);
            this.msMainMenue.ResumeLayout(false);
            this.msMainMenue.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.MenuStrip msMainMenue;
        private System.Windows.Forms.ToolStripMenuItem productsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem addNewProductToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem updateProductToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem deleteProductToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem findProductToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem suppliersToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem addNewSupplierToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem updateSupplierToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem deleteSupplierToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem finToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem stockInToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem stockOutToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem usersToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem AddNewUser;
        private System.Windows.Forms.ToolStripMenuItem UpdateUser;
        private System.Windows.Forms.ToolStripMenuItem FindUser;
        private System.Windows.Forms.ToolStripMenuItem DeleteUser;
        private System.Windows.Forms.ToolStripMenuItem signOutToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem currentUserInfoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem signOutToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem showProductsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem showSuppliersToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem supplyProductToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem showAllToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem issuingProductToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem showAllIssuingOperationsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem showUsersListToolStripMenuItem;
    }
}

