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
    public partial class frmIssueProduct : Form
    {
        clsProductBussiness product;
        clsStockOutBussiness stockout = new clsStockOutBussiness();
        public frmIssueProduct()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnFindProduct_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtID.Text) || !int.TryParse(txtID.Text, out int ID))

            {
                errorProvider1.SetError(txtID, "This Field Is Required and Must Be Number");


                EmptyInfoProduct();


            }
            else
            {
                errorProvider1.SetError(txtID, "");
                button1.Enabled = true;
                if (LoadProductInfo(Convert.ToInt32(txtID.Text.Trim())))
                {
                    MessageBox.Show($"Find Product Successfuly With Id = {txtID.Text.Trim()} ", "Find Product");
                   
                }
                else
                {
                    MessageBox.Show($"Find Product Failed With Id = {txtID.Text.Trim()} ", "Find Product");
                }


            }
        }

        public void EmptyInfoProduct()
        {
            txtID.Text = "";
            lblProductName.Text = "???";
            lblQuantityInStock.Text = "???";
            txtQuantityIssued.Text = "";
            lblDateIssued.Text = "???";
            lblNewExitID.Text = "???";
        }

        public bool LoadProductInfo(int ID)
        {
            product = clsProductBussiness.Find(ID);

            if(product != null)
            {
                lblProductName.Text = product.ProductName;
                lblQuantityInStock.Text = product.QuantityInStock.ToString();
                return true;
            }
            else
            {
                EmptyInfoProduct();
                return false;
            }
        }

        private void frmIssueProduct_Load(object sender, EventArgs e)
        {
            lblDateIssued.Text = DateTime.Now.ToShortDateString();
        }

        private void txtQuantityIssued_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtQuantityIssued.Text) || !int.TryParse(txtQuantityIssued.Text.Trim(), out int result))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtQuantityIssued, "Invalied Input!");
                return;
            }
            else
            {
                errorProvider1.SetError(txtQuantityIssued, null);

            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some fileds are not valide!, put the mouse over the red icon(s) to see the error", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {
                if(product.QuantityInStock < Convert.ToInt32(txtQuantityIssued.Text.Trim()))
                {
                    MessageBox.Show("Error You Don't Have Quantity Enough", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                else
                {
                    stockout.ProductID =Convert.ToInt32(txtID.Text.Trim());
                    stockout.QuantittIssued = Convert.ToInt32(txtQuantityIssued.Text.Trim());
                    stockout.IssuedTo = txtIssuedTo.Text;
                    stockout.DateIssued = Convert.ToDateTime(lblDateIssued.Text);
                    product.QuantityInStock = product.QuantityInStock - Convert.ToInt32(txtQuantityIssued.Text.Trim());
                    if (stockout.Save() && product.Save())
                    {
                        MessageBox.Show($"Quantity Issued Successfuly With ID {stockout.ExitID} ", "Issue Product", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        lblQuantityInStock.Text = product.QuantityInStock.ToString();
                        lblNewExitID.Text = stockout.ExitID.ToString();
                    }
                    else
                    {
                        MessageBox.Show("Something Wrong In Issue Operation!", "Error Data", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                }
            }
        }

        private void txtIssuedTo_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtIssuedTo.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtIssuedTo, "This field is required!");
                return;
            }
            else
            {
                errorProvider1.SetError(txtIssuedTo, null);
            }
        }
    }
}
