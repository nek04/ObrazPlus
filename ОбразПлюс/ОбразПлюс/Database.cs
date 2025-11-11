using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ОбразПлюс
{
    public class DatabaseManager
    {
        private string connectionString;
        public DatabaseManager(string connectionString = "Data Source=ADCLG1;Initial Catalog=Пазов_УП;Integrated Security=True;")
        //public DatabaseManager(string connectionString = "Data Source=DESKTOP-B4NCTTD\\SQLEXPRESS;Initial Catalog=Пазов_УП;Integrated Security=True;")
        {
            this.connectionString = connectionString;
        }

        public DataTable GetData(string query)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                        {
                            adapter.Fill(dataTable);
                        }
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Ошибка при получении данных из базы данных", ex);
                }
            }

            return dataTable;
        }

        public bool ExecuteNonQuery(string query, SqlParameter[] parameters)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    try
                    {
                        command.Parameters.AddRange(parameters);
                        connection.Open();
                        int affectedRows = command.ExecuteNonQuery();
                        return affectedRows > 0;
                    }
                    catch (Exception ex)
                    {
                        throw new Exception("Ошибка при выполнении запроса", ex);
                    }
                }
            }
        }

        public void ExecuteNonQueryNotSql(string query)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static string ComputeSha256Hash(string rawData)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(rawData));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                    builder.Append(b.ToString("x2")); // hex format
                return builder.ToString();
            }
        }
    }
}
