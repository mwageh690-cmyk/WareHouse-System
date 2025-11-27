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
    public partial class frmDeleteUser : Form
    {
        public frmDeleteUser()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        public void EmptyUserInfo()
        {
            txtID.Text = "";
            lblUserName.Text = "???";
            lblPermissions.Text = "???";
            lblIsActive.Text = "???";
        }

        private string GetPermissionsString(int Permission)
        {
            string Text = "";
            switch (Permission)
            {
                case -1:
                    Text = "All";
                    break;
                case 1:
                    Text = "Manage Products Only";
                    break;
                case 2:
                    Text = "Manage Products And Suppliers Only";
                    break;
                case 4:
                    Text = "Manage Products , Suppliers And StockIn Only";
                    break;
                case 8:
                    Text = "Manage Products , Suppliers , StockIn , And StockOut Only";
                    break;

                default:
                    Text = "UnKnown Permission";
                    break;

            }

            return Text;
        }

        private string GetIsActiveString(bool IsActive)
        {
            string Text = "";

            if (IsActive)
            {
                Text = "Yes";
            }
            else
            {
                Text = "No";
            }
            return Text;
        }

        public bool LoadUserInfo(int ID)
        {
            clsUserBussiness User = clsUserBussiness.FindUserByID(ID);

            if (User != null)
            {
                txtID.Text = User.UserID.ToString();
                lblUserName.Text = User.UserName;
                lblPermissions.Text = GetPermissionsString(User.Permissions);
                lblIsActive.Text = GetIsActiveString(User.IsActive);

                return true;
            }
            else
            {
                EmptyUserInfo();
                return false;
            }
        }

        private void btnDeleteProduct_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are You Sure To Delete This User", "Delete User", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) == DialogResult.OK)
            {

                if (clsUserBussiness.DeleteUser(Convert.ToInt32(txtID.Text.Trim())))
                {
                    MessageBox.Show("User Deleted Successfuly!");
                    EmptyUserInfo();
                }
                else
                {
                    MessageBox.Show("Something Worng In Proccessing Deleteion!");
                }

            }
        }
    }
}
