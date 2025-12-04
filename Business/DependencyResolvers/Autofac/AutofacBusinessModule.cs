using Autofac;
using Business.Abstract;
using Business.Concrete;
using Core.Utilities.Security.Jwt;
using DataAccess.Abstract;
using DataAccess.Concrete.EntityFramework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.DependencyResolvers.Autofac
{
    public class AutofacBusinessModule : Module
    {
        protected override void Load(ContainerBuilder builder)

        {
            // urun kısmı
            builder.RegisterType<UrunManager>().As<IUrunService>(); // Birisi ıurunservice gibi birsey isterse sen git urunmanager getir ver
            builder.RegisterType<EfUrunDal>().As<IUrunDal>();

            // perosneller kısmı
            builder.RegisterType<PersonellerManager>().As<IPersonellerService>();
            builder.RegisterType<EfPersonellerDal>().As<IPersonellerDal>();

            //user kısmı
            builder.RegisterType<UserManager>().As<IUserService>();
            builder.RegisterType<EfUserDal>().As<IUserDal>();

            builder.RegisterType<AuthManager>().As<IAuthService>();
            builder.RegisterType<JwtHelper>().As<ITokenHelper>();
        }
    }
}
