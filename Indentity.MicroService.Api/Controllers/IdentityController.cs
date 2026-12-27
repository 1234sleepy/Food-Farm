using Indentity.MicroService.Api.Models;
using Indentity.MicroService.Api.Services;
using MediatR;
using Microsoft.AspNetCore.DataProtection.KeyManagement;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using JwtRegisteredClaimNames = Microsoft.IdentityModel.JsonWebTokens.JwtRegisteredClaimNames;

namespace Indentity.MicroService.Api.Controllers;

[ApiController, Route("api/identity"),]
public class IdentityController(IConfiguration configuration, SigningKeyProvider keyProvider) : ControllerBase
{
    private readonly IConfiguration _configuration = configuration;
    private readonly SigningKeyProvider _keyProvider = keyProvider;

    [HttpPost("issue")]
    public async Task<ActionResult> ResolveIssue(UserModel model)
    {
         var claims = new List<Claim>
           {
               new Claim(ClaimTypes.NameIdentifier, model.Id.ToString()),
               new Claim(ClaimTypes.Name, model.Username),
               new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
           };
        //claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

        var lifeTime = TimeSpan.FromMinutes(_configuration.GetValue("Jwt:LifeTimeMinutes", 60));

        var token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor()
        {
            Issuer = _configuration["Jwt:Issuer"],
            Audience = _configuration["Jwt:Audience"],
            Expires = DateTime.UtcNow.Add(lifeTime),
            SigningCredentials = _keyProvider.SigningCredentials,
            Subject = new ClaimsIdentity(claims)
        });

        return Ok(new { Token = token });

    //_tokenService.GetToken(Guid.Parse(res.Id), res.Username, res.Roles.ToList())
    }
}

    //public string GetToken(Guid id, string userName, List<string> roles)
    //{
    //    var claims = new List<Claim>
    //    {
    //        new Claim(ClaimTypes.NameIdentifier, id.ToString()),
    //        new Claim(ClaimTypes.Name, userName)
    //    };
    //    claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

    //    var cred = new SigningCredentials(key, SecurityAlgorithms.HmacSha512Signature);
    //    var descriptor = new SecurityTokenDescriptor
    //    {
    //        Subject = new ClaimsIdentity(claims),
    //        Expires = DateTime.Now.AddDays(int.Parse(_configuration["Auth:TokenExpirationDays"]!)),
    //        SigningCredentials = cred
    //    };

    //    var tokenHandler = new JwtSecurityTokenHandler();
    //    var token = tokenHandler.CreateJwtSecurityToken(descriptor);
    //    return tokenHandler.WriteToken(token);
    //}