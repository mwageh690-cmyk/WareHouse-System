using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WareHouseBussiness;

namespace WareHouse.StockIn
{
    public partial class frmSupplyProduct : Form
    {
        clsProductBussiness product;
        clsSuppliersBussiness supplier;
        clsStockInBussiness stockin = new clsStockInBussiness();

        private bool r1 = false, r2 = false;
       
        public frmSupplyProduct()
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
                    r1 = true;
                }
                else
                {
                    MessageBox.Show($"Find Product Failed With Id = {txtID.Text.Trim()} ", "Find Product");
                }


            }
        }

        private void btnFindSupplier_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtSupplierID.Text) || !int.TryParse(txtSupplierID.Text, out int ID))

            {
                errorProvider1.SetError(txtSupplierID, "This Field Is Required and Must Be Number");


                EmptyInfoSupplier();


            }
            else
            {
                errorProvider1.SetError(txtID, "");
                button1.Enabled = true;
                if (LoadSupplierInfo(Convert.ToInt32(txtSupplierID.Text.Trim())))
                {
                    MessageBox.Show($"Find Supplier Successfuly With Id = {txtSupplierID.Text.Trim()} ", "Find Supplier");
                    r2 = true;
                }
                else
                {
                    MessageBox.Show($"Find Supplier Failed With Id = {txtSupplierID.Text.Trim()} ", "Find Supplier");
                }


            }
        }

        private void txtQuantityRecived_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtQuantityRecived.Text) || !int.TryParse(txtQuantityRecived.Text.Trim(), out int result))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtQuantityRecived, "Invalied Input!");
                return;
            }
            else
            {
                errorProvider1.SetError(txtQuantityRecived, null);

            }
        }

        public void EmptyInfoProduct()
        {
            txtID.Text = "";
            lblProductName.Text = "???";
            lblQuantityInStock.Text = "???";
            
        }

        public bool LoadProductInfo(int ProductID)
        {
            product = clsProductBussiness.Find(ProductID);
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

        public void EmptyInfoSupplier()
        {
            txtSupplierID.Text = "";
            lblSupplierName.Text = "???";
           

        }

        public bool LoadSupplierInfo(int SupplierID)
        {
            supplier = clsSuppliersBussiness.Find(SupplierID);
            if (supplier != null)
            {
                lblSupplierName.Text = supplier.SupplierName;
                
                return true;
            }
            else
            {
                EmptyInfoSupplier();
                return false;
            }


        }

        private void frmSupplyProduct_Load(object sender, EventArgs e)
        {
            lblDateRecived.Text = DateTime.Now.ToShortDateString();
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
                if (r1 && r2)
                {
                    stockin.ProductID = Convert.ToInt32 (txtID.Text.Trim());
                    stockin.SupplierID = Convert.ToInt32(txtSupplierID.Text.Trim());
                    stockin.QuantityRecived = Convert.ToInt32(txtQuantityRecived.Text.Trim());
                    stockin.DateRecived = Convert.ToDateTime(lblDateRecived.Text);
                    product.QuantityInStock = product.QuantityInStock + Convert.ToInt32(txtQuantityRecived.Text.Trim());
                    if(stockin.Save() && product.Save())
                    {
                        MessageBox.Show($"Product Supplied Successfuly With ID {stockin.EntryID}", "Supply Product", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        lblNewEntryID.Text = stockin.EntryID.ToString();
                        lblQuantityInStock.Text = product.QuantityInStock.ToString();
                    }
                    else
                    {
                        MessageBox.Show("Something Wrong In Saving!", "Saving Info", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                        return;
                    }
                }
                else
                {
                    MessageBox.Show("Something Not Completed!", "Missing Info", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                    return;
                }
            }
        }
    }
}
