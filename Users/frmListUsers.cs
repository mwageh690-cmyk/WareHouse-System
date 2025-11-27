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
    public partial class frmListUsers : Form
    {
        private DataTable _dtAllUsers;
        public frmListUsers()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmListUsers_Load(object sender, EventArgs e)
        {
            _dtAllUsers = clsUserBussiness.GetAllUsers();
            dgvProducts.DataSource = _dtAllUsers;

            lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();
            if (dgvProducts.Rows.Count > 0)
            {

                dgvProducts.Columns[0].HeaderText = "UserID";
                dgvProducts.Columns[0].Width = 120;

                dgvProducts.Columns[1].HeaderText = "UserName";
                dgvProducts.Columns[1].Width = 250;

                dgvProducts.Columns[2].HeaderText = "UserPermissions";
                dgvProducts.Columns[2].Width = 350;

                dgvProducts.Columns[3].HeaderText = "IsActive";
                dgvProducts.Columns[3].Width = 150;

           
            }

            cbFilterBy.SelectedIndex = 0;
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";
            //Map Selected Filter to real Column name 
            switch (cbFilterBy.Text)
            {

                case "UserID":
                    FilterColumn = "UserID";
                    break;

                case "UserName":
                    FilterColumn = "UserName";
                    break;


                case "UserPermissions":
                    FilterColumn = "UserPermissions";
                    break;

                case "IsActive":
                    FilterColumn = "IsActive";
                    break;

               

                default:
                    FilterColumn = "None";
                    break;

            }

            //Reset the filters in case nothing selected or filter value conains nothing.
            if (txtFilterValue.Text.Trim() == "" || FilterColumn == "None")
            {
                _dtAllUsers.DefaultView.RowFilter = "";
                lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();
                return;
            }


            if (FilterColumn == "UserID")
                //in this case we deal with integer not string.
                _dtAllUsers.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilterValue.Text.Trim());
            else
                _dtAllUsers.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilterValue.Text.Trim());

            lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilterValue.Visible = (cbFilterBy.Text != "None");

            if (txtFilterValue.Visible)
            {
                txtFilterValue.Text = "";
                txtFilterValue.Focus();
            }

            _dtAllUsers.DefaultView.RowFilter = "";
            lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmAddNewUser frm = new frmAddNewUser();
            frm.ShowDialog();
            _RefreshData();
        }

        private void _RefreshData()
        {
            _dtAllUsers = clsUserBussiness.GetAllUsers();
            dgvProducts.DataSource = _dtAllUsers;
            lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();
        }
    }
}
