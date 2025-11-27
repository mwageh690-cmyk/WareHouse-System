using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WareHouseDataAccess;

namespace WareHouseBussiness
{
    public class clsStockInBussiness
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public StockInSTDO STDO
        {
            get { return (new StockInSTDO(this.EntryID, this.ProductID, this.SupplierID, this.QuantityRecived, this.DateRecived)); }
        }

        public int EntryID { set; get; }
        public int ProductID { set; get; }
        public int SupplierID { set; get; }

        public int QuantityRecived { set; get; }

        public DateTime DateRecived { set; get; }

        public clsStockInBussiness(StockInSTDO SDTO, enMode cMode = enMode.AddNew)

        {
           this.EntryID = SDTO.EntryID;
           this.ProductID = SDTO.ProductID;
           this.SupplierID = SDTO.SupplierID;
           this.QuantityRecived = SDTO.QuantityRecived;
           this.DateRecived = STDO.DateRecived;


            Mode = cMode;
        }

        public clsStockInBussiness()
        {

            STDO.ProductID = this.ProductID;
            STDO.SupplierID = this.SupplierID;
            STDO.QuantityRecived = this.QuantityRecived;
            STDO.DateRecived = this.DateRecived;

        }

        private bool _AddNewSupplyOperation()
        {
            this.EntryID = clsStockInData.AddNewSupplyOperation(STDO);
            return (this.EntryID != -1);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewSupplyOperation())
                    {

                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return false;

            }

            return false;
        }

        public static DataTable GetAllStockInOperations()
        {
            return clsStockInData.GetAllStockInOperations();
        }
    }
}
