using Core.Entities.Concrete;
using Core.Extensions;
using Core.Utilities.Security.Encyption;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Core.Utilities.Security.Jwt
{
    public class JwtHelper : ITokenHelper
    {
        public IConfiguration Configuration { get; }
        private TokenOptions _tokenOptions;
        private DateTime _accessTokenExpiration;

        public JwtHelper(IConfiguration configuration)
        {
            Configuration = configuration;
            _tokenOptions = Configuration.GetSection("TokenOptions").Get<TokenOptions>();

        }
        public AccessToken CreateToken(User user, List<OperationClaim> operationClaim)
        {
            var securityKey = SecurityKeyHelper.CreateSecurityKey(_tokenOptions.SecurityKey);
            var signingCredentials = SigningCredentialsHelper.CreateSigningCredentials(securityKey);
            _accessTokenExpiration = DateTime.Now.AddMinutes(_tokenOptions.AccessTokenExpiration);
            var jwt = CreateSecurityToken(_tokenOptions, user, signingCredentials, operationClaim);
            var jwtSecurityTokenHandler = new JwtSecurityTokenHandler(); // buna bak
            var token = jwtSecurityTokenHandler.WriteToken(jwt);

            return new AccessToken
            {
                Token = token,
                Expiration = _accessTokenExpiration,
            };

        }

        public JwtSecurityToken CreateSecurityToken(TokenOptions tokenOptions, User user, SigningCredentials signingCredentials, List<OperationClaim> operationClaims)
        {
            var jwt = new JwtSecurityToken(

                issuer: tokenOptions.Issuer,
                audience: tokenOptions.Audience,
                expires: _accessTokenExpiration,
                signingCredentials: signingCredentials,
                claims: SetClaims(user,operationClaims),
                notBefore: DateTime.Now
                );
            return jwt;
        }
        public static IEnumerable<Claim> SetClaims(User user, List<OperationClaim> operationClaims)
        {
            var claim = new List<Claim>();
            claim.AddEmail(user.Email);
            claim.AddName($"{user.Ad} {user.Soyad}");
            claim.AddNameIdentifier(user.Id.ToString());
            claim.AddRoles(operationClaims.Select(c => c.Ad).ToArray());
            return claim;
        }
    }
}
