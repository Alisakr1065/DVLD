using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Access
{
    public class TestsData
    {
        public static bool Find(int id, ref int testAppointmentID, ref bool testResult, ref string notes, ref int createdByUserID)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = "SELECT * FROM Tests WHERE TestID = @ID";

            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@ID", id);

            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    IsFound = true;

                    testAppointmentID = (int)reader["TestAppointmentID"];
                    testResult = (bool)reader["TestResult"];
                    notes = reader["notes"] != DBNull.Value ? (string)reader["notes"] : string.Empty;
                    createdByUserID = (int)reader["CreatedByUserID"];
                    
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

        public static int AddNew(int appointmentID, bool testResult, string notes, int createdByUserID)
        {

            int ID = -1;

            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = @"INSERT INTO Tests(TestAppointmentID, TestResult, Notes, CreatedByUserID) 
                            Values (@appointmentID, @testResult, @notes, @createdByUserID);
                             Select Scope_Identity();";


            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@appointmentID", appointmentID);
            cmd.Parameters.AddWithValue("@testResult", testResult);
            cmd.Parameters.AddWithValue("@notes", notes ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@createdByUserID", createdByUserID);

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

        public static bool Update(int ID, int appointmentID, bool testResult, string notes, int createdByUserID)
        {
            int RowsAffected = 0;
            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = @"UPDATE Tests SET 
                                    TestAppointmentID = @appointmentID,
                                    TestResult = @testResult,
                                    Notes = @notes,
                                    CreatedByUserID = @createdByUserID
                                WHERE TestID = @ID;";


            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@appointmentID", appointmentID);
            cmd.Parameters.AddWithValue("@testResult", testResult);
            cmd.Parameters.AddWithValue("@notes", notes);
            cmd.Parameters.AddWithValue("@createdByUserID", createdByUserID);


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
        
        public static int GetPassedTestCount(int LocalDrivingLicenseApplicationID)
        {
            int count = 0;

            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = @"SELECT PassedTestCount = count(TestTypeID) FROM Tests INNER JOIN TestAppointments 
                                 ON Tests.TestAppointmentID = TestAppointments.TestAppointmentID 
                              WHERE LocalDrivingLicenseApplicationID = @ID and TestResult = 1;";


            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@ID", LocalDrivingLicenseApplicationID);

            try
            {
                connection.Open();
                object result = cmd.ExecuteScalar();

                if (result != DBNull.Value && int.TryParse(result.ToString(), out int counter))
                {
                    count = counter;
                }
            }
            catch { count = 0; }
            finally { connection.Close(); }
            return count;
        }

        public static bool GetLastTestPerPersonAndLicenseClass(int PersonID, int LicenseClassID, int TestTypeID, 
            ref int TestID, ref int TestAppointmentID, ref bool TestResult, ref string Notes, ref int CreatedByUserID)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = @"SELECT  top 1 Tests.TestID, Tests.TestAppointmentID, Tests.TestResult,  Tests.Notes,
                                            Tests.CreatedByUserID, Applications.ApplicantPersonID
                FROM            LocalDrivingLicenseApplications INNER JOIN
                                         Tests INNER JOIN
                                         TestAppointments ON Tests.TestAppointmentID = TestAppointments.TestAppointmentID ON LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = TestAppointments.LocalDrivingLicenseApplicationID INNER JOIN
                                         Applications ON LocalDrivingLicenseApplications.ApplicationID = Applications.ApplicationID
                WHERE        (Applications.ApplicantPersonID = @PersonID) 
                  AND        (LocalDrivingLicenseApplications.LicenseClassID = @LicenseClassID)
                  AND        ( TestAppointments.TestTypeID=@TestTypeID)
                ORDER BY Tests.TestAppointmentID DESC";

            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@PersonID", PersonID);
            cmd.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);
            cmd.Parameters.AddWithValue("@TestTypeID", TestTypeID);

            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    IsFound = true;

                    TestID = (int)reader["TestID"];
                    TestAppointmentID = (int)reader["TestAppointmentID"];
                    Notes = reader["notes"] != DBNull.Value ? (string)reader["notes"] : string.Empty;
                    TestResult = (bool)reader["TestResult"];
                    CreatedByUserID = (int)reader["CreatedByUserID"];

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

        public static bool Delete(int ID)
        {
            int RowsAffected = 0;
            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = @"DELETE FROM Tests WHERE TestID = @ID;";


            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@IID", ID);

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
