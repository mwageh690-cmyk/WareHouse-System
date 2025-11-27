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

namespace WareHouse.StockOut
{
    public partial class frmShowAllIssueOperations : Form
    {
        private DataTable _dtAllIssuOperations;
        public frmShowAllIssueOperations()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmShowAllIssueOperations_Load(object sender, EventArgs e)
        {
            _dtAllIssuOperations = clsStockOutBussiness.GetAllStockOutOperations();

            dgvProducts.DataSource = _dtAllIssuOperations;

            lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();
            if (dgvProducts.Rows.Count > 0)
            {

                dgvProducts.Columns[0].HeaderText = "ExitID";
                dgvProducts.Columns[0].Width = 120;

                dgvProducts.Columns[1].HeaderText = "ProductID";
                dgvProducts.Columns[1].Width = 120;

                dgvProducts.Columns[2].HeaderText = "ProductName";
                dgvProducts.Columns[2].Width = 250;

                dgvProducts.Columns[3].HeaderText = "QuantityIssued";
                dgvProducts.Columns[3].Width = 170;

                dgvProducts.Columns[4].HeaderText = "CurrentQuantity";
                dgvProducts.Columns[4].Width = 200;

                dgvProducts.Columns[5].HeaderText = "DateIssued";
                dgvProducts.Columns[5].Width = 200;

                dgvProducts.Columns[6].HeaderText = "IssuedTo";
                dgvProducts.Columns[6].Width = 200;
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

            _dtAllIssuOperations.DefaultView.RowFilter = "";
            lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();
        }

        private void _RefreshData()
        {
            _dtAllIssuOperations = clsStockOutBussiness.GetAllStockOutOperations();
            dgvProducts.DataSource = _dtAllIssuOperations;
            lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmIssueProduct frm = new frmIssueProduct();
            frm.ShowDialog();
            _RefreshData();
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";
            //Map Selected Filter to real Column name 
            switch (cbFilterBy.Text)
            {

                case "ExitID":
                    FilterColumn = "ExitID";
                    break;

                case "ProductID":
                    FilterColumn = "ProductID";
                    break;


                case "ProductName":
                    FilterColumn = "ProductName";
                    break;

                case "QuantityIssued":
                    FilterColumn = "QuantityIssued";
                    break;

                case "CurrentQuantity":
                    FilterColumn = "CurrentQuantity";
                    break;

                case "DateIssued":
                    FilterColumn = "DateIssued";
                    break;

                case "IssuedTo":
                    FilterColumn = "IssuedTo";
                    break;


                default:
                    FilterColumn = "None";
                    break;

            }

            //Reset the filters in case nothing selected or filter value conains nothing.
            if (txtFilterValue.Text.Trim() == "" || FilterColumn == "None")
            {
                _dtAllIssuOperations.DefaultView.RowFilter = "";
                lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();
                return;
            }


            if (FilterColumn == "ExitID" || FilterColumn == "ProductID" || FilterColumn == "QuantityIssued" || FilterColumn == "CurrentQuantity")
                //in this case we deal with integer not string.
                _dtAllIssuOperations.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilterValue.Text.Trim());
            else
                _dtAllIssuOperations.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilterValue.Text.Trim());

            lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();
        }
    }
}
