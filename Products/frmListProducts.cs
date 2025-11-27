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

namespace WareHouse.Products
{
    public partial class frmListProducts : Form
    {
        private DataTable _dtAllProducts;
        public frmListProducts()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilterValue.Visible = (cbFilterBy.Text != "None");

            if (txtFilterValue.Visible)
            {
                txtFilterValue.Text = "";
                txtFilterValue.Focus();
            }

            _dtAllProducts.DefaultView.RowFilter = "";
            lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();
        }

        private void frmListProducts_Load(object sender, EventArgs e)
        {
            _dtAllProducts = clsProductBussiness.GetAllProducts();
            dgvProducts.DataSource = _dtAllProducts;

            lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();
            if (dgvProducts.Rows.Count > 0)
            {

                dgvProducts.Columns[0].HeaderText = "ProductID";
                dgvProducts.Columns[0].Width = 120;

                dgvProducts.Columns[1].HeaderText = "ProductName";
                dgvProducts.Columns[1].Width = 250;

                dgvProducts.Columns[2].HeaderText = "Category";
                dgvProducts.Columns[2].Width = 250;

                dgvProducts.Columns[3].HeaderText = "UnitPrice";
                dgvProducts.Columns[3].Width = 200;

                dgvProducts.Columns[4].HeaderText = "QuantityInStock";
                dgvProducts.Columns[4].Width = 200;
            }

            cbFilterBy.SelectedIndex = 0;
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";
            //Map Selected Filter to real Column name 
            switch (cbFilterBy.Text)
            {

                case "ProductID":
                    FilterColumn = "ProductID";
                    break;

                case "ProductName":
                    FilterColumn = "ProductName";
                    break;


                case "Category":
                    FilterColumn = "Category";
                    break;

                case "UnitPrice":
                    FilterColumn = "UnitPrice";
                    break;

                case "QuantityInStock":
                    FilterColumn = "QuantityInStock";
                    break;


                default:
                    FilterColumn = "None";
                    break;

            }

            //Reset the filters in case nothing selected or filter value conains nothing.
            if (txtFilterValue.Text.Trim() == "" || FilterColumn == "None")
            {
                _dtAllProducts.DefaultView.RowFilter = "";
                lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();
                return;
            }


            if (FilterColumn == "ProductID" || FilterColumn == "UnitPrice" || FilterColumn == "QuantityInStock")
                //in this case we deal with integer not string.
                _dtAllProducts.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilterValue.Text.Trim());
            else
                _dtAllProducts.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilterValue.Text.Trim());

            lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();
        }
    }
}
