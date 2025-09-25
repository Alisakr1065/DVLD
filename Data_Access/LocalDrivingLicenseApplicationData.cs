using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Data_Access
{
    public class LocalDrivingLicenseApplicationData
    {

        public static bool FindByLDApplicationID(int id, ref int applicationID, ref int licenseClassID)
        {

            bool isFound = false;

            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = "SELECT * FROM LocalDrivingLicenseApplications WHERE LocalDrivingLicenseApplicationID = @id";

            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@id", id);


            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;
                    applicationID = (int)reader["applicationID"];
                    licenseClassID = (int)reader["licenseClassID"];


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

        public static int AddNew(int ApplicationID, int LicenseClassID)
        {

            int ID = -1;

            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = @"INSERT INTO LocalDrivingLicenseApplications(ApplicationID, LicenseClassID) 
                     Values (@ApplicationID, @LicenseClassID);
                      Select Scope_Identity();";


            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            cmd.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);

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
        
        public static bool Update(int LDLApplicationID, int ApplicationID, int LicenseClassID)
        {
            int RowsAffected = -1;

            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = @"UPDATE LocalDrivingLicenseApplications
                             SET ApplicationID = @ApplicationID, 
                                 LicenseClassID = @LicenseClassID
                             WHERE LocalDrivingLicenseApplicationID = @id";


            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@id", LDLApplicationID);
            cmd.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            cmd.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);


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
        
        public static DataTable GetAllApplications()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = "SELECT * FROM LocalDrivingLicenseApplications_View;";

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
            finally{ connection.Close(); }
            return dt;
        }

        public static bool Delete(int ID)
        {
            int RowsAffected = 0;
            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = @"DELETE FROM LocalDrivingLicenseApplications WHERE LocalDrivingLicenseApplicationID = @ID;";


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

        public static bool HasPassedTest(int LDLApplicationID, int testTypeID)
        {
            bool passed = false;

            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = @"SELECT top 1 TestResult
                            FROM LocalDrivingLicenseApplications 
                                 INNER JOIN TestAppointments 
                                       ON LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = TestAppointments.LocalDrivingLicenseApplicationID 
                                 INNER JOIN Tests 
							           ON Tests.TestAppointmentID = TestAppointments.TestAppointmentID                            
                                 WHERE
                                        (LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = @ID)  
                                 AND    (TestAppointments.TestTypeID = @TestTypeID)
                                 ORDER BY TestAppointments.TestAppointmentID desc";


            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@ID", LDLApplicationID);
            cmd.Parameters.AddWithValue("@TestTypeID", testTypeID);

            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                passed = reader.HasRows;

                reader.Close();
            }

            catch { passed = false; }

            finally
            {
                connection.Close();
            }

            return passed;
        }
            
        public static bool IsThereAnActiveScheduledTest(int LDLApplicationID, int TestTypeID)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = @"SELECT top 1 Found=1
                            FROM LocalDrivingLicenseApplications INNER JOIN
                                 TestAppointments ON LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = TestAppointments.LocalDrivingLicenseApplicationID 
                            WHERE
                            (LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = @ID)  
                            AND(TestAppointments.TestTypeID = @TestTypeID) and isLocked = 0
                            ORDER BY TestAppointments.TestAppointmentID desc";


            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@ID", LDLApplicationID);
            cmd.Parameters.AddWithValue("@TestTypeID", TestTypeID);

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

        public static bool DoesAttendTheTest(int LDLApplicationID, int TestTypeID)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = @"SELECT top 1 Found = 1
                            FROM LocalDrivingLicenseApplications INNER JOIN
                                 TestAppointments ON LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = TestAppointments.LocalDrivingLicenseApplicationID INNER JOIN
                                 Tests ON TestAppointments.TestAppointmentID = Tests.TestAppointmentID
                            WHERE
                            (LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = @ID)
                            AND(TestAppointments.TestTypeID = @TestTypeID)
                            ORDER BY TestAppointments.TestAppointmentID desc";
            


            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@ID", LDLApplicationID);
            cmd.Parameters.AddWithValue("@TestTypeID", TestTypeID);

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
        public static int TotalTrialsPerTestType(int LDLApplicationID, int TestTypeID)
        {
            int Trials = 0;

            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = @"SELECT TotalTrials = count(Tests.TestID)
                            FROM LocalDrivingLicenseApplications INNER JOIN
                                 TestAppointments ON LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = TestAppointments.LocalDrivingLicenseApplicationID INNER JOIN
                                 Tests ON TestAppointments.TestAppointmentID = Tests.TestAppointmentID
                            WHERE
                            (LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = @ID)
                            AND(TestAppointments.TestTypeID = @TestTypeID);";
            


            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@ID", LDLApplicationID);
            cmd.Parameters.AddWithValue("@TestTypeID", TestTypeID);

            try
            {
                connection.Open();
                object reader = cmd.ExecuteScalar();

                if (reader != System.DBNull.Value && int.TryParse(reader.ToString(), out int result))
                {
                    Trials = result;
                }
                else { Trials = 0; }
                
            }

            catch { Trials = 0; }

            finally
            {
                connection.Close();
            }

            return Trials;
        }

        public static int IsActiveApplication(int ApplicantPersonID, int LicenseClassID)
        {
            int ApplciationID = -1;

            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = @"SELECT Applications.ApplicationID FROM Applications INNER JOIN LocalDrivingLicenseApplications
                                 ON Applications.ApplicationID = LocalDrivingLicenseApplications.ApplicationID

						         Where Applications.ApplicantPersonID = @ApplicantPersonID
                                   AND LocalDrivingLicenseApplications.LicenseClassID = @LicenseClassID 
                                   AND Applications.ApplicationStatus = 1;";


            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@ApplicantPersonID", ApplicantPersonID);
            cmd.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);


            try
            {
                connection.Open();
                object result = cmd.ExecuteScalar();

                if(result != null && int.TryParse(result.ToString(), out int ID))
                {
                    ApplciationID = ID;
                }
            }

            catch
            {
                ApplciationID = -1;
            }

            finally { connection.Close(); }

            return ApplciationID;

        }

        public static int DoesLicenseIssuedAndGetID(int PersonID, int LicenseClassID)
        {
            int id = -1;

            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);
            string query = @"SELECT   Licenses.LicenseID  FROM Licenses INNER JOIN  Applications 
                                 ON   Licenses.ApplicationID = Applications.ApplicationID
                              WHERE   Applications.ApplicantPersonID = @PersonID AND Licenses.LicenseClass = @LicenseClassID;";

            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@PersonID", PersonID);
            cmd.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);

            try
            {
                connection.Open();
                object result = cmd.ExecuteScalar();

                if(result != null && int.TryParse(result.ToString(), out int selectedid))
                {
                    id = selectedid;
                }


            }
            catch { id = -1; }
            finally { connection.Close(); }

            return id;

        }

        public static bool DoesLicenseIssued(int PersonID, int LicenseClassID)
        {
            return DoesLicenseIssuedAndGetID(PersonID, LicenseClassID) != -1;
        }


        public static int IssueDrivingLicenseForFirstTime(int applicationID, int driverID, int licenseClassID, DateTime issueDate,
          DateTime expirationDate, string notes, float fees, bool isActive, byte issueReason, int createdByUserID)
        {

            int ID = -1;

            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = @"INSERT INTO Licenses(ApplicationID, DriverID, LicenseClass, IssueDate, ExpirationDate, Notes, PaidFees,
                                                 IsActive, IssueReason, CreatedByUserID) 
                            Values (@appliationID, @driverID, @licenseClassID, @issueDate, @expirationDate, @notes, @fees,
                                                 @isActive, @issueReason, @createdByUserID);
                             Select Scope_Identity();";


            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@appliationID", applicationID);
            cmd.Parameters.AddWithValue("@driverID", driverID);
            cmd.Parameters.AddWithValue("@licenseClassID", licenseClassID);
            cmd.Parameters.AddWithValue("@issueDate", issueDate);
            cmd.Parameters.AddWithValue("@expirationDate", expirationDate);
            cmd.Parameters.AddWithValue("@notes", notes);
            cmd.Parameters.AddWithValue("@fees", fees);
            cmd.Parameters.AddWithValue("@isActive", isActive);
            cmd.Parameters.AddWithValue("@issueReason", issueReason);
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

    }
}
