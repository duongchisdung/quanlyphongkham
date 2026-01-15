using MySql.Data.MySqlClient;
using System;
using System.Data;

namespace QLphongkham.Model
{
    public class ConnectToMySQL : IDisposable
    {
        private MySqlConnection Conn;

        // Constructor mặc định (dùng cấu hình cố định)
        public ConnectToMySQL()
        {
            string connString = "Server=localhost;Port=3306;Database=QLphongkham;Uid=root;Pwd=duongchidung34@;SslMode=None;";
            Conn = new MySqlConnection(connString);
        }

        // Constructor nhận connection string
        public ConnectToMySQL(string connString)
        {
            Conn = new MySqlConnection(connString);
        }

        // Constructor nhận 4 tham số cơ bản
        public ConnectToMySQL(string server, string database, string user, string password)
        {
            string connString = $"Server={server};Port=3306;Database={database};Uid={user};Pwd={password};";
            Conn = new MySqlConnection(connString);
        }

        // Property để truy cập trực tiếp connection
        public MySqlConnection Connection => Conn;

        // Method lấy connection
        public MySqlConnection GetConnection()
        {
            return Conn;
        }

        // Mở kết nối
        public bool OpenConn()
        {
            try
            {
                if (Conn.State == ConnectionState.Closed)
                    Conn.Open();
                return true;
            }
            catch (MySqlException ex)
            {
                Console.WriteLine("MySQL Error: " + ex.Message);
                return false;
            }
        }

        // Đóng kết nối
        public void CloseConn()
        {
            if (Conn.State == ConnectionState.Open)
                Conn.Close();
        }

        // Dispose để giải phóng tài nguyên
        public void Dispose()
        {
            if (Conn != null)
            {
                Conn.Dispose();
                Conn = null;
            }
        }
    }
}
