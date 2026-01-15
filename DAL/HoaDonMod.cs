using System;
using System.Data;
using MySql.Data.MySqlClient;               // Thay SqlClient bằng MySqlClient
using QLphongkham.Dto;
using QLphongkham.Model;                    // Để dùng ConnectToMySQL

namespace QLphongkham.Model
{
    public class HoaDonMod
    {
        private ConnectToMySQL con = new ConnectToMySQL("localhost", "QLphongkham", "root", "duongchidung34@"); // Thay "" bằng mật khẩu nếu có
        private MySqlCommand cmd = new MySqlCommand();

        // Lấy tất cả hóa đơn thuốc
        public DataTable GetData()
        {
            DataTable dt = new DataTable();
            cmd.CommandText = "SELECT * FROM HoaDonThuoc";
            cmd.Connection = con.Connection;

            try
            {
                con.OpenConn();
                MySqlDataAdapter sda = new MySqlDataAdapter(cmd);
                sda.Fill(dt);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Lỗi GetData HoaDon: " + ex.Message);
            }
            finally
            {
                con.CloseConn();
            }
            return dt;
        }

        // Thêm hóa đơn mới
        public bool AddData(HoaDonThuocDto hdObj)
        {
            cmd.CommandText = @"
                INSERT INTO HoaDonThuoc 
                (MaHD, MaToa, NgayBan, TienThuoc) 
                VALUES 
                (@MaHD, @MaToa, @NgayBan, @TienThuoc)";

            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@MaHD", hdObj.MaHD);
            cmd.Parameters.AddWithValue("@MaToa", hdObj.MaToa);
            cmd.Parameters.AddWithValue("@NgayBan", hdObj.NgayBan); // DateTime hoặc string 'YYYY-MM-DD'
            cmd.Parameters.AddWithValue("@TienThuoc", hdObj.TienThuoc);

            cmd.Connection = con.Connection;

            try
            {
                con.OpenConn();
                cmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Lỗi AddData HoaDon: " + ex.Message);
                return false;
            }
            finally
            {
                con.CloseConn();
            }
        }

        // Xóa hóa đơn theo MaHD
        public bool DelData(string mahd)
        {
            cmd.CommandText = "DELETE FROM HoaDonThuoc WHERE MaHD = @MaHD";
            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@MaHD", mahd);

            cmd.Connection = con.Connection;

            try
            {
                con.OpenConn();
                cmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Lỗi DelData HoaDon: " + ex.Message);
                return false;
            }
            finally
            {
                con.CloseConn();
            }
        }

        // Lấy danh sách toa thuốc theo điều kiện (giữ lại hàm cũ nếu form dùng)
        public DataTable GetData(string dieukien)
        {
            DataTable dt = new DataTable();
            cmd.CommandText = "SELECT * FROM ToaThuoc " + dieukien;
            cmd.Connection = con.Connection;

            try
            {
                con.OpenConn();
                MySqlDataAdapter sda = new MySqlDataAdapter(cmd);
                sda.Fill(dt);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Lỗi GetData ToaThuoc với điều kiện: " + ex.Message);
            }
            finally
            {
                con.CloseConn();
            }
            return dt;
        }

        // === GỢI Ý THÊM: Nếu bạn muốn lấy chi tiết hóa đơn (tên thuốc, số lượng, thành tiền) ===
        // Hàm này thay thế cho LayData cũ (dùng bảng sai)
        public DataTable LayChiTietHoaDon(string maHD)
        {
            DataTable dt = new DataTable();
            cmd.CommandText = @"
                SELECT 
                    hd.MaHD,
                    t.TenThuoc AS TenThuoc,
                    ctt.SoLuong,
                    t.DonGia AS DonGia,
                    (ctt.SoLuong * t.DonGia) AS ThanhTien
                FROM HoaDonThuoc hd
                INNER JOIN ToaThuoc tt ON hd.MaToa = tt.MaToa
                INNER JOIN ChiTietToaThuoc ctt ON tt.MaToa = ctt.MaToa
                INNER JOIN Thuoc t ON ctt.MaThuoc = t.MaThuoc
                WHERE hd.MaHD = @MaHD";

            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@MaHD", maHD);
            cmd.Connection = con.Connection;

            try
            {
                con.OpenConn();
                MySqlDataAdapter sda = new MySqlDataAdapter(cmd);
                sda.Fill(dt);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Lỗi LayChiTietHoaDon: " + ex.Message);
            }
            finally
            {
                con.CloseConn();
            }
            return dt;
        }
    }
}