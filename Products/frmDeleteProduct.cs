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
    public partial class frmDeleteProduct : Form
    {
        public frmDeleteProduct()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmDeleteProduct_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtID.Text) || !int.TryParse(txtID.Text, out int ID))

            {
                errorProvider1.SetError(txtID, "This Field Is Required and Must Be Number");


                _EmptyInfo();

                btnDeleteProduct.Enabled = false;


            }
            else
            {
                errorProvider1.SetError(txtID, "");
                button1.Enabled = true;
                if (_LoadProductInfo(Convert.ToInt32(txtID.Text.Trim())))
                {
                    MessageBox.Show($"Find Product Successfuly With Id = {txtID.Text.Trim()} ", "Find Product");
                    btnDeleteProduct.Enabled = true;
                }
                else
                {
                    MessageBox.Show($"Find Product Failed With Id = {txtID.Text.Trim()} ", "Find Product");
                    btnDeleteProduct.Enabled = false;
                }


            }
        }

        private void _EmptyInfo()
        {
            lblProductName.Text = "???";
            lblCategory.Text = "???";
            lblQuantityInStock.Text = "???";
            lblUnitPrice.Text = "???";
        }

        private bool _LoadProductInfo(int ID)
        {
            clsProductBussiness Product = clsProductBussiness.Find(ID);

            if (Product != null)
            {
                txtID.Text = Product.ProductID.ToString();
                lblProductName.Text = Product.ProductName;
                lblCategory.Text = Product.Category;
                lblUnitPrice.Text = Product.UnitPrice.ToString();
                lblQuantityInStock.Text = Product.QuantityInStock.ToString();
                return true;
            }
            else
            {
                _EmptyInfo();
                return false;
            }
        }

        private void btnDeleteProduct_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are You Sure To Delete This Product", "Delete Product", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) == DialogResult.OK)
            {

                if (clsProductBussiness.DeleteProduct(Convert.ToInt32(txtID.Text.Trim())))
                {
                    MessageBox.Show("Product Deleted Successfuly!");
                    _EmptyInfo();
                }
                else
                {
                    MessageBox.Show("Something Worng In Proccessing Deleteion!");
                }

            }
        }
    }
}
