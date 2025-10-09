using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;


namespace FoodPickUpSystem.DBConnection
{
    public class DatabaseConnection
    {
        private readonly string _connectionString;

        public DatabaseConnection()
        {
            _connectionString = "Server=localhost;Database=fps_db;Uid=root;Pwd=lester123;";
        }

        public MySqlConnection GetConnection()
        {
            return new MySqlConnection(_connectionString);
        }

        public bool TestConnection(out string message)
        {
            try
            {
                using (var conn = GetConnection())
                {
                    conn.Open();
                    message = "Connection successful.";
                    return true;
                }
            }
            catch (Exception ex)
            {
                message = $"Connection failed: {ex.Message}";
                return false;
            }
        }
    }

}
