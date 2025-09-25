using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Data_Access
{
    public class UsersData
    {
        public static bool GetUserByID(int userid, ref int personid, ref string username, ref string password, ref bool isActive)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = "SELECT * FROM Users WHERE UserID = @UserID";

            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@UserID", userid);

            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    IsFound = true;

                    username = reader["username"] != DBNull.Value ? (string)reader["username"] : string.Empty;
                    personid = reader["PersonId"] != DBNull.Value ? (int)reader["PersonId"] : -1;
                    password = reader["Password"] != DBNull.Value ? (string)reader["Password"] : string.Empty;
                    isActive = (bool)reader["IsActive"];

                }
                else { IsFound = false; }

                reader.Close();
            }

            catch { IsFound = false; }

            finally
            {
                connection.Close();
            }

            return IsFound;
        }


        public static bool GetUserByUserNameAndPassword(string username,  string password, ref int userid, ref int personid,  ref bool isActive)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = "SELECT * FROM Users WHERE UserName = @username AND Password = @password;";

            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@username", username);
            cmd.Parameters.AddWithValue("@password", password);

            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    IsFound = true;

                    userid = (int)reader["userid"];
                    personid = reader["PersonId"] != DBNull.Value ? (int)reader["PersonId"] : -1;
                    isActive = (bool)reader["IsActive"];

                }
                else { IsFound = false; }

                reader.Close();
            }

            catch { IsFound = false; }

            finally
            {
                connection.Close();
            }

            return IsFound;
        }

        public static bool IsExistByID(int userid)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = "SELECT Found = 1 FROM Users WHERE UserID = @UserID";

            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@UserID", userid);

            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                IsFound = reader.HasRows;

                reader.Close();
            }

            catch { IsFound = false; }

            finally
            {
                connection.Close();
            }

            return IsFound;
        }

        public static int AddNew(int personid, string username, string password, bool isActive)
        {

            int ID = -1;

            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = @"INSERT INTO Users(PersonID, UserName, Password, IsActive) 
                            Values (@PersonID, @UserName, @Password, @IsActive);
                             Select Scope_Identity();";


            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@PersonID", personid);
            cmd.Parameters.AddWithValue("@UserName", username);
            cmd.Parameters.AddWithValue("@Password", password);
            cmd.Parameters.AddWithValue("@IsActive", isActive);

            try
            {
                connection.Open();
                object result = cmd.ExecuteScalar();
                connection.Close();

                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    ID = insertedID;
                }

            }

            catch { }

            finally { connection.Close(); }

            return ID;
        }

        public static bool Update(int UserID, int personid, string username, string password, bool isActive)
        {
            int RowsAffected = 0;
            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = @"UPDATE Users SET 
                                    PersonID = @PersonID,
                                    UserName = @UserName,
                                    Password = @Password,
                                    IsActive = @IsActive
                                WHERE UserID = @UserID;";


            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@UserID", UserID);
            cmd.Parameters.AddWithValue("@PersonID", personid);
            cmd.Parameters.AddWithValue("@UserName", username);
            cmd.Parameters.AddWithValue("@Password", password);
            cmd.Parameters.AddWithValue("@IsActive", isActive);

            try
            {
                connection.Open();
                RowsAffected = cmd.ExecuteNonQuery();
            }

            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }

            finally { connection.Close(); }

            return RowsAffected > 0;
        }


        public static bool Delete(int UserID)
        {
            int RowsAffected = 0;
            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = @"DELETE FROM Users WHERE UserID = @UserID;";


            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@UserID", UserID);

            try
            {
                connection.Open();
                RowsAffected = cmd.ExecuteNonQuery();
            }

            catch
            {
                return false;
            }

            finally { connection.Close(); }

            return RowsAffected > 0;
        }

        public static DataTable GetAllUsers()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = @"SELECT UserID, PersonID, UserName, Password, IsActive FROM Users;";

            SqlCommand cmd = new SqlCommand(query, connection);

            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                }

                reader.Close();
            }

            catch { }

            finally
            {
                connection.Close();
            }
            return dt;
        }

    }
}
