using System.Data;
using QLphongkham.Model;
using QLphongkham.Dto;

namespace QLphongkham.Control
{
    public class BacSiCtrl
    {
        BacSiMod mod = new BacSiMod();

        public DataTable GetData() => mod.GetData();
        public bool AddData(BacSiDto bs) => mod.AddData(bs);
        public bool UpdData(BacSiDto bs) => mod.UpdData(bs);
        public bool DelData(string maBS) => mod.DelData(maBS);
    }
}
