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
    public partial class frmDeleteSupplier : Form
    {
        public frmDeleteSupplier()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmDeleteSupplier_Load(object sender, EventArgs e)
        {

        }

        private bool _LoadSupplierInfo(int ID)
        {
            clsSuppliersBussiness supplier = clsSuppliersBussiness.Find(ID);

            if (supplier != null)
            {
                txtID.Text = supplier.SupplierID.ToString();
                lblSupplierName.Text = supplier.SupplierName;
                lblPhone.Text = supplier.Phone;
                lblAddress.Text = supplier.Address;

                return true;
            }
            else
            {
                _EmptyInfo();
                return false;
            }
        }

        private void _EmptyInfo()
        {
            txtID.Text = "???";
            lblSupplierName.Text = "???";
            lblPhone.Text = "???";
            lblAddress.Text = "???";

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
                if (_LoadSupplierInfo(Convert.ToInt32(txtID.Text.Trim())))
                {
                    MessageBox.Show($"Find Supplier Successfuly With Id = {txtID.Text.Trim()} ", "Find Supplier");
                    btnDeleteProduct.Enabled = true;
                }
                else
                {
                    MessageBox.Show($"Find Supplier Failed With Id = {txtID.Text.Trim()} ", "Find Supplier");
                    btnDeleteProduct.Enabled = false;
                }


            }
        }

        private void btnDeleteProduct_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are You Sure To Delete This Supplier", "Delete Supplier", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) == DialogResult.OK)
            {

                if (clsSuppliersBussiness.DeleteSupplier(Convert.ToInt32(txtID.Text.Trim())))
                {
                    MessageBox.Show("Supplier Deleted Successfuly!");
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
