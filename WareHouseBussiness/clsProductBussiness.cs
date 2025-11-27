using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WareHouseDataAccess;

namespace WareHouseBussiness
{
    public class clsProductBussiness
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public ProductSTDO STDO
        {
            get { return (new ProductSTDO(this.ProductID, this.ProductName, this.Category, this.UnitPrice, this.QuantityInStock)); }
        }

        public int ProductID { set; get; }
        public string ProductName { set; get; }
        public string Category { set; get; }
        public short UnitPrice { set; get; }
        public int QuantityInStock { set; get; }

        public clsProductBussiness(ProductSTDO SDTO, enMode cMode = enMode.AddNew)

        {
            this.ProductID = SDTO.ProductID;
            this.ProductName = SDTO.ProductName;
            this.Category = SDTO.Category;
            this.UnitPrice = SDTO.UnitPrice;
            this.QuantityInStock = SDTO.QuantityInStock;

            Mode = cMode;
        }

        public clsProductBussiness()
        {

            STDO.ProductName = this.ProductName;
            STDO.Category = this.Category;
            STDO.UnitPrice = this.UnitPrice;
            STDO.QuantityInStock = this.QuantityInStock;

        }

        public static clsProductBussiness Find(int ID)
        {

            ProductSTDO SDTO = clsProductData.GetProductByID(ID);

            if (SDTO != null)
            //we return new object of that student with the right data
            {

                return new clsProductBussiness(SDTO, enMode.Update);
            }
            else
                return null;
        }

        private bool _AddNewProduct()
        {
            this.ProductID = clsProductData.AddNewProduct(STDO);
            return (this.ProductID != -1);
        }

        private bool _UpdateProduct()
        {
            return clsProductData.UpdateProduct(STDO);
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


        public static DataTable GetAllProducts()
        {
            return clsProductData.GetAllProducts();
        }

        public static bool DeleteProduct(int ProductID)
        {

            return clsProductData.DeleteProduct(ProductID);

        }


    }
}
