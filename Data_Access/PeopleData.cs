using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Access
{
    public class PeopleData
    {
        public static bool GetPersonByID(int id, ref string NationalNo, ref string FirstName, ref string SecondName,
            ref string ThirdName, ref string LastName, ref DateTime DateOfBirth, ref int Gender,
            ref string Address, ref string Phone, ref string Email, ref int NationalityCountryID, ref string ImagePath)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = "SELECT * FROM People WHERE PersonID = @PersonID";

            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@PersonID", id);

            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    IsFound = true;

                    NationalNo = reader["NationalNo"] != DBNull.Value ? (string)reader["NationalNo"] : string.Empty;
                    FirstName = reader["FirstName"] != DBNull.Value ? (string)reader["FirstName"] : string.Empty;
                    SecondName = reader["SecondName"] != DBNull.Value ? (string)reader["SecondName"] : string.Empty;
                    ThirdName = reader["ThirdName"] != DBNull.Value ? (string)reader["ThirdName"] : string.Empty;
                    LastName = reader["LastName"] != DBNull.Value ? (string)reader["LastName"] : string.Empty;
                    Email = reader["Email"] != DBNull.Value ? (string)reader["Email"] : string.Empty;
                    Phone = reader["Phone"] != DBNull.Value ? (string)reader["Phone"] : string.Empty;
                    Address = reader["Address"] != DBNull.Value ? (string)reader["Address"] : string.Empty;
                    ImagePath = reader["ImagePath"] != DBNull.Value ? (string)reader["ImagePath"] : string.Empty;
                    DateOfBirth = (DateTime)reader["DateOfBirth"];
                    NationalityCountryID = reader["NationalityCountryID"] != DBNull.Value ? (int)reader["NationalityCountryID"] : -1;
                    Gender = reader["Gender"] != DBNull.Value && int.TryParse(reader["Gender"].ToString(), out int genderValue) ? genderValue : -1;

                    //Gender = reader["Gender"] != DBNull.Value ? (int)reader["Gender"] : -1;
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

        public static bool GetPersonByNationalNo(string NationalNo, ref int PersonId, ref string FirstName, ref string SecondName,
            ref string ThirdName, ref string LastName, ref DateTime DateOfBirth,
            ref int Gender, ref string Address, ref string Phone, ref string Email, ref int NationalityCountryID,
            ref string ImagePath)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = "SELECT * FROM People WHERE NationalNo = @NationalNo";

            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@NationalNo", NationalNo);

            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    IsFound = true;

                    PersonId = reader["PersonId"] != DBNull.Value ? (int)reader["PersonId"] : -1;
                    FirstName = reader["FirstName"] != DBNull.Value ? (string)reader["FirstName"] : string.Empty;
                    SecondName = reader["SecondName"] != DBNull.Value ? (string)reader["SecondName"] : string.Empty;
                    ThirdName = reader["ThirdName"] != DBNull.Value ? (string)reader["ThirdName"] : string.Empty;
                    LastName = reader["LastName"] != DBNull.Value ? (string)reader["LastName"] : string.Empty;
                    Email = reader["Email"] != DBNull.Value ? (string)reader["Email"] : string.Empty;
                    Phone = reader["Phone"] != DBNull.Value ? (string)reader["Phone"] : string.Empty;
                    Address = reader["Address"] != DBNull.Value ? (string)reader["Address"] : string.Empty;
                    ImagePath = reader["ImagePath"] != DBNull.Value ? (string)reader["ImagePath"] : string.Empty;
                    DateOfBirth = (DateTime)reader["DateOfBirth"];
                    Gender = reader["Gender"] != DBNull.Value && int.TryParse(reader["Gender"].ToString(), out int genderValue) ? genderValue : -1;
                    NationalityCountryID = reader["NationalityCountryID"] != DBNull.Value ? (int)reader["NationalityCountryID"] : -1;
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


        public static bool IsExistByID(int id)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = "SELECT Found = 1 FROM People WHERE PersonID = @PersonID";

            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@PersonID", id);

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


        public static bool IsExistByNationalNo(string NationalNo)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = "SELECT Found = 1 FROM People WHERE NationalNo = @NationalNo";

            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@NationalNo", NationalNo);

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


        public static int AddNew(string NationalNo, string FirstName, string SecondName,
            string ThirdName, string LastName, DateTime DateOfBirth, int Gender, string Address,
            string Phone, string Email, int NationalityCountryID, string ImagePath)
        {

            int ID = -1;

            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = @"INSERT INTO People(NationalNo, FirstName, SecondName, ThirdName,
                                LastName, DateOfBirth, Gender, Address, Phone, Email, NationalityCountryID, ImagePath) 
                            Values (@NationalNo, @FirstName, @SecondName, @ThirdName, @LastName,@DateOfBirth,
                                    @Gender, @Address, @Phone, @Email, @NationalityCountryID, @ImagePath);
                             Select Scope_Identity();";


            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@NationalNo", NationalNo);
            cmd.Parameters.AddWithValue("@FirstName", FirstName);
            cmd.Parameters.AddWithValue("@SecondName", SecondName);
            cmd.Parameters.AddWithValue("@ThirdName", ThirdName);
            cmd.Parameters.AddWithValue("@LastName", LastName);
            cmd.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
            cmd.Parameters.AddWithValue("@Gender", Gender);
            cmd.Parameters.AddWithValue("@Address", Address);
            cmd.Parameters.AddWithValue("@Phone", Phone);
            cmd.Parameters.AddWithValue("@Email", Email);
            cmd.Parameters.AddWithValue("@NationalityCountryID", NationalityCountryID);

            if (ImagePath != "")
                cmd.Parameters.AddWithValue("@ImagePath", ImagePath);
            else
                cmd.Parameters.AddWithValue("@ImagePath", System.DBNull.Value);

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

        public static bool Update(int PersonID, string NationalNo, string FirstName,
            string SecondName, string ThirdName, string LastName, DateTime DateOfBirth,
            int Gender, string Address, string Phone, string Email, int NationalityCountryID, string ImagePath)
        {
            int RowsAffected = 0;
            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = @"UPDATE People SET 
                                    NationalNo = @NationalNo,
                                    FirstName = @FirstName,
                                    SecondName = @SecondName,
                                    ThirdName = @ThirdName,
                                    LastName = @LastName,
                                    DateOfBirth = @DateOfBirth,
                                    Gender = @Gender,
                                    Address = @Address,
                                    Phone = @Phone,
                                    Email = @Email,
                                    NationalityCountryID = @NationalityCountryID,
                                    ImagePath = @ImagePath
                                WHERE PersonID = @PersonID;";


            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@PersonID", PersonID);
            cmd.Parameters.AddWithValue("@NationalNo", NationalNo);
            cmd.Parameters.AddWithValue("@FirstName", FirstName);
            cmd.Parameters.AddWithValue("@SecondName", SecondName);
            cmd.Parameters.AddWithValue("@ThirdName", ThirdName);
            cmd.Parameters.AddWithValue("@LastName", LastName);
            cmd.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
            cmd.Parameters.AddWithValue("@Gender", Gender);
            cmd.Parameters.AddWithValue("@Address", Address);
            cmd.Parameters.AddWithValue("@Phone", Phone);
            cmd.Parameters.AddWithValue("@Email", Email);
            cmd.Parameters.AddWithValue("@NationalityCountryID", NationalityCountryID);

            if (ImagePath != "")
                cmd.Parameters.AddWithValue("@ImagePath", ImagePath);
            else
                cmd.Parameters.AddWithValue("@ImagePath", System.DBNull.Value);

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


        public static bool Delete(int ID)
        {
            int RowsAffected = 0;
            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = @"DELETE FROM People WHERE PersonID = @PersonID;";


            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@PersonID", ID);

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

        public static DataTable GetAllPeople()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = @"SELECT        
                             PersonID, NationalNo, FirstName, SecondName, ThirdName, LastName, DateOfBirth, Gender = 
                            case
                                when Gender = 0 then 'Male'
                                when Gender = 1 then 'Female'   
                           end,
                            Email,
                            NationalityCountryID, Phone, Address, ImagePath
                           FROM            People";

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
