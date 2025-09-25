using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Data_Access
{
    public class GeneralApplicationsData
    {

        public static bool FindByApplicationID(int id, ref int applicantPersonID, ref DateTime applicationDate,ref  DateTime lastStatusDate,
            ref int applicationTypeID,ref  short applicationStatus,ref  float paidFees,ref int createdByUserID)
        {

            bool isFound = false;

            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = "SELECT * FROM Applications WHERE ApplicationID = @id";

            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@id", id);


            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;
                    applicantPersonID = (int)reader["ApplicantPersonID"];
                    applicationDate = (DateTime)reader["ApplicationDate"];
                    lastStatusDate = (DateTime)reader["LastStatusDate"];
                    applicationTypeID = (int)reader["ApplicationTypeID"];
                    applicationStatus = Convert.ToInt16(reader["ApplicationStatus"]);
                    paidFees = Convert.ToSingle(reader["PaidFees"]);
                    createdByUserID = (int)reader["CreatedByUserID"];

                }
                else
                    isFound = false;

                reader.Close();
            }
            catch
            {
                isFound = false;

            }
            finally
            {
                connection.Close();

            }
            return isFound;
        }


        public static bool IsExistByID(int id)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = "SELECT Found = 1 FROM Applications WHERE ApplicationID = @id";

            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@id", id);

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


        public static int AddNew(int applicantPersonID, DateTime applicationDate, DateTime lastStatusDate,
             int applicationTypeID, short applicationStatus, float paidFees, int createdByUserID)
        {

            int ID = -1;

            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = @"INSERT INTO Applications(ApplicantPersonID, ApplicationDate, LastStatusDate, ApplicationTypeID,
                                ApplicationStatus, PaidFees, CreatedByUserID) 
                            Values (@ApplicantPersonID, @ApplicationDate, @LastStatusDate, @ApplicationTypeID,
                                @ApplicationStatus, @PaidFees, @CreatedByUserID);
                             Select Scope_Identity();";


            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@ApplicantPersonID", applicantPersonID);
            cmd.Parameters.AddWithValue("@ApplicationDate", applicationDate);
            cmd.Parameters.AddWithValue("@LastStatusDate", lastStatusDate);
            cmd.Parameters.AddWithValue("@ApplicationTypeID", applicationTypeID);
            cmd.Parameters.AddWithValue("@ApplicationStatus", applicationStatus);
            cmd.Parameters.AddWithValue("@PaidFees", paidFees);
            cmd.Parameters.AddWithValue("@CreatedByUserID", createdByUserID);
 

            try
            {
                connection.Open();
                object result = cmd.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    ID = insertedID;
                }

            }

            catch { }

            finally { connection.Close(); }

            return ID;
        }

        public static bool Update(int applicationID, int applicantPersonID, DateTime applicationDate, DateTime lastStatusDate,
             int applicationTypeID, short applicationStatus, float paidFees, int createdByUserID)
        {

            int RowsAffected = 0;
            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = @"UPDATE Applications SET 
                                    applicantPersonID = @applicantPersonID,
                                    applicationDate = @applicationDate,
                                    lastStatusDate = @lastStatusDate,
                                    applicationTypeID = @applicationTypeID,
                                    applicationStatus = @applicationStatus,
                                    paidFees = @paidFees,
                                    createdByUserID = @createdByUserID
                                WHERE ApplicationID = @applicationID;";


            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@ApplicationID", applicationID);
            cmd.Parameters.AddWithValue("@applicantPersonID", applicantPersonID);
            cmd.Parameters.AddWithValue("@applicationDate", applicationDate);
            cmd.Parameters.AddWithValue("@lastStatusDate", lastStatusDate);
            cmd.Parameters.AddWithValue("@applicationTypeID", applicationTypeID);
            cmd.Parameters.AddWithValue("@applicationStatus", applicationStatus);
            cmd.Parameters.AddWithValue("@paidFees", paidFees);
            cmd.Parameters.AddWithValue("@createdByUserID", createdByUserID);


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

        public static bool UpdateStatus(int applicationID, byte applicationStatus)
        {

            int RowsAffected = 0;
            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = @"UPDATE Applications SET 
                                    ApplicationStatus = @applicationStatus
                                WHERE ApplicationID = @applicationID;";


            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@ApplicationID", applicationID);
            cmd.Parameters.AddWithValue("@ApplicationStatus", applicationStatus);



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

            string query = @"DELETE FROM Applications WHERE ApplicationID = @ID;";


            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@ID", ID);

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
    }
}
