using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WareHouseDataAccess
{
    public class StockOutSTDO
    {
        public StockOutSTDO(int ExitID, int ProductID, int QauntityIssued, DateTime DateIssued , string issuedTo)
        {
            this.ExitID = ExitID;
            this.ProductID = ProductID;
            this.QuantittIssued = QauntityIssued;
            this.DateIssued = DateIssued;
            this.IssuedTo = issuedTo;
        }

        public int ExitID { set; get; }
        public int ProductID { set; get; }
        public int QuantittIssued { set; get; }

        public string IssuedTo { set; get; }

        public DateTime DateIssued { set; get; }


    }
    public class clsStouckOutData
    {
        private static string connectionstring = "Server=.;Database=WarHouseDB;User Id=sa;Password=sa123456";

        public static int AddNewIssueOperation(StockOutSTDO stockOut)
        {
            using (SqlConnection connection = new SqlConnection(connectionstring))
            {
                using (SqlCommand command = new SqlCommand("SP_IssueToStockOut", connection))
                {
                    command.CommandType = System.Data.CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ProductID", stockOut.ProductID);
                    command.Parameters.AddWithValue("@QuantityIssued", stockOut.QuantittIssued);
                    command.Parameters.AddWithValue("@DateIssued", stockOut.DateIssued);
                    command.Parameters.AddWithValue("@IssuedTo", stockOut.IssuedTo);
                    var outidparam = new SqlParameter("@NewExitID", System.Data.SqlDbType.Int)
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

        public static DataTable GetAllStockOutOperations()
        {
            DataTable dt = new DataTable();

            using (SqlConnection connection = new SqlConnection(connectionstring))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllStockOutOpeartions", connection))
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
