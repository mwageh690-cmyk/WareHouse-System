using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WareHouseDataAccess;

namespace WareHouseBussiness
{
    public class clsSuppliersBussiness
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public int SupplierID { set; get; }
        public string SupplierName { set; get; }
        public string Phone { set; get; }
        public string Address { set; get; }

        public SupplierSTDO STDO
        {
            get { return (new SupplierSTDO(this.SupplierID, this.SupplierName, this.Phone, this.Address)); }
        }

        public clsSuppliersBussiness(SupplierSTDO SDTO, enMode cMode = enMode.AddNew)

        {
            this.SupplierID = SDTO.SupplierID;
            this.SupplierName = SDTO.SupplierName;
            this.Phone = SDTO.Phone;
            this.Address = SDTO.Address;
            Mode = cMode;
        }

        public clsSuppliersBussiness()
        {

            STDO.SupplierName = this.SupplierName;
            STDO.Phone = this.Phone;
            STDO.Address = this.Address;
           

        }

        public static clsSuppliersBussiness Find(int ID)
        {

            SupplierSTDO SDTO = clsSuppliersData.GetSupplierByID(ID);

            if (SDTO != null)
            //we return new object of that student with the right data
            {

                return new clsSuppliersBussiness(SDTO, enMode.Update);
            }
            else
                return null;
        }

        public static clsSuppliersBussiness FindByName(string Name)
        {

            SupplierSTDO SDTO = clsSuppliersData.GetSupplierByName(Name);

            if (SDTO != null)
            //we return new object of that student with the right data
            {

                return new clsSuppliersBussiness(SDTO, enMode.Update);
            }
            else
                return null;
        }

        private bool _AddNewProduct()
        {
            this.SupplierID = clsSuppliersData.AddNewSupplier(STDO);
            return (this.SupplierID != -1);
        }

        private bool _UpdateProduct()
        {
            return clsSuppliersData.UpdateSupplier(STDO);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewProduct())
                    {

                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return _UpdateProduct();

            }

            return false;
        }

        public static DataTable GetAllSuppliers()
        {
            return clsSuppliersData.GetAllSuppliers();
        }

        public static bool DeleteSupplier(int SupplierID)
        {

            return clsSuppliersData.DeleteSupplier(SupplierID);

        }
    }
}
