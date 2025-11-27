using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WareHouseBussiness;

namespace WareHouse.Users
{
    public partial class frmAddNewUser : Form
    {
        public frmAddNewUser()
        {
            InitializeComponent();
        }

        private void txtUserName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtUserName.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtUserName, "This field is required!");
                return;
            }
            else
            {
                errorProvider1.SetError(txtUserName, null);
            }

        }

        private void txtPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtPassword.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtPassword, "This field is required!");
                return;
            }
            else
            {
                errorProvider1.SetError(txtPassword, null);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
           
            this.Close();
        }

        private int GetPermissionNumber()
        {
            int Number = 0;

            if (rbAll.Checked)
                Number = Convert.ToInt32(rbAll.Tag);
            else if (rbProductsOnly.Checked)
                Number = Convert.ToInt32(rbProductsOnly.Tag);
            else if (rbProductAndSuppliers.Checked)
                Number = Convert.ToInt32(rbProductAndSuppliers.Tag);
            else if (rbProductsSuppStockIn.Checked)
                Number = Convert.ToInt32(rbProductsSuppStockIn.Tag);
            else
                Number = Convert.ToInt32(rbAllExecptUsers.Tag);

            return Number;

        }


        private void button1_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some fileds are not valide!, put the mouse over the red icon(s) to see the erro", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {
                clsUserBussiness user = new clsUserBussiness();
                user.UserName = txtUserName.Text;
                user.Password = txtPassword.Text;
                user.IsActive = true;
                user.Permissions = GetPermissionNumber();
                if (user.Save())
                {
                    lblUserID.Text = user.UserID.ToString();
                    MessageBox.Show($"User Added Successfuly with ID : {user.UserID}", "Add New User");
                }
                else
                {
                    MessageBox.Show($"Proplem To Save User", "Add New User");
                }

            }
        }

        private void frmAddNewUser_Load(object sender, EventArgs e)
        {

        }
    }
}
