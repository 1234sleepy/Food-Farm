using Account.MicroService.Domain.Models;
using MediatR;
using System.Net.Http.Json;

namespace Account.MicroService.Domain.UseCases.AccountOperation.LogIn;

public class LogInCommandHandler(ILogInStorage logInStorage) : IRequestHandler<LogInCommand, AuthUserModel>
{
    private readonly ILogInStorage _logInStorage = logInStorage;

    public async Task<AuthUserModel> Handle(LogInCommand request, CancellationToken cancellationToken)
    {
        await _logInStorage.LogIn(request, cancellationToken);

        var user = await _logInStorage.GetUserByUsername(request.username, cancellationToken);

        HttpClient httpClient = new HttpClient();
        var response = await httpClient.PostAsJsonAsync("http://localhost:5273/api/identity/issue", user, cancellationToken);

        response.EnsureSuccessStatusCode();
        var token = await response.Content.ReadFromJsonAsync<AuthResponse>();

        var model = new AuthUserModel()
        {
            Id = user.Id,
            Username = user.Username,
            Token = token?.Token ?? string.Empty,
            Roles = user.Roles,
            Email = user.Email,
        };

        return model;
    }
}

record AuthResponse(string Token);
