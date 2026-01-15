using System;

namespace QLphongkham.Dto
{
    public class TonKhoDto
    {
        public string MaThuoc { get; set; }       // Mã thuốc
        public string TenThuoc { get; set; }      // Tên thuốc
        public string DonVi { get; set; }         // Đơn vị (viên, lọ, hộp...)
        public decimal DonGia { get; set; }       // Đơn giá
        public int SoLuongTon { get; set; }       // Số lượng tồn kho
        
    }
}
