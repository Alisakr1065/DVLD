using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Access
{
    public class TestAppointmentsData
    {

        public static bool Find(int id, ref int testTypeID, ref int localDrivingLicenseApplicationID,
           ref DateTime appointmentDate, ref float paidFees, ref int createdByUserID, ref bool isLocked, ref int retakeTestApplicationID)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = "SELECT * FROM TestAppointments WHERE TestAppointmentID = @ID";

            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@ID", id);

            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    IsFound = true;

                    testTypeID = (int)reader["TestTypeID"];
                    localDrivingLicenseApplicationID = (int)reader["localDrivingLicenseApplicationID"];
                    appointmentDate = (DateTime)(reader["AppointmentDate"]);
                    paidFees = Convert.ToSingle(reader["PaidFees"]);
                    createdByUserID = (int)reader["CreatedByUserID"];
                    isLocked = (bool)reader["IsLocked"];
                    retakeTestApplicationID = reader["RetakeTestApplicationID"] == DBNull.Value ? -1 : (int)reader["RetakeTestApplicationID"];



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


        public static int FindActiveAppointmentID(int localDrivingLicenseApplicationID)
        {
            int id = -1;

            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = "SELECT top 1 TestAppointmentID FROM TestAppointments WHERE LocalDrivingLicenseApplicationID = @ID AND IsLocked = 0";

            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@ID", localDrivingLicenseApplicationID);

            try
            {
                connection.Open();
                object result = cmd.ExecuteScalar();

                if (result != DBNull.Value && int.TryParse(result.ToString(), out int selectedID))
                {
                    id = selectedID;
                }
              

            }

            catch {  }

            finally
            {
                connection.Close();
            }

            return id;
        }

        public static bool IsLocked(int ID)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = "SELECT Found = 1 FROM TestAppointments WHERE TestAppointmentID = @ID AND IsLocked = 1;";

            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@ID", ID);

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

        public static bool LockAppointment(int ID)
        {
            int RowsAffected = 0;
            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = @"UPDATE TestAppointments SET 
                                    isLocked = 1
                                WHERE TestAppointmentID = @TestAppointmentID;";


            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@TestAppointmentID", ID);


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


        public static int AddNew(int testTypeID, int localDrivingLicenseApplicationID,
            DateTime appointmentDate, float paidFees, int createdByUserID, int retakeTestApplicationID)
        {

            int ID = -1;

            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = @"INSERT INTO TestAppointments(TestTypeID, LocalDrivingLicenseApplicationID, AppointmentDate,
                                PaidFees, CreatedByUserID, IsLocked, RetakeTestApplicationID) 
                            Values (@TestTypeID, @LDLApp, @AppointmentDate, @PaidFees, @CreatedByUserID,0, @RetakeTestApplicationID);
                             Select Scope_Identity();";


            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@TestTypeID", testTypeID);
            cmd.Parameters.AddWithValue("@LDLApp", localDrivingLicenseApplicationID);
            cmd.Parameters.AddWithValue("@AppointmentDate", appointmentDate);
            cmd.Parameters.AddWithValue("@PaidFees", paidFees);
            cmd.Parameters.AddWithValue("@CreatedByUserID", createdByUserID);

            if (retakeTestApplicationID != -1)
                cmd.Parameters.AddWithValue("@RetakeTestApplicationID", retakeTestApplicationID);

            else
            {
                cmd.Parameters.AddWithValue("@RetakeTestApplicationID", DBNull.Value);
            }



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

        public static bool Update(int TestAppointmentID, int testTypeID, int localDrivingLicenseApplicationID,
            DateTime appointmentDate, float paidFees, int createdByUserID, bool isLocked, int retakeTestApplicationID)
        {
            int RowsAffected = 0;
            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = @"UPDATE TestAppointments SET 
                                    testTypeID = @testTypeID,
                                    localDrivingLicenseApplicationID = @localDrivingLicenseApplicationID,
                                    appointmentDate = @appointmentDate,
                                    paidFees = @paidFees,
                                    createdByUserID = @createdByUserID,
                                    isLocked = @isLocked,
                                    RetakeTestApplicationID = @retakeTestApplicationID
                                WHERE TestAppointmentID = @TestAppointmentID;";


            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);
            cmd.Parameters.AddWithValue("@TestTypeID", testTypeID);
            cmd.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", localDrivingLicenseApplicationID);
            cmd.Parameters.AddWithValue("@AppointmentDate", appointmentDate);
            cmd.Parameters.AddWithValue("@PaidFees", paidFees);
            cmd.Parameters.AddWithValue("@Createdbyuserid", createdByUserID);
            cmd.Parameters.AddWithValue("@IsLocked", isLocked);
            
            if (retakeTestApplicationID != -1)
                cmd.Parameters.AddWithValue("@RetakeTestApplicationID", retakeTestApplicationID);

            else
            {
                cmd.Parameters.AddWithValue("@RetakeTestApplicationID", DBNull.Value);
            }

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

            string query = @"DELETE FROM TestAppointments WHERE TestAppointmentID = @TestAppointmentID;";


            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@TestAppointmentID", ID);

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

        public static DataTable GetAllAppointments()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = @"SELECT  *  FROM TestAppointments_View;";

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
        public static DataTable GetAppointmentPersLDLAppAndTestType(int LDLAppID, int testTypeID)
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = @"SELECT TestAppointmentID, AppointmentDate,PaidFees, IsLocked
                        FROM TestAppointments
                        WHERE   TestTypeID = @TestTypeID
                        AND     LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID
                        order by TestAppointmentID desc";

            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LDLAppID);
            cmd.Parameters.AddWithValue("@TestTypeID", testTypeID);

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
