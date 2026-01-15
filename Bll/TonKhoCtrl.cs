using System;
using System.Data;
using QLphongkham.Model;
using QLphongkham.Dto;

namespace QLphongkham.Control
{
    class TonKhoCtrl
    {
        TonKhoMod tkMod = new TonKhoMod();

        // Lấy toàn bộ dữ liệu tồn kho
        public DataTable GetData()
        {
            return tkMod.GetData();
        }

        // Lấy số lượng tồn của một thuốc
        public int GetSoLuongTon(string maThuoc)
        {
            return tkMod.GetSoLuongTon(maThuoc);
        }

        // Cập nhật số lượng tồn (ví dụ nhập thêm thuốc)
        public bool UpdateSoLuong(string maThuoc, int soLuongMoi)
        {
            return tkMod.UpdateSoLuong(maThuoc, soLuongMoi);
        }

        // Trừ số lượng tồn khi kê toa
        public bool TruSoLuong(string maThuoc, int soLuongTru)
        {
            return tkMod.TruSoLuong(maThuoc, soLuongTru);
        }
    }
}
