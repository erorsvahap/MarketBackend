using Core.Utilities.Results;
using Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Abstract
{
    public interface IPersonellerService
    {
        IDataResult<Personeller> GetById(int personellerId);
        IDataResult<List<Personeller>> GetList();
        IDataResult<List<Personeller>> GetBySehir(int sehirId);
        IResult Add(Personeller personeller);
        IResult Delete(Personeller personeller);
        IResult Update(Personeller personeller);
    }
}
