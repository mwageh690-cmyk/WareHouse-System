using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WareHouse.Global_User;
using WareHouse.Login;
using WareHouse.Products;
using WareHouse.StockIn;
using WareHouse.StockOut;
using WareHouse.Suppliers;
using WareHouse.Users;

namespace WareHouse
{
    public partial class frmMain : Form
    {
        frmLogin _frmLogin;
        public frmMain(frmLogin frm)
        {
            InitializeComponent();
            _frmLogin = frm;
        }

        private void findProductToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmFindProduct frm = new frmFindProduct();
            frm.ShowDialog();
        }

        private void addNewProductToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddNewProduct frm = new frmAddNewProduct();
            frm.ShowDialog();
        }

        private void updateProductToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmUpdateProduct frm = new frmUpdateProduct();
            frm.ShowDialog();
        }

        private void deleteProductToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmDeleteProduct frm = new frmDeleteProduct();
            frm.ShowDialog();
        }

        private void showProductsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListProducts frm = new frmListProducts();
            frm.ShowDialog();
        }

        private void addNewSupplierToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddNewSupplier frm = new frmAddNewSupplier();
            frm.ShowDialog();
        }

        private void updateSupplierToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmUpdateSupplier frm = new frmUpdateSupplier();
            frm.ShowDialog();
        }

        private void deleteSupplierToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmDeleteSupplier frm = new frmDeleteSupplier();
            frm.ShowDialog();
        }

        private void finToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmFindSupplier frm = new frmFindSupplier();
            frm.ShowDialog();
        }

        private void showSuppliersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListSuppliers frm = new frmListSuppliers();
            frm.ShowDialog();
        }

        private void supplyProductToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmSupplyProduct frm = new frmSupplyProduct();
            frm.ShowDialog();
        }

        private void showAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowAllSupplyOperations frm = new frmShowAllSupplyOperations();
            frm.ShowDialog();
        }

        private void issuingProductToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmIssueProduct frm = new frmIssueProduct();
            frm.ShowDialog();
        }

        private void showAllIssuingOperationsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowAllIssueOperations frm = new frmShowAllIssueOperations();
            frm.ShowDialog();
        }

        private void FindUser_Click(object sender, EventArgs e)
        {
            frmFindUser frm = new frmFindUser();
            frm.ShowDialog();
        }

        private void AddNewUser_Click(object sender, EventArgs e)
        {
            frmAddNewUser frm = new frmAddNewUser();
            frm.ShowDialog();
        }

        private void DeleteUser_Click(object sender, EventArgs e)
        {
            frmDeleteUser frm = new frmDeleteUser();
            frm.ShowDialog();
        }

        private void showUsersListToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListUsers frm = new frmListUsers();
            frm.ShowDialog();
        }

        private void UpdateUser_Click(object sender, EventArgs e)
        {
            frmUpdateUser frm = new frmUpdateUser();
            frm.ShowDialog();
        }

        private void _PerformPermissions()
        {
            if(clsGlobalUser.currentUser.Permissions == -1)
            {
                productsToolStripMenuItem.Enabled = true;
                suppliersToolStripMenuItem.Enabled= true;
                stockInToolStripMenuItem.Enabled  = true;
                stockOutToolStripMenuItem.Enabled = true;
                usersToolStripMenuItem.Enabled =    true;
               
            }
            else if(clsGlobalUser.currentUser.Permissions == 1)
            {
                productsToolStripMenuItem.Enabled = true;
                suppliersToolStripMenuItem.Enabled = false;
                stockInToolStripMenuItem.Enabled = false  ;
                stockOutToolStripMenuItem.Enabled =false  ;
                usersToolStripMenuItem.Enabled =  false   ;
               
            }
            else if(clsGlobalUser.currentUser.Permissions == 2)
            {
                productsToolStripMenuItem.Enabled = true;
                suppliersToolStripMenuItem.Enabled = true;
                stockInToolStripMenuItem.Enabled = false;
                stockOutToolStripMenuItem.Enabled = false;
                usersToolStripMenuItem.Enabled = false;
               
            }
            else if(clsGlobalUser.currentUser.Permissions == 4)
            {
                productsToolStripMenuItem.Enabled = true;
                suppliersToolStripMenuItem.Enabled = true;
                stockInToolStripMenuItem .Enabled = true;
                stockOutToolStripMenuItem.Enabled = false;
                usersToolStripMenuItem.Enabled = false;
            }
            else
            {
                productsToolStripMenuItem.Enabled = true;
                suppliersToolStripMenuItem.Enabled = true;
                stockInToolStripMenuItem.Enabled = true;
                stockOutToolStripMenuItem.Enabled = true;
                usersToolStripMenuItem.Enabled = false;

            }
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            _PerformPermissions();
        }

        private void currentUserInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmFindUser frm = new frmFindUser(clsGlobalUser.currentUser.UserID);
            
            frm.ShowDialog();
        }

        private void signOutToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            this.Hide();
            clsGlobalUser.currentUser = null;
            frmLogin frm = new frmLogin();
            frm.ShowDialog();
        }
    }
}
