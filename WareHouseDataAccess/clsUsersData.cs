using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WareHouseDataAccess
{
    public class UserSTDO
    {
        public UserSTDO(int userID, string userName, string password, int permissions, bool isActive)
        {
            UserID = userID;
            UserName = userName;
            Password = password;
            Permissions = permissions;
            IsActive = isActive;
        }

        public int UserID { set; get; }

        public string UserName { set; get; }

        public string Password { set; get; }

        public int Permissions { set; get; }

        public bool IsActive {  set; get; }
    }
    public class clsUsersData
    {
        private static string connectionstring = "Server=.;Database=WarHouseDB;User Id=sa;Password=sa123456";

        public static UserSTDO GetUserByID(int UserID)
        {
            using (SqlConnection connection = new SqlConnection(connectionstring))
            {
                using (SqlCommand command = new SqlCommand("SP_GetUserByID", connection))
                {
                    command.CommandType = System.Data.CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@UserID", UserID);
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new UserSTDO
                                (
                                   reader.GetInt32(reader.GetOrdinal("UserID")),
                                   reader.GetString(reader.GetOrdinal("UserName")),
                                   reader.GetString(reader.GetOrdinal("Password")),
                                   reader.GetInt32(reader.GetOrdinal("Permissions")),
                                   reader.GetBoolean(reader.GetOrdinal("IsActive"))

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

        public static UserSTDO GetUserByUserNameAndPassword(string UserName , string password)
        {
            using (SqlConnection connection = new SqlConnection(connectionstring))
            {
                using (SqlCommand command = new SqlCommand("SP_GetUserByUserNameAndPassword", connection))
                {
                    command.CommandType = System.Data.CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@UserName", UserName);
                    command.Parameters.AddWithValue("@Password", password);
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new UserSTDO
                                (
                                   reader.GetInt32(reader.GetOrdinal("UserID")),
                                   reader.GetString(reader.GetOrdinal("UserName")),
                                   reader.GetString(reader.GetOrdinal("Password")),
                                   reader.GetInt32(reader.GetOrdinal("Permissions")),
                                   reader.GetBoolean(reader.GetOrdinal("IsActive"))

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

        public static int AddNewUser(UserSTDO user)
        {
            using (SqlConnection connection = new SqlConnection(connectionstring))
            {
                using (SqlCommand command = new SqlCommand("SP_AddNewUser", connection))
                {
                    command.CommandType = System.Data.CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@UserName", user.UserName);
                    command.Parameters.AddWithValue("@Password", user.Password);
                    command.Parameters.AddWithValue("@Permissions", user.Permissions);
                    command.Parameters.AddWithValue("@IsActive", user.IsActive);
                    var outidparam = new SqlParameter("@NewUserID", System.Data.SqlDbType.Int)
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

        public static bool DeleteUser(int UserID)
        {

            using (var connection = new SqlConnection(connectionstring))
            using (var command = new SqlCommand("SP_DeleteUser", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@UserID", UserID);

                connection.Open();

                int rowsAffected = (int)command.ExecuteScalar();
                return (rowsAffected == 1);


            }
        }

        public static bool UpdateUser(UserSTDO user)
        {

            using (SqlConnection connection = new SqlConnection(connectionstring))
            {
                using (SqlCommand command = new SqlCommand("SP_UpdateUser", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@UserID", user.UserID);
                    command.Parameters.AddWithValue("@UserName", user.UserName);
                    command.Parameters.AddWithValue("@Password", user.Password);
                    command.Parameters.AddWithValue("@Permissions", user.Permissions);
                    command.Parameters.AddWithValue("@IsActive", user.IsActive);


                    connection.Open();
                    command.ExecuteNonQuery();
                    return true;





                }
            }
        }

        public static DataTable GetAllUsers()
        {
            DataTable dt = new DataTable();

            using (SqlConnection connection = new SqlConnection(connectionstring))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllUsers", connection))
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
