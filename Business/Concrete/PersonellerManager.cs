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
    internal class PersonellerManager : IPersonellerService
       
    {
        private IPersonellerDal _personellerDal;
        public PersonellerManager(IPersonellerDal personellerDal)
        {
            _personellerDal= personellerDal;
        }
        public IResult Add(Personeller personeller)
        {
             _personellerDal.Add(personeller);
            return new SuccesResult(PersonellerMessages.PersonellerAdded);

        }

        public IResult Delete(Personeller personeller)
        {
            _personellerDal.Delete(personeller);
            return new SuccesResult(PersonellerMessages.PersonellerDeleted);
        }

        public IDataResult<Personeller> GetById(int personellerId)
        {
            return new SuccessDataResult<Personeller>(_personellerDal.Get(filter: p => p.PersonelID == personellerId));
        }

        public IDataResult<List<Personeller>> GetBySehir(int sehirId)
        {
            return new SuccessDataResult<List<Personeller>>(_personellerDal.GetList(filter: p => p.SehirID == sehirId).ToList());
        }

        public IDataResult<List<Personeller>> GetList()
        {
            return new SuccessDataResult<List<Personeller>>(_personellerDal.GetList().ToList());
        }

        public IResult Update(Personeller personeller)
        {
            throw new NotImplementedException(PersonellerMessages.PersonellerUpdated);
        }
    }
}
