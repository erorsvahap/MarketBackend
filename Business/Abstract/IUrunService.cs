using Core.Utilities.Results;
using Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Abstract
{
    public interface IUrunService  
    {
        IDataResult<Urun> GetById(int urunId);
        IDataResult<List<Urun>> GetList();
        IDataResult<List<Urun>> GetByKategori(int kategoriId);
        IResult Add(Urun urun);
        IResult Delete(Urun urun);
        IResult Update(Urun urun);
    }
}
