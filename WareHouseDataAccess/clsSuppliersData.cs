using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WareHouseDataAccess
{
    public class SupplierSTDO
    {
        public SupplierSTDO(int SupplierID, string SupplierName, string Phone, string Address)
        {
            this.SupplierID = SupplierID;
            this.SupplierName = SupplierName;
            this.Phone = Phone;
            this.Address = Address;
           
        }

        public int SupplierID { set; get; }
        public string SupplierName { set; get; }
        public string Phone { set; get; }
        public string Address { set; get; }
       

    }
    public class clsSuppliersData
    {
        private static string connectionstring = "Server=.;Database=WarHouseDB;User Id=sa;Password=sa123456";
        public static SupplierSTDO GetSupplierByID(int SupplierID)
        {
            using (SqlConnection connection = new SqlConnection(connectionstring))
            {
                using (SqlCommand command = new SqlCommand("SP_GetSupplierByID", connection))
                {
                    command.CommandType = System.Data.CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@SupplierID", SupplierID);
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new SupplierSTDO
                                (
                                   reader.GetInt32(reader.GetOrdinal("SupplierID")),
                                   reader.GetString(reader.GetOrdinal("SupplierName")),
                                   reader.GetString(reader.GetOrdinal("Phone")),
                                   reader.GetString(reader.GetOrdinal("Address"))       

                                );

                        }
                        else
                        {
                            return null;
                        }
                    }

                }
                connection.Close();
            }
        }
        public static SupplierSTDO GetSupplierByName(string SupplierName)
        {
            using (SqlConnection connection = new SqlConnection(connectionstring))
            {
                using (SqlCommand command = new SqlCommand("SP_GetSupplierByName", connection))
                {
                    command.CommandType = System.Data.CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@SupplierName", SupplierName);
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new SupplierSTDO
                                (
                                   reader.GetInt32(reader.GetOrdinal("SupplierID")),
                                   reader.GetString(reader.GetOrdinal("SupplierName")),
                                   reader.GetString(reader.GetOrdinal("Phone")),
                                   reader.GetString(reader.GetOrdinal("Address"))

                                );

                        }
                        else
                        {
                            return null;
                        }
                    }

                }
                connection.Close();
            }
        }

        public static int AddNewSupplier(SupplierSTDO supplier)
        {
            using (SqlConnection connection = new SqlConnection(connectionstring))
            {
                using (SqlCommand command = new SqlCommand("SP_AddNewSupplier", connection))
                {
                    command.CommandType = System.Data.CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@SupplierName", supplier.SupplierName);
                    command.Parameters.AddWithValue("@Phone", supplier.Phone);
                    command.Parameters.AddWithValue("@Address", supplier.Address);                 
                    var outidparam = new SqlParameter("@NewSupplierID", System.Data.SqlDbType.Int)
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

        public static bool DeleteSupplier(int SupplierID)
        {

            using (var connection = new SqlConnection(connectionstring))
            using (var command = new SqlCommand("SP_DeleteSupplierByID", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@SupplierID", SupplierID);

                connection.Open();

                // SP returns 1 (success), 0 (not found), -1 (error)
                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int status))
                {
                    if (status == 1)
                        return true;  // deleted successfully
                    else if (status == 0)
                        return false;
                    else
                        return false;
                }
                else
                {
                    return false;
                }

                
            }
        }


        public static DataTable GetAllSuppliers()
        {
            DataTable dt = new DataTable();

            using (SqlConnection connection = new SqlConnection(connectionstring))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllSuppliers", connection))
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

        public static bool UpdateSupplier(SupplierSTDO supplier)
        {

            using (SqlConnection connection = new SqlConnection(connectionstring))
            {
                using (SqlCommand command = new SqlCommand("SP_UpdateSupplier", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@SupplierID", supplier.SupplierID);
                    command.Parameters.AddWithValue("@SupplierName", supplier.SupplierName);
                    command.Parameters.AddWithValue("@Phone", supplier.Phone);
                    command.Parameters.AddWithValue("@Address", supplier.Address);
                  
                    connection.Open();
                    command.ExecuteNonQuery();
                    return true;





                }
            }
        }


    }
}
