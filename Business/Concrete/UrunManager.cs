using Business.Abstract;
using Business.Contants;
using Core.Utilities.Results;
using DataAccess.Abstract;
using Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Concrete
{
    public class UrunManager : IUrunService
    {
        private IUrunDal _urunDal;
        public UrunManager(IUrunDal urunDal)
        {
            _urunDal = urunDal;
        }
        public IResult Add(Urun urun)
        {
            _urunDal.Add(urun);
            return new SuccesResult(UrunMessages.UrunAdded);
        }
        public IResult Delete(Urun urun)
        {
            _urunDal.Delete(urun);
            return new SuccesResult(UrunMessages.UrunDeleted);
        }

        public IDataResult<Urun> GetById(int urunId)
        {
            return new SuccessDataResult<Urun>(_urunDal.Get(filter: p => p.UrunID == urunId));
        }

        public IDataResult<List<Urun>> GetList()
        {
           return new SuccessDataResult<List<Urun>>(_urunDal.GetList().ToList());
        }

        public IDataResult<List<Urun>>GetByKategori(int kategoriId)
        {
            return new SuccessDataResult<List<Urun>>(_urunDal.GetList(filter: p => p.KategoriID == kategoriId).ToList());
        }

        public IResult Update(Urun urun)
        {
            _urunDal.Update (urun);
            return new SuccesResult(UrunMessages.UrunUpdated);
        }
    }
}
