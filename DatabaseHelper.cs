using System;
using System.Data;
using System.Data.SqlClient;

namespace WasteManagementSystem
{
    public static class DatabaseHelper
    {
        private const string ConnectionString = "data source=DESKTOP-3LGATT9\\SQLEXPRESS; database=PROJECT; integrated security=SSPI";

        public static int ExecuteNonQuery(string query, SqlParameter[] parameters = null)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(ConnectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        if (parameters != null)
                        {
                            command.Parameters.AddRange(parameters);
                        }

                        connection.Open();
                        return command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Database error: {ex.Message}", ex);
            }
        }

        public static object ExecuteScalar(string query, SqlParameter[] parameters = null)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(ConnectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        if (parameters != null)
                        {
                            command.Parameters.AddRange(parameters);
                        }

                        connection.Open();
                        return command.ExecuteScalar();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Database error: {ex.Message}", ex);
            }
        }

        public static DataTable ExecuteQuery(string query, SqlParameter[] parameters = null)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(ConnectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        if (parameters != null)
                        {
                            command.Parameters.AddRange(parameters);
                        }

                        SqlDataAdapter adapter = new SqlDataAdapter(command);
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        return dataTable;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Database error: {ex.Message}", ex);
            }
        }

        public static void ExecuteTransaction(Action<SqlConnection, SqlTransaction> action)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(ConnectionString))
                {
                    connection.Open();
                    using (SqlTransaction transaction = connection.BeginTransaction())
                    {
                        try
                        {
                            action(connection, transaction);
                            transaction.Commit();
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Database transaction error: {ex.Message}", ex);
            }
        }

        public static bool IsUserSubscribed(string username)
        {
            try
            {
                string query = "SELECT COUNT(*) FROM [dbo].[Registration] WHERE USERNAME = @Username";
                SqlParameter[] parameters = new[] { new SqlParameter("@Username", username) };
                
                object result = ExecuteScalar(query, parameters);
                return (int)result > 0;
            }
            catch
            {
                return false;
            }
        }

        public static bool IsUserPremium(string username)
        {
            try
            {
                string query = "SELECT COUNT(*) FROM [dbo].[Registration] WHERE USERNAME = @Username AND IsPremium = 1";
                SqlParameter[] parameters = new[] { new SqlParameter("@Username", username) };
                
                object result = ExecuteScalar(query, parameters);
                return (int)result > 0;
            }
            catch
            {
                return false;
            }
        }
    }
}
