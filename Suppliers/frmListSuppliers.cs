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

namespace WareHouse.Suppliers
{
    public partial class frmListSuppliers : Form
    {
        private DataTable _dtAllSuppliers;
        public frmListSuppliers()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmListSuppliers_Load(object sender, EventArgs e)
        {
            _dtAllSuppliers = clsSuppliersBussiness.GetAllSuppliers();
            dgvProducts.DataSource = _dtAllSuppliers;

            lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();
            if (dgvProducts.Rows.Count > 0)
            {

                dgvProducts.Columns[0].HeaderText = "SupplierID";
                dgvProducts.Columns[0].Width = 250;

                dgvProducts.Columns[1].HeaderText = "SupplierName";
                dgvProducts.Columns[1].Width = 250;

                dgvProducts.Columns[2].HeaderText = "Phone";
                dgvProducts.Columns[2].Width = 250;

                dgvProducts.Columns[3].HeaderText = "Address";
                dgvProducts.Columns[3].Width = 250;
               
            }

            cbFilterBy.SelectedIndex = 0;
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilterValue.Visible = (cbFilterBy.Text != "None");

            if (txtFilterValue.Visible)
            {
                txtFilterValue.Text = "";
                txtFilterValue.Focus();
            }

            _dtAllSuppliers.DefaultView.RowFilter = "";
            lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";
            switch (cbFilterBy.Text)
            {

                case "SupplierID":
                    FilterColumn = "SupplierID";
                    break;

                case "SupplierName":
                    FilterColumn = "SupplierName";
                    break;


                case "Phone":
                    FilterColumn = "Phone";
                    break;

                case "Address":
                    FilterColumn = "Address";
                    break;

               


                default:
                    FilterColumn = "None";
                    break;

            }

            //Reset the filters in case nothing selected or filter value conains nothing.
            if (txtFilterValue.Text.Trim() == "" || FilterColumn == "None")
            {
                _dtAllSuppliers.DefaultView.RowFilter = "";
                lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();
                return;
            }


            if (FilterColumn == "SupplierID")
                //in this case we deal with integer not string.
                _dtAllSuppliers.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilterValue.Text.Trim());
            else
                _dtAllSuppliers.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilterValue.Text.Trim());

            lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();
        }
    }
}
