namespace Account.MicroService.Domain.Models;

public class AuthUserModel : UserModel
{
    public string Token { get; set; }
}
