using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WareHouseDataAccess
{
    public class StockInSTDO
    {
        public StockInSTDO(int EntryID, int ProductID, int SupplierID, int QuantityRecived, DateTime DateRecived)
        {
            this.EntryID = EntryID;
            this.ProductID = ProductID;
            this.SupplierID = SupplierID;
            this.QuantityRecived = QuantityRecived;
            this.DateRecived = DateRecived;
        }

        public int EntryID { set; get; }
        public int ProductID { set; get; }
        public int SupplierID { set; get; }

        public int QuantityRecived { set; get; }

        public DateTime DateRecived { set; get; }


    }
    public class clsStockInData
    {
        private static string connectionstring = "Server=.;Database=WarHouseDB;User Id=sa;Password=sa123456";

        public static int  AddNewSupplyOperation(StockInSTDO stockin)
        {
            using (SqlConnection connection = new SqlConnection(connectionstring))
            {
                using (SqlCommand command = new SqlCommand("SP_SupplyToStockIn", connection))
                {
                    command.CommandType = System.Data.CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ProductID",stockin.ProductID);
                    command.Parameters.AddWithValue("@SupplierID",stockin.SupplierID);
                    command.Parameters.AddWithValue("@QuantityRecived",stockin.QuantityRecived);
                    command.Parameters.AddWithValue("@DateRecived", stockin.DateRecived);
                    var outidparam = new SqlParameter("@NewEntryId", System.Data.SqlDbType.Int)
                    {
                        Direction = System.Data.ParameterDirection.Output
                    };
                    command.Parameters.Add(outidparam);
                    connection.Open();
                    command.ExecuteNonQuery();
                    return (int)outidparam.Value;
                }
                connection.Close();
            }
        }

        public static DataTable GetAllStockInOperations()
        {
            DataTable dt = new DataTable();

            using (SqlConnection connection = new SqlConnection(connectionstring))
            {
                using (SqlCommand command = new SqlCommand("SP_GetStockInView", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.HasRows)

                        {
                            dt.Load(reader);
                        }
                        else
                        {
                            return null;
                        }
                    }
                }

            }
            return dt;
        }


    }


    
}
