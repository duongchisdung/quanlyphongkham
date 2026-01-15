using System;
using System.Data;
using MySql.Data.MySqlClient;
using QLphongkham.Model;   // để dùng ConnectToMySQL
using QLphongkham.Dto;     // nếu bạn có Dto cho Thuoc/TonKho

namespace QLphongkham.Model
{
    public class TonKhoMod
    {
        private ConnectToMySQL con = new ConnectToMySQL("localhost", "QLphongkham", "root", "duongchidung34@");
        private MySqlCommand cmd = new MySqlCommand();

        // Lấy toàn bộ danh sách tồn kho thuốc
        public DataTable GetData()
        {
            DataTable dt = new DataTable();
            cmd.CommandText = "SELECT MaThuoc, TenThuoc, DonVi, DonGia, SoLuongTon FROM Thuoc";

            cmd.Connection = con.Connection;

            try
            {
                con.OpenConn();
                MySqlDataAdapter sda = new MySqlDataAdapter(cmd);
                sda.Fill(dt);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Lỗi GetData TonKho: " + ex.Message);
            }
            finally
            {
                con.CloseConn();
            }
            return dt;
        }

        // Cập nhật số lượng tồn kho (ví dụ khi nhập thêm thuốc)
        public bool UpdateSoLuong(string maThuoc, int soLuongMoi)
        {
            cmd.CommandText = "UPDATE Thuoc SET SoLuongTon = @sl WHERE MaThuoc = @ma";
            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@sl", soLuongMoi);
            cmd.Parameters.AddWithValue("@ma", maThuoc);

            cmd.Connection = con.Connection;

            try
            {
                con.OpenConn();
                cmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Lỗi UpdateSoLuong TonKho: " + ex.Message);
                return false;
            }
            finally
            {
                con.CloseConn();
            }
        }

        // Trừ số lượng tồn kho khi kê toa
        public bool TruSoLuong(string maThuoc, int soLuongTru)
        {
            cmd.CommandText = "UPDATE Thuoc SET SoLuongTon = SoLuongTon - @sl WHERE MaThuoc = @ma";
            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@sl", soLuongTru);
            cmd.Parameters.AddWithValue("@ma", maThuoc);
           

            cmd.Connection = con.Connection;

            try
            {
                con.OpenConn();
                cmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Lỗi TruSoLuong TonKho: " + ex.Message);
                return false;
            }
            finally
            {
                con.CloseConn();
            }
        }

        // Lấy số lượng tồn kho hiện tại của một thuốc
        public int GetSoLuongTon(string maThuoc)
        {
            int ton = 0;
            cmd.CommandText = "SELECT SoLuongTon FROM Thuoc WHERE MaThuoc = @ma";
            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@ma", maThuoc);

            cmd.Connection = con.Connection;

            try
            {
                con.OpenConn();
                object result = cmd.ExecuteScalar();
                if (result != null)
                {
                    ton = Convert.ToInt32(result);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Lỗi GetSoLuongTon TonKho: " + ex.Message);
            }
            finally
            {
                con.CloseConn();
            }
            return ton;
        }
    }
}
