using System;
using System.Data;
using MySql.Data.MySqlClient;               // Thay SqlClient bằng MySqlClient
using QLphongkham.Dto;
using QLphongkham.Model;                    // Để dùng ConnectToMySQL

namespace QLphongkham.Model
{
    public class ToaThuocMod
    {
        private ConnectToMySQL con = new ConnectToMySQL("localhost", "QLphongkham", "root", "duongchidung34@"); // Thay "" bằng mật khẩu nếu có
        private MySqlCommand cmd = new MySqlCommand();

        // Lấy tất cả toa thuốc
        public DataTable GetData()
        {
            DataTable dt = new DataTable();
            cmd.CommandText = "SELECT * FROM ToaThuoc";
            cmd.Connection = con.Connection;

            try
            {
                con.OpenConn();
                MySqlDataAdapter sda = new MySqlDataAdapter(cmd);
                sda.Fill(dt);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Lỗi GetData ToaThuoc: " + ex.Message);
            }
            finally
            {
                con.CloseConn();
            }
            return dt;
        }

        // Thêm toa thuốc mới
        public bool AddData(ToaThuocDto ttObj)
        {
            cmd.CommandText = @"
                INSERT INTO ToaThuoc 
                (MaToa, MaPK, BacSiKeToa, NgayKeToa) 
                VALUES 
                (@MaToa, @MaPK, @BacSiKeToa, @NgayKeToa)";

            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@MaToa", ttObj.MaToa);
            cmd.Parameters.AddWithValue("@MaPK", ttObj.MaPK);
            cmd.Parameters.AddWithValue("@BacSiKeToa", ttObj.BacSiKeToa);
            cmd.Parameters.AddWithValue("@NgayKeToa", ttObj.NgayKeToa.ToString("yyyy-MM-dd")); // DateTime hoặc string YYYY-MM-DD

            cmd.Connection = con.Connection;

            try
            {
                con.OpenConn();
                cmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Lỗi AddData ToaThuoc: " + ex.Message);
                return false;
            }
            finally
            {
                con.CloseConn();
            }
        }

        // Xóa toa thuốc theo MaToa
        public bool DelData(string matoa)
        {
            cmd.CommandText = "DELETE FROM ToaThuoc WHERE MaToa = @MaToa";
            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@MaToa", matoa);

            cmd.Connection = con.Connection;

            try
            {
                con.OpenConn();
                cmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Lỗi DelData ToaThuoc: " + ex.Message);
                return false;
            }
            finally
            {
                con.CloseConn();
            }
        }
    }
}