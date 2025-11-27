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
    public partial class frmUpdateUser : Form
    {
        clsUserBussiness user;
        public frmUpdateUser()
        {
            InitializeComponent();
        }

        private void frmUpdateUser_Load(object sender, EventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public void EmptyUserInfo()
        {
            txtID.Text = "";
            txtUserName.Text = "";
            txtPassword.Text = "";
            groupBox1.Enabled = false;
            gbPermissions.Enabled = false;
        }

        public bool LoadUserInfo(int ID)
        {
            user = clsUserBussiness.FindUserByID(ID);
            if(user != null)
            {
                gbPermissions.Enabled = true;
                LoadPermission();
                groupBox1.Enabled = true;
                LoadIsActive();
                txtUserName.Text = user.UserName;
                txtPassword.Text = user.Password;
                return true;
            }
            else
            {
                return false;
            }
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

        private bool GetIsActive()
        {
            if (rbYesIsActive.Checked)
            {
                return true;
            }
            else
            {
                return false;
            }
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

        private void LoadPermission()
        {
            if (user.Permissions == -1)
                rbAll.Checked = true;
            else if (user.Permissions == 1)
                rbProductsOnly.Checked = true;
            else if (user.Permissions == 2)
                rbProductAndSuppliers.Checked = true;
            else if (user.Permissions == 4)
                rbProductsSuppStockIn.Checked = true;
            else
                rbAllExecptUsers.Checked = true;
        }

        private void LoadIsActive()
        {
            if (user.IsActive)
            {
                rbYesIsActive.Checked = true;
            }
            else
            {
                rbNoIsActive.Checked = true;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtID.Text) || !int.TryParse(txtID.Text, out int ID))

            {
                errorProvider1.SetError(txtID, "This Field Is Required and Must Be Number");

                btnUpdate.Enabled = false;

                EmptyUserInfo();


            }
            else
            {
                errorProvider1.SetError(txtID, "");
                btnUpdate.Enabled = true;
                if (LoadUserInfo(Convert.ToInt32(txtID.Text.Trim())))
                {
                    MessageBox.Show($"Find User Successfuly With Id = {txtID.Text.Trim()} ", "Find User");
                }
                else
                {
                    MessageBox.Show($"Find User Failed With Id = {txtID.Text.Trim()} ", "Find User");
                }


            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some fileds are not valide!, put the mouse over the red icon(s) to see the erro", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {

                user.UserID = Convert.ToInt32(txtID.Text.Trim());
                user.Password = txtPassword.Text;
                user.Permissions = GetPermissionNumber();
                user.IsActive = GetIsActive();

                if (user.Save())
                {

                    MessageBox.Show($"User Updated Successfuly with ID : {user.UserID}", "Update  User");
                }
                else
                {
                    MessageBox.Show($"Proplem To Update User", "Update  User");
                }


            }
        }
    }
}
