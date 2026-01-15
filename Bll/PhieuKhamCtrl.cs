using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using QLphongkham.Model;
using QLphongkham.Dto;

namespace QLphongkham.Control
{
    class PhieuKhamCtrl
    {
        PhieuKhamMod pkMod = new PhieuKhamMod();
        public DataTable GetData()
        {
            return pkMod.GetData();
        }
        public bool AddData(PhieuKhamDto pkObj)
        {
            return pkMod.AddData(pkObj);
        }
        public bool UpdData(PhieuKhamDto pkObj)
        {
            return pkMod.UpdData(pkObj);
        }
        public bool DelData(string mapk)
        {
            return pkMod.DelData(mapk);
        }
    }
}
