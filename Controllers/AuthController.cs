using Microsoft.AspNetCore.Authentication.OAuth;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using StorageSysten.Models;
using StorageSysten.Models.Dtos;
using StorageSysten.Repository;
using System.Diagnostics;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using StorageSysten.Models.JWT;

namespace StorageSysten.Controllers
{
    [Route("/")]
    public class AuthController(IRepository repository) : Controller
    {
        [Route("signUp")]
        [HttpPost]
        public string signUp(User user)
        {
            repository.AddUser(user);
            var claims = new List<Claim> { new Claim(ClaimTypes.Name, user.Name + " " + user.Password) };

            var jwt = new JwtSecurityToken(
                    issuer: JWTOptions.ISSUER,
                    audience: JWTOptions.AUDIENCE,
                    claims: claims,
                    expires: DateTime.UtcNow.Add(TimeSpan.FromMinutes(2)),
                    signingCredentials: new SigningCredentials(JWTOptions.GetSymmetricSecurityKey(), SecurityAlgorithms.HmacSha256));

            return new JwtSecurityTokenHandler().WriteToken(jwt);
        }

        [Route("getById/{id:int}")]
        [HttpGet]
        public IActionResult GetById(int id)
        {
            var user = repository.GetUserById(id);
            if (user != null)
                return Ok(user);
            else
                return BadRequest("user doesn't exist");

        }

        [Route("signIn")]
        [HttpPut]
        public string signIn(UserCredsDto user)
        {
            var claims = new List<Claim> { new Claim(ClaimTypes.Name, user.name + " " + user.password) };

            var jwt = new JwtSecurityToken(
                    issuer: JWTOptions.ISSUER,
                    audience: JWTOptions.AUDIENCE,
                    claims: claims,
                    expires: DateTime.UtcNow.Add(TimeSpan.FromMinutes(2)),
                    signingCredentials: new SigningCredentials(JWTOptions.GetSymmetricSecurityKey(), SecurityAlgorithms.HmacSha256));

            return new JwtSecurityTokenHandler().WriteToken(jwt);
        }
    }
}
