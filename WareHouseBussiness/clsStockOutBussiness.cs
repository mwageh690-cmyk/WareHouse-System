using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WareHouseDataAccess;

namespace WareHouseBussiness
{
    public class clsStockOutBussiness
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public StockOutSTDO STDO
        {
            get   { return (new StockOutSTDO(this.ExitID, this.ProductID, this.QuantittIssued, this.DateIssued, this.IssuedTo)); }
        }

        public int ExitID { set; get; }
        public int ProductID { set; get; }
        public int QuantittIssued { set; get; }

        public string IssuedTo { set; get; }

        public DateTime DateIssued { set; get; }

        public clsStockOutBussiness(StockOutSTDO SDTO, enMode cMode = enMode.AddNew)

        {
            this.ExitID = SDTO.ExitID;
            this.ProductID = SDTO.ProductID;
            this.QuantittIssued = SDTO.QuantittIssued;
            this.IssuedTo = SDTO.IssuedTo;
            this.DateIssued = STDO.DateIssued;


            Mode = cMode;
        }

        public clsStockOutBussiness()
        {
            STDO.ProductID = this.ProductID;
            STDO.QuantittIssued = this.QuantittIssued;
            STDO.IssuedTo = this.IssuedTo;
            STDO.DateIssued = this.DateIssued;
        }

        private bool _AddNewIssueOperation()
        {
            this.ExitID = clsStouckOutData.AddNewIssueOperation(STDO);
            return (this.ExitID != -1);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewIssueOperation())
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

        public static DataTable GetAllStockOutOperations()
        {
            return clsStouckOutData.GetAllStockOutOperations();
        }
    }
}
