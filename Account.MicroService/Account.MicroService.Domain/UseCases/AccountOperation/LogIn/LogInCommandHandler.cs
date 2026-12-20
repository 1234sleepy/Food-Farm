using Account.MicroService.Domain.Models;
using MediatR;
using System.Net.Http.Json;

namespace Account.MicroService.Domain.UseCases.AccountOperation.LogIn;

public class LogInCommandHandler(ILogInStorage logInStorage) : IRequestHandler<LogInCommand, string>
{
    private readonly ILogInStorage _logInStorage = logInStorage;

    public async Task<string> Handle(LogInCommand request, CancellationToken cancellationToken)
    {
        await _logInStorage.LogIn(request, cancellationToken);

        var user = await _logInStorage.GetUserByUsername(request.username, cancellationToken);

        HttpClient httpClient = new HttpClient();
        var response = await httpClient.PostAsJsonAsync("http://localhost:5273/api/identity/issue", user, cancellationToken);

        response.EnsureSuccessStatusCode();
        var token = await response.Content.ReadFromJsonAsync<AuthResponse>();


        return token.Token;
    }
}

record AuthResponse(string Token);
