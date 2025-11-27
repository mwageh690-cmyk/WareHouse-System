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
    public partial class frmAddNewSupplier : Form
    {
        public frmAddNewSupplier()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtSupplierName_Validating(object sender, CancelEventArgs e)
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

        private void button1_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some fileds are not valide!, put the mouse over the red icon(s) to see the erro", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {

                clsSuppliersBussiness supplier = new clsSuppliersBussiness();
                supplier.SupplierName = txtSupplierName.Text;
                supplier.Phone = txtPhone.Text;
                supplier.Address = txtAddress.Text;



                if (supplier.Save())
                {
                    lblSupplierID.Text = supplier.SupplierID.ToString();
                    MessageBox.Show($"Supplier Added Successfuly with ID : {supplier.SupplierID}", "Add New Supplier");
                }
                else
                {
                    MessageBox.Show($"Proplem To Save Supplier", "Add New Supplier");
                }
            }
        }
    }
}
