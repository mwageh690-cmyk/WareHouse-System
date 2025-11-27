using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using WareHouseBussiness;

namespace WareHouse.Products
{
    public partial class frmUpdateProduct : Form
    {
        clsProductBussiness product;
        public frmUpdateProduct()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmUpdateProduct_Load(object sender, EventArgs e)
        {
            txtID.Focus();
        }

        public void EmptyInfo()
        {
            lblProductID.Text = "???";
            txtProductName.Text = "";
            txtCategory.Text = "";
            txtUnitPrice.Text = "";
            txtQuantityInStock.Text = "";
        }

        public bool LoadProductInfo(int ID)
        {
            product = clsProductBussiness.Find(ID);

            if (product != null)
            {
                lblProductID.Text = product.ProductID.ToString();
                txtID.Text = product.ProductID.ToString();
                txtProductName.Text = product.ProductName;
                txtCategory.Text = product.Category;
                txtUnitPrice.Text = product.UnitPrice.ToString();
                txtQuantityInStock.Text = product.QuantityInStock.ToString();
                return true;
            }
            else
            {
                return false;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtID.Text) || !int.TryParse(txtID.Text, out int ID))

            {
                errorProvider1.SetError(txtID, "This Field Is Required and Must Be Number");


                EmptyInfo();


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

        private void txtProductName_Validating(object sender, CancelEventArgs e)
        {
            if (product != null)
            {
                if (string.IsNullOrEmpty(txtProductName.Text.Trim()))
                {
                    e.Cancel = true;
                    errorProvider1.SetError(txtProductName, "This field is required!");
                    return;
                }
                else
                {
                    errorProvider1.SetError(txtProductName, null);
                }
            }
        }

        private void txtCategory_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtCategory.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtCategory, "This field is required!");
                return;
            }
            else
            {
                errorProvider1.SetError(txtCategory, null);
            }
        }

        private void txtUnitPrice_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtUnitPrice.Text) || !int.TryParse(txtUnitPrice.Text.Trim(), out int result))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtUnitPrice, "Invalied Input!");
                return;
            }
            else
            {
                errorProvider1.SetError(txtUnitPrice, null);

            }
        }

        private void txtQuantityInStock_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtQuantityInStock.Text) || !int.TryParse(txtQuantityInStock.Text.Trim(), out int result))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtQuantityInStock, "Invalied Input!");
                return;
            }
            else
            {
                errorProvider1.SetError(txtQuantityInStock, null);

            }
        }

        private void btnUpdateProduct_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some fileds are not valide!, put the mouse over the red icon(s) to see the erro", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {

                product.ProductID = Convert.ToInt32(lblProductID.Text.Trim());
                product.ProductName = txtProductName.Text;
                product.Category = txtCategory.Text;
                product.UnitPrice = Convert.ToInt16(txtUnitPrice.Text);
                product.QuantityInStock = Convert.ToInt32(txtQuantityInStock.Text);

                if (product.Save())
                {

                    MessageBox.Show($"Product Updated Successfuly with ID : {product.ProductID}", "Update  Product");
                }
                else
                {
                    MessageBox.Show($"Proplem To Update Product", "Update  Product");
                }


            }
        }
    }
}
