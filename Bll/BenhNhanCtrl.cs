using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using QLphongkham.Model;
using QLphongkham.Dto; // Ensure this using directive is present

namespace QLphongkham.Control
{
    class BenhNhanCtrl
    {
        BenhNhanMod bnMod = new BenhNhanMod();

        public DataTable GetData()
        {
            return bnMod.GetData();
        }

        public bool AddData(BenhNhanDto bnObj)
        {
            return bnMod.AddData(bnObj);
        }

        public bool UpdData(BenhNhanDto bnObj)
        {
            return bnMod.UpdData(bnObj);
        }

        public bool DelData(string mabn)
        {
            return bnMod.DelData(mabn);
        }
    }
}