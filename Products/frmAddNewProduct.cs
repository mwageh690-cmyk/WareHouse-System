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
    public partial class frmAddNewProduct : Form
    {
        public frmAddNewProduct()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmAddNewProduct_Load(object sender, EventArgs e)
        {

        }

        private void txtProductName_Validating(object sender, CancelEventArgs e)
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
            if (string.IsNullOrEmpty(txtUnitPrice.Text) || !int.TryParse(txtUnitPrice.Text.Trim() , out int result))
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

        private void button1_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some fileds are not valide!, put the mouse over the red icon(s) to see the erro", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {

                clsProductBussiness product = new clsProductBussiness();
                product.ProductName = txtProductName.Text;
                product.Category = txtCategory.Text;
                product.UnitPrice = Convert.ToInt16(txtUnitPrice.Text.Trim());
                product.QuantityInStock = Convert.ToInt32(txtQuantityInStock.Text.Trim());
                
                   
                   
                    if (product.Save())
                    {
                        lblProductID.Text = product.ProductID.ToString();
                        MessageBox.Show($"Product Added Successfuly with ID : {product.ProductID}", "Add New Product");
                    }
                    else
                    {
                        MessageBox.Show($"Proplem To Save Product", "Add New Product");
                    }
                





            }
        }
    }
}
