using Account.MicroService.API.Controlers;
using Account.MicroService.API.Extensions;
using Account.MicroService.DomainDependencyInjection;
using Account.MicroService.Storage;
using Account.MicroService.StorageDependencyInjection;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(new WebApplicationOptions { WebRootPath = "Images" });

builder.Services.AddControllers();
builder.Services.AddDomain();

builder.Services.AddStorage(builder.Configuration.GetConnectionString("Postgres")!);

builder.Services
    .AddGrpcReflection()
    .AddGrpc();

builder.Services.AddCors(c =>
{
    c.AddPolicy("AllowOrigin", options => options
        .WithOrigins("http://localhost:4200")
        .AllowCredentials()
        .AllowAnyHeader()
        .AllowAnyMethod());
});

builder.Services.AddSwaggerGen();

//builder.Services.AddOpenApi();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opt =>
    {
        opt.Authority = builder.Configuration["Jwt:Authority"];
        opt.Audience = builder.Configuration["Jwt:Audience"];
        opt.RequireHttpsMetadata = false;
        opt.MapInboundClaims = false;
    });
builder.Services.AddAuthorization();


var app = builder.Build();

app.UseCors("AllowOrigin");
app.UseSwagger();
app.UseSwaggerUI();

//app.MapOpenApi();
app.UseErrorMiddleware();
app.UseMonitoringMiddleWare();
app.UseStaticFiles();

app.Use(async (context, next) =>
{

    //if (context.Request.Cookies.TryGetValue("access_token", out var token))
    //{
    //    context.Request.Headers.Append("Authorization", token != null ? $"Bearer {token}" : string.Empty);
    //}
    await next();
});


app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.MapGrpcReflectionService();
app.MapGrpcService<AccountEngineGrpcService>();

using (var scope = app.Services.CreateScope())
{
    //scope.ServiceProvider.GetRequiredService<DataContext>().Database.Migrate();
    //var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();

    //if (!await scope.ServiceProvider.GetRequiredService<DataContext>().Users.AnyAsync(x => x.UserName == config["AdminCredentials:UserName"]))
    //{
    //    var createAccountCommand = new CreateAccountCommand(
    //        config["AdminCredentials:UserName"]!,
    //        config["AdminCredentials:Password"]!,
    //        config["AdminCredentials:Email"]!,
    //        Roles.Admin
    //    );

    //    var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
    //    await mediator.Send(createAccountCommand);
    //}

}


app.Run();
namespace API
{
    public partial class Program { }
}
