using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLphongkham.Dto
{
    public class ThuocDto
    {
        public string MaThuoc { get; set; }
        public string TenThuoc { get; set; }
        public string DonVi { get; set; }
        public decimal DonGia { get; set; }
        public DateTime NSX { get; set; } // ✅ dùng DateTime
        public DateTime HSD { get; set; } // ✅ dùng DateTime
    }
}
