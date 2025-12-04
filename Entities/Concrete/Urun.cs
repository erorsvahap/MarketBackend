using Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Concrete
{
    public class Urun :IEntity
    {
        public int UrunID { get; set; }
        public string UrunAdi { get; set; }
        public int MarkaID { get; set; }
        public int SehirID { get; set; }
        public int KategoriID { get; set; }
        public decimal BirimFiyat { get; set; }
        public int StokMiktari { get; set; }



    }
}
