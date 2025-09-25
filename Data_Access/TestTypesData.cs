using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Access
{
    public class TestTypesData
    {
        public static bool GetTestByID(int id, ref string Title, ref string Description, ref float Fees)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = "SELECT * FROM TestTypes WHERE TestTypeID = @ID";

            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@ID", id);

            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    IsFound = true;

                    Title = (string)reader["TestTypeTitle"];
                    Description = (string)reader["TestTypeDescription"];
                    Fees = Convert.ToSingle(reader["TestTypeFees"]);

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

        public static bool Update(int ID, string Title, string Description, float Fees)
        {
            int RowsAffected = 0;
            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = @"UPDATE TestTypes SET 
                                    TestTypeTitle = @Title,
                                    TestTypeDescription = @Description,
                                    TestTypeFees = @Fees
                                WHERE TestTypeID = @ID;";


            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@ID", ID);
            cmd.Parameters.AddWithValue("@Fees", Fees);
            cmd.Parameters.AddWithValue("@Description", Description);
            cmd.Parameters.AddWithValue("@Title", Title);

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
       
        public static DataTable GetAllTestTypes()
        {
            DataTable dtApps = new DataTable();

            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);
            string query = "SELECT * FROM TestTypes";
            SqlCommand CMD = new SqlCommand(query, connection);

            try
            {
                connection.Open();
                SqlDataReader reader = CMD.ExecuteReader();

                if (reader.HasRows)
                {
                    dtApps.Load(reader);
                }
                reader.Close();
            }
            catch { }
            finally
            {
                connection.Close();
            }
            return dtApps;
        }


        public static float GetTestTypeFees(int TypeID)
        {
            float fees = 0;

            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);
            string query = @"SELECT TestTypeFees FROM TestTypes WHERE TestTypeID = @ID";

            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@ID", TypeID);

            try
            {
                connection.Open();

                object feesResult = cmd.ExecuteScalar();

                if (feesResult != null && float.TryParse(feesResult.ToString(), out float result))
                {
                    fees = result;
                }
            }
            catch { }
            finally { connection.Close(); }
            return fees;
        }

    }
}
