using Indentity.MicroService.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<SigningKeyProvider>();

builder.Services.AddControllers();

builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();
