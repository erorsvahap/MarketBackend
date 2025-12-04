using Core.DataAccess;
using Core.Entities.Concrete;
using Core.EntityFramework;
using DataAccess.Abstract;
using DataAccess.Concrete.EntityFramework.Contexts;
using Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Concrete.EntityFramework
{
    public class EfUserDal : EfEntityRepositoryBase<User, MarketContext>, IUserDal
    {
        public List<OperationClaim> GetClaims(User user)  //Bu metod, bir kullanıcının sistemde hangi yetkilere (rollerine) sahip olduğunu bulup liste olarak geri verir.
        {
            using (var context = new MarketContext()) 
            {
                var result = from operationClaim in context.OperationClaim //OperationClaims tablosundaki tüm kayıtları al diyor.
                             join userOperationClaim in context.UserOperationClaim //OperationClaims tablosunu, UserOperationClaims tablosuyla birleştir  diyor.
                             on operationClaim.Id equals userOperationClaim.OperationClaimId //Yani: Rol ID’si eşit olan kayıtları birleştir diyor.
                             where userOperationClaim.UserId==user.Id //Yalnızca bu kullanıcıya (user.Id) ait rolleri getir demek.
                             select new OperationClaim {Id = operationClaim.Id,Ad=operationClaim.Ad}; //Kullanıcının sahip olduğu her rolün Id ve Name bilgisini içeren bir liste oluştur

                return result.ToList(); //liste haline çevir

            }
        }
    }
}
