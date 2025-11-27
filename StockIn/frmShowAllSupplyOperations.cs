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

namespace WareHouse.StockIn
{
    public partial class frmShowAllSupplyOperations : Form
    {
        private DataTable _dtAllSupplyOperations;
        public frmShowAllSupplyOperations()
        {
            InitializeComponent();
        }

        private void frmShowAllSupplyOperations_Load(object sender, EventArgs e)
        {
            _dtAllSupplyOperations = clsStockInBussiness.GetAllStockInOperations();
            dgvProducts.DataSource = _dtAllSupplyOperations;

            lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();
            if (dgvProducts.Rows.Count > 0)
            {

                dgvProducts.Columns[0].HeaderText = "EntryID";
                dgvProducts.Columns[0].Width = 120;

                dgvProducts.Columns[1].HeaderText = "ProductName";
                dgvProducts.Columns[1].Width = 250;

                dgvProducts.Columns[2].HeaderText = "SupplierName";
                dgvProducts.Columns[2].Width = 250;

                dgvProducts.Columns[3].HeaderText = "QuantityRecived";
                dgvProducts.Columns[3].Width = 200;

                dgvProducts.Columns[4].HeaderText = "DateRecived";
                dgvProducts.Columns[4].Width = 200;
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

            _dtAllSupplyOperations.DefaultView.RowFilter = "";
            lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";
            //Map Selected Filter to real Column name 
            switch (cbFilterBy.Text)
            {

                case "EntryID":
                    FilterColumn = "EntryID";
                    break;

                case "ProductName":
                    FilterColumn = "ProductName";
                    break;


                case "SupplierName":
                    FilterColumn = "SupplierName";
                    break;

                case "QuantityRecived":
                    FilterColumn = "QuantityRecived";
                    break;

                case "DateRecived":
                    FilterColumn = "DateRecived";
                    break;


                default:
                    FilterColumn = "None";
                    break;

            }

            //Reset the filters in case nothing selected or filter value conains nothing.
            if (txtFilterValue.Text.Trim() == "" || FilterColumn == "None")
            {
                _dtAllSupplyOperations.DefaultView.RowFilter = "";
                lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();
                return;
            }


            if (FilterColumn == "EntryID" || FilterColumn == "QuantityRecived")
                //in this case we deal with integer not string.
                _dtAllSupplyOperations.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilterValue.Text.Trim());
            else
                _dtAllSupplyOperations.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilterValue.Text.Trim());

            lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmSupplyProduct frm = new frmSupplyProduct();

            frm.ShowDialog();
            _RefreshData();


        }

        private void _RefreshData()
        {
            _dtAllSupplyOperations = clsStockInBussiness.GetAllStockInOperations();
            dgvProducts.DataSource = _dtAllSupplyOperations;
            lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
    
}
