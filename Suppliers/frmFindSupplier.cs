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
    public partial class frmFindSupplier : Form
    {
        public frmFindSupplier()
        {
            InitializeComponent();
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

        public bool LoadSupplierInfo(int ID)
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
                EmptyInfo();
                return false;
            }
        }

        public void EmptyInfo()
        {
            txtID.Text = "???";
            lblSupplierName.Text = "???";
            lblPhone.Text = "???";
            lblAddress.Text = "???";
           
        }

        private void frmFindSupplier_Load(object sender, EventArgs e)
        {

        }
    }
}
