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
    class ThuocCtrl
    {
        ThuocMod thMod = new ThuocMod();

        public DataTable GetData()
        {
            return thMod.GetData();
        }

        public bool AddData(ThuocDto thObj)
        {
            return thMod.AddData(thObj);
        }

        public bool UpdData(ThuocDto thObj)
        {
            return thMod.UpdData(thObj);
        }

        public bool DelData(string mathuoc)
        {
            return thMod.DelData(mathuoc);
        }
    }
}
