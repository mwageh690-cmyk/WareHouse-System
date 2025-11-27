using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WareHouseDataAccess
{
    public class ProductSTDO
    {
        public ProductSTDO(int ProductID, string ProductName, string Category, short UnitPrice, int QuantityInStock)
        {
            this.ProductID = ProductID;
            this.ProductName = ProductName;
            this.Category = Category;
            this.UnitPrice = UnitPrice;
            this.QuantityInStock = QuantityInStock;
        }

        public int ProductID { set; get; }
        public string ProductName { set; get; }
        public string Category { set; get; }
        public short UnitPrice { set; get; }
        public int QuantityInStock { set; get; }

    }
    public class clsProductData
    {
        private static string connectionstring = "Server=.;Database=WarHouseDB;User Id=sa;Password=sa123456";

        public static ProductSTDO GetProductByID(int ProductID)
        {
            using (SqlConnection connection = new SqlConnection(connectionstring))
            {
                using (SqlCommand command = new SqlCommand("SP_FindProduct", connection))
                {
                    command.CommandType = System.Data.CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ProductID", ProductID);
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new ProductSTDO
                                (
                                   reader.GetInt32(reader.GetOrdinal("ProductiD")),
                                   reader.GetString(reader.GetOrdinal("ProductName")),
                                   reader.GetString(reader.GetOrdinal("Category")),
                                   reader.GetInt16(reader.GetOrdinal("UnitPrice")),
                                   reader.GetInt32(reader.GetOrdinal("QuantityInStock"))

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

        public static int AddNewProduct(ProductSTDO product)
        {
            using (SqlConnection connection = new SqlConnection(connectionstring))
            {
                using (SqlCommand command = new SqlCommand("SP_AddNewProduct", connection))
                {
                    command.CommandType = System.Data.CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ProductName", product.ProductName);
                    command.Parameters.AddWithValue("@Category", product.Category);
                    command.Parameters.AddWithValue("@UnitPrice", product.UnitPrice);
                    command.Parameters.AddWithValue("@QuantityInStock", product.QuantityInStock);
                    var outidparam = new SqlParameter("@NewProductID", System.Data.SqlDbType.Int)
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

        public static bool DeleteProduct(int ProductID)
        {

            using (var connection = new SqlConnection(connectionstring))
            using (var command = new SqlCommand("SP_DeleteProduct", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@ProductID", ProductID);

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

                return false;
            }
        }
        

        public static DataTable GetAllProducts()
        {
            DataTable dt = new DataTable();

            using (SqlConnection connection = new SqlConnection(connectionstring))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllProducts", connection))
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

        public static bool UpdateProduct(ProductSTDO product)
        {

            using (SqlConnection connection = new SqlConnection(connectionstring))
            {
                using (SqlCommand command = new SqlCommand("SP_UpdateProduct", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@ProductID", product.ProductID);
                    command.Parameters.AddWithValue("@ProductName", product.ProductName);
                    command.Parameters.AddWithValue("@Category", product.Category);
                    command.Parameters.AddWithValue("@UnitPrice", product.UnitPrice);
                    command.Parameters.AddWithValue("@QuantityInStock", product.QuantityInStock);


                    connection.Open();
                    command.ExecuteNonQuery();
                    return true;





                }
            }
        }


    }
}
