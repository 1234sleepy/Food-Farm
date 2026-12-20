using Indentity.MicroService.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<SigningKeyProvider>();

builder.Services.AddControllers();

var app = builder.Build();

app.MapControllers();

app.Run();
