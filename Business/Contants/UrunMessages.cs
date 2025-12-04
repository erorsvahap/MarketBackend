using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Contants
{
    public static class UrunMessages  // statşic yaptık ki her seferinde new yapmayalım bellekte kalsın herkes kullansın
    {
        public static string UrunAdded = "Ürün başarıyla eklendi";
        public static string UrunUpdated = "Ürün başarıyla güncellendi";
        public static string UrunDeleted = "Ürün başarıyla silindi";
    }
}
