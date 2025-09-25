using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Access
{
    public class DetainedLicensesData
    {
        public static bool GetByDetainID(int detainID, ref int licenseID, ref DateTime detainDate, ref float fineFees, ref int createdByUserID,
                                 ref bool isReleased, ref DateTime releaseDate, ref int releasedByUserID, ref int releaseApplicationID)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = "SELECT * FROM DetainedLicenses WHERE DetainID = @detainID";

            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@detainID", detainID);

            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    IsFound = true;

                    licenseID = (int)reader["LicenseID"];
                    detainDate = (DateTime)reader["DetainDate"];
                    fineFees = Convert.ToSingle(reader["FineFees"]);
                    createdByUserID = (int)reader["CreatedByUserID"];
                    isReleased = (bool)reader["IsReleased"];
                    if (!isReleased)
                    {
                        releaseDate = DateTime.MaxValue;
                        releasedByUserID = -1;
                        releaseApplicationID = -1;
                    }
                    else
                    {
                        releaseDate = (DateTime)reader["ReleaseDate"];
                        releasedByUserID = (int)reader["ReleasedByUserID"];
                        releaseApplicationID = (int)reader["ReleaseApplicationID"];
                    }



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

        public static bool GetByLicenseID(int LicenseID, ref int detainID, ref DateTime detainDate, ref float fineFees, ref int createdByUserID,
                                 ref bool isReleased, ref DateTime releaseDate, ref int releasedByUserID, ref int releaseApplicationID)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = "SELECT * FROM DetainedLicenses WHERE LicenseID = @LicenseID";

            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@LicenseID", LicenseID);

            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    IsFound = true;


                    detainID = (int)reader["DetainID"];
                    detainDate = (DateTime)reader["DetainDate"];
                    fineFees = Convert.ToSingle(reader["FineFees"]);
                    createdByUserID = (int)reader["CreatedByUserID"];
                    isReleased = (bool)reader["IsReleased"];

                    if(!isReleased)
                    {
                        releaseDate = DateTime.MaxValue;
                        releasedByUserID = -1;
                        releaseApplicationID = -1;
                    }
                    else
                    {
                        releaseDate = (DateTime)reader["ReleaseDate"];
                        releasedByUserID = (int)reader["ReleasedByUserID"];
                        releaseApplicationID = (int)reader["ReleaseApplicationID"];
                    }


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

        public static bool IsLicenseDetained(int LicenseID)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = "SELECT Found = 1 FROM DetainedLicenses WHERE LicenseID = @LicenseID AND IsReleased = 0;";

            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@LicenseID", LicenseID);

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

        public static DataTable GetAllDetainedLicenses()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = @"SELECT  * From DetainedLicenses;";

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



        public static int AddNew(int licenseID, DateTime detainDate, float fineFees, int createdByUserID)
        {

            int ID = -1;

            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = @"INSERT INTO DetainedLicenses       (licenseID, detainDate, fineFees,createdByUserID) 
                            Values                              (@licenseID, @detainDate, @fineFees, @createdByUserID);
                             Select Scope_Identity();";


            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@licenseID", licenseID);
            cmd.Parameters.AddWithValue("@detainDate", detainDate);
            cmd.Parameters.AddWithValue("@fineFees", fineFees);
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

        public static bool Update(int DetainID, int licenseID, DateTime detainDate, float fineFees, int createdByUserID)
        {

            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = @"UPDATE DetainedLicenses
                           SET LicenseID = @licenseID,
                               DetainDate = @detainDate,
                               FineFees = @fineFees,
                               CreatedByUserID = @CreatedByUserID,
                         WHERE DetainID = @DetainID";

            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@DetainID", DetainID);
            cmd.Parameters.AddWithValue("@licenseID", licenseID);
            cmd.Parameters.AddWithValue("@detainDate", detainDate);
            cmd.Parameters.AddWithValue("@fineFees", fineFees);
            cmd.Parameters.AddWithValue("@createdByUserID", createdByUserID);


            try
            {
                connection.Open();
                rowsAffected = cmd.ExecuteNonQuery();

            }
            catch
            {
                return false;
            }

            finally
            {
                connection.Close();
            }

            return (rowsAffected > 0);
        }
        public static bool ReleaseDetainedLicense(int DetainID, int releaseApplicationID , int releasedByUserID)
        {

            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = @"UPDATE DetainedLicenses
                           SET IsReleased = 1,
                               ReleasedByUserID = @releasedByUserID,
                               ReleaseDate = @ReleaseDate,
                               ReleaseApplicationID = @releaseApplicationID
                         WHERE DetainID = @DetainID";

            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@DetainID", DetainID);
            cmd.Parameters.AddWithValue("@releasedByUserID", releasedByUserID);
            cmd.Parameters.AddWithValue("@ReleaseDate", DateTime.Now);
            cmd.Parameters.AddWithValue("@releaseApplicationID", releaseApplicationID);


            try
            {
                connection.Open();
                rowsAffected = cmd.ExecuteNonQuery();

            }
            catch
            {
                return false;
            }

            finally
            {
                connection.Close();
            }

            return (rowsAffected > 0);
        }

    }
}
