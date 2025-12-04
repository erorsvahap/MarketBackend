using Business.Abstract;
using Business.Contants;
using Core.Entities.Concrete;
using Core.Utilities.Results;
using Core.Utilities.Security.Hashing;
using Core.Utilities.Security.Jwt;
using Entities.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Concrete
{
    public class AuthManager : IAuthService
    {
        private IUserService _userService;
        private ITokenHelper _tokenHelper;

        public AuthManager(IUserService userService,ITokenHelper tokenHelper)
        {
            _userService = userService;
            _tokenHelper = tokenHelper;

        }
        public IDataResult<AccessToken> CreateAccessToken(User user)
        {
           var claims= _userService.GetClaims(user);
           var accessToken= _tokenHelper.CreateToken(user, claims);
            return new SuccessDataResult<AccessToken>(accessToken ,UserMessages.AccessTokenCreated);
        }

        public IDataResult<User> Login(UserForLoginDto userForLoginDto)
        {
          var userToCheck= _userService.GetByEmail(userForLoginDto.Email);
            if (userToCheck == null)
            {
                return new ErrorDataResult<User>(UserMessages.UserNotFound);
            }
            if (! HashingHelper.VerifyPasswordHash(userForLoginDto.Password,userToCheck.PasswordHash,userToCheck.PasswordSalt))
            {
                return new ErrorDataResult<User>(UserMessages.PasswordErros);
            }
            return new SuccessDataResult<User>(userToCheck,UserMessages.SuccessfulLogin);
        }

        public IDataResult<User> Register(IUserForRegisterDto userForRegisterDto, string password)
        {
            byte[] passwordHash, passwordSalt;
            HashingHelper.CreatePassword(password,out passwordHash , out passwordSalt);
            var user = new User()
            {
                Ad = userForRegisterDto.FirstName,
                Soyad = userForRegisterDto.LastName,
                Email = userForRegisterDto.Email,
                Durum = true,
                PasswordHash = passwordHash,
                PasswordSalt = passwordSalt

            };
            _userService.Add(user);
        
            return new SuccessDataResult<User>(UserMessages.UserRegistered);
        }

        public IResult UserExists(string email)
        {
            if (_userService.GetByEmail(email)!=null)
            {
                return new ErrorResult(UserMessages.UserAlredyExists);
            }
            return new SuccesResult(UserMessages.UserAvailable);
        }
    }
}
