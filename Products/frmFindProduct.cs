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
    public partial class frmFindProduct : Form
    {
        public frmFindProduct()
        {
            InitializeComponent();
        }

        private void frmFindProduct_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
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

        public bool LoadProductInfo(int ID)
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
                EmptyInfo();
                return false;
            }
        }

        public void EmptyInfo()
        {
            txtID.Text = "???";
            lblProductName.Text = "???";
            lblCategory.Text = "???";
            lblUnitPrice.Text = "???";
            lblQuantityInStock.Text = "???";
        }
    }
}
