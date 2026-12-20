using Microsoft.IdentityModel.Tokens;
using System.Security.Cryptography;

namespace Indentity.MicroService.Api.Services;

public class SigningKeyProvider
{
    public SigningCredentials SigningCredentials { get; }
    public RsaSecurityKey PrivateKey { get; }
    public JsonWebKey JsonWebKey { get; }
    public SigningKeyProvider(IConfiguration configuration, IHostEnvironment hostEnv)
    {
        var path = Path.Combine(hostEnv.ContentRootPath, configuration["Jwt:KeyPath"] ?? "keys/signingKey.pem");

        var rsa = RSA.Create();

        if(File.Exists(path))
        {
            rsa.ImportFromPem(File.ReadAllText(path));
        }
        else
        {
            rsa.KeySize = 2048;
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllText(path, rsa.ExportRSAPrivateKeyPem());
        }

        var publicKey = new RsaSecurityKey(rsa.ExportParameters(false));
        var kid = Base64UrlEncoder.Encode(publicKey.ComputeJwkThumbprint());

        PrivateKey = new RsaSecurityKey(rsa)
        {
            KeyId = kid,
        };

        SigningCredentials = new SigningCredentials(PrivateKey, SecurityAlgorithms.RsaSha256);

        publicKey.KeyId = kid;
        
        JsonWebKey = JsonWebKeyConverter.ConvertFromRSASecurityKey(publicKey);
        JsonWebKey.Alg = SecurityAlgorithms.RsaSha256;
    }
}
