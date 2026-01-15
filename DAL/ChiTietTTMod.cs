using System;
using System.Data;
using MySql.Data.MySqlClient;               // Thay SqlClient bằng MySqlClient
using QLphongkham.Dto;
using QLphongkham.Model;                    // Để dùng ConnectToMySQL

namespace QLphongkham.Model
{
    public class ChiTietTTMod
    {
        private ConnectToMySQL con = new ConnectToMySQL("localhost", "QLphongkham", "root", "duongchidung34@"); // Thay "" bằng mật khẩu nếu có
        private MySqlCommand cmd = new MySqlCommand();

        // Lấy tất cả chi tiết toa thuốc (kèm tên thuốc)
        public DataTable GetData()
        {
            DataTable dt = new DataTable();
            cmd.CommandText = @"
                SELECT 
                    ctt.MaToa, 
                    t.TenThuoc AS TenThuoc, 
                    ctt.SoLuong, 
                    ctt.CachDung 
                FROM ChiTietToaThuoc ctt
                INNER JOIN Thuoc t ON ctt.MaThuoc = t.MaThuoc";

            cmd.Connection = con.Connection; // Dùng property Connection đã có trong ConnectToMySQL

            try
            {
                con.OpenConn();
                MySqlDataAdapter sda = new MySqlDataAdapter(cmd);
                sda.Fill(dt);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Lỗi GetData ChiTietTT: " + ex.Message);
            }
            finally
            {
                con.CloseConn();
            }
            return dt;
        }

        // Lấy chi tiết toa thuốc theo điều kiện (ví dụ WHERE MaToa = 'xxx')
        public DataTable LayData(string dk)
        {
            DataTable dt = new DataTable();
            cmd.CommandText = @"
                SELECT ctt.*, t.*
                FROM ChiTietToaThuoc ctt
                INNER JOIN Thuoc t ON ctt.MaThuoc = t.MaThuoc" + dk;

            cmd.Connection = con.Connection;

            try
            {
                con.OpenConn();
                MySqlDataAdapter sda = new MySqlDataAdapter(cmd);
                sda.Fill(dt);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Lỗi LayData ChiTietTT: " + ex.Message);
            }
            finally
            {
                con.CloseConn();
            }
            return dt;
        }

        // Thêm chi tiết toa thuốc mới
        public bool AddData(ChiTietToaThuocDto ctObj)
        {
            cmd.CommandText = @"
                INSERT INTO ChiTietToaThuoc 
                (MaToa, MaThuoc, SoLuong, CachDung) 
                VALUES 
                (@MaToa, @MaThuoc, @SoLuong, @CachDung)";

            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@MaToa", ctObj.MaToa);
            cmd.Parameters.AddWithValue("@MaThuoc", ctObj.MaThuoc);
            cmd.Parameters.AddWithValue("@SoLuong", ctObj.SoLuong);
            cmd.Parameters.AddWithValue("@CachDung", ctObj.CachDung);

            cmd.Connection = con.Connection;

            try
            {
                con.OpenConn();
                cmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Lỗi AddData ChiTietTT: " + ex.Message);
                return false;
            }
            finally
            {
                con.CloseConn();
            }
        }

        // Xóa chi tiết toa thuốc theo MaToa (xóa toàn bộ thuốc trong toa)
        public bool DelData(string ma)
        {
            cmd.CommandText = "DELETE FROM ChiTietToaThuoc WHERE MaToa = @MaToa";
            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@MaToa", ma);

            cmd.Connection = con.Connection;

            try
            {
                con.OpenConn();
                cmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Lỗi DelData ChiTietTT: " + ex.Message);
                return false;
            }
            finally
            {
                con.CloseConn();
            }
        }
    }
}