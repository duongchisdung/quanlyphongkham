using System;
using MySql.Data.MySqlClient;
using QLphongkham.Model;

namespace QLphongkham.Model
{
    internal class UserMod
    {
        private ConnectToMySQL con = new ConnectToMySQL("localhost", "QLphongkham", "root", "duongchidung34@");

        public string Authenticate(string username, string password)
        {
            string role = null;
            using (var cmd = new MySqlCommand())
            {
                cmd.Connection = con.Connection;
                cmd.CommandText = "SELECT Role FROM Users WHERE Username = @u AND Password = @p LIMIT 1";
                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@p", password);

                try
                {
                    con.OpenConn();
                    var result = cmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                        role = Convert.ToString(result);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Auth error: " + ex.Message);
                }
                finally
                {
                    con.CloseConn();
                }
            }
            return role; // null nếu sai user/pass
        }
    }
}
