using Indentity.MicroService.Api.Services;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace Indentity.MicroService.Api.Controllers;

[ApiController, Route(".well-known")]
public class WellKnownContorller(SigningKeyProvider keyProvider) : ControllerBase
{
    private readonly SigningKeyProvider _keyProvider = keyProvider;

    [HttpGet("openid-configuration")]
    public async Task<OkObjectResult> OpenId([FromServices]IConfiguration configuration)
    {
        var baseUrl = $"{HttpContext.Request.Scheme}://{HttpContext.Request.Host}";

        return Ok(new
        {
            jwks_uri = $"{baseUrl}/.well-known/jwks.json",
            token_endpoint = $"{baseUrl}/api/identity/issue",
            issuer = configuration["Jwt:Issuer"],
            id_token_signing_alg_values_supported = new[] { SecurityAlgorithms.RsaSha256 }
        });
    }

    [HttpGet("jwks.json")]
    public async Task<OkObjectResult> JwksJson()
    {
        return Ok(new {
            keys = new[] {_keyProvider.JsonWebKey}
        });
    }
}
