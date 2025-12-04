using Business.Abstract;
using Business.Contants;
using Core.Utilities.Results;
using Entities.Dtos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthsController : ControllerBase
    {
        private IAuthService _authService;
        public AuthsController(IAuthService authService)
        {
            _authService = authService;
        }
        [HttpPost("login")]
        public ActionResult Login(UserForLoginDto userForLoginDto)
        {
            var userToLogin = _authService.Login(userForLoginDto);
            if (!userToLogin.Success)
            {
                return BadRequest(userToLogin.Message);
            }
            var result = _authService.CreateAccessToken(userToLogin.Data);
            if (result.Success)
            {
                return Ok(result.Data);
            }
            return BadRequest(result.Message);

        }
        [HttpPost("register")]
        public ActionResult Register(IUserForRegisterDto userForRegisterDto)
        {
            var userExists = _authService.UserExists(userForRegisterDto.Email);
            if (!userExists.Success)
            {
                return BadRequest(userExists.Message);

            }
            var registerResult = _authService.Register(userForRegisterDto, userForRegisterDto.Password);
            // var result = _authService.CreateAccessToken(registerResult.Data);
            if (registerResult.Success)
            {
                return Ok(registerResult.Message);
            }
            return BadRequest(registerResult.Data);
        }
        //[HttpPost("checkemail")] // bu çalışmadı bir türlü dbug bile koysam görmüyor
        //public ActionResult CheckEmail([FromQuery] string email)
        //{
        //    var result = _authService.UserExists(email);

        //    if (result.Success)
        //    {
        //        return Ok("Bu kullanıcı zaten mevcut");
        //    }

        //    return Ok("Kullanıcı mevcut değil");
        //}


    }
}
