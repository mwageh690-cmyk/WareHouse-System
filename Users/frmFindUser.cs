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
    public partial class frmFindUser : Form
    {
        public frmFindUser()
        {
            InitializeComponent();
        }

        public frmFindUser(int ID)
        {
            InitializeComponent();
            LoadUserInfo(ID);
            txtID.Enabled = false;
            button1.Enabled = false;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtID_Validating(object sender, CancelEventArgs e)
        {

        }

        private void frmFindUser_Load(object sender, EventArgs e)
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

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtID.Text) || !int.TryParse(txtID.Text, out int ID))

            {
                errorProvider1.SetError(txtID, "This Field Is Required and Must Be Number");


                EmptyUserInfo();


            }
            else
            {
                errorProvider1.SetError(txtID, "");
                button1.Enabled = true;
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
    }
}
