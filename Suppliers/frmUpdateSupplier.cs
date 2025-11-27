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
    public partial class frmUpdateSupplier : Form
    {
        clsSuppliersBussiness supplier;
        public frmUpdateSupplier()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmUpdateSupplier_Load(object sender, EventArgs e)
        {
            txtID.Focus();
        }

        public void EmptyInfo()
        {
            lblSupplierID.Text = "???";
            txtSupplierName.Text = "";
            txtPhone.Text = "";
            txtAddress.Text = "";
           
        }

        public bool LoadSupplierInfo(int ID)
        {
            supplier = clsSuppliersBussiness.Find(ID);

            if (supplier != null)
            {
                lblSupplierID.Text = supplier.SupplierID.ToString();
                txtID.Text = supplier.SupplierID.ToString();
                txtSupplierName.Text = supplier.SupplierName;
                txtPhone.Text = supplier.Phone;
                txtAddress.Text = supplier.Address.ToString();
               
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
                if (LoadSupplierInfo(Convert.ToInt32(txtID.Text.Trim())))
                {
                    MessageBox.Show($"Find Supplier Successfuly With Id = {txtID.Text.Trim()} ", "Find Supplier");
                }
                else
                {
                    MessageBox.Show($"Find Supplier Failed With Id = {txtID.Text.Trim()} ", "Find Supplier");
                }


            }
        }

        private void txtSupplierName_Validating(object sender, CancelEventArgs e)
        {
            if (supplier != null)
            {
                if (string.IsNullOrEmpty(txtSupplierName.Text.Trim()))
                {
                    e.Cancel = true;
                    errorProvider1.SetError(txtSupplierName, "This field is required!");
                    return;
                }
                else
                {
                    errorProvider1.SetError(txtSupplierName, null);
                }
            }
        }

        private void txtPhone_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtPhone.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtPhone, "This field is required!");
                return;
            }
            else
            {
                errorProvider1.SetError(txtPhone, null);
            }
        }

        private void txtAddress_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtAddress_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtAddress.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtAddress, "This field is required!");
                return;
            }
            else
            {
                errorProvider1.SetError(txtAddress, null);
            }
        }

        private void btnUpdateSupplier_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some fileds are not valide!, put the mouse over the red icon(s) to see the erro", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {

                supplier.SupplierID = Convert.ToInt32(lblSupplierID.Text.Trim());
                supplier.SupplierName = txtSupplierName.Text;
                supplier.Phone = txtPhone.Text;
                supplier.Address = txtAddress.Text;
               

                if (supplier.Save())
                {

                    MessageBox.Show($"Supplier Updated Successfuly with ID : {supplier.SupplierID}", "Update  Supplier");
                }
                else
                {
                    MessageBox.Show($"Proplem To Update Supplier", "Update  Supplier");
                }


            }
        }
    }
    
}
