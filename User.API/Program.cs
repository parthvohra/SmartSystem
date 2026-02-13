using Microsoft.EntityFrameworkCore;
using UserAPI.Application.Interfaces;
using UserAPI.Application.Services;
using UserAPI.Infrastructure.Auth;
using UserAPI.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddOptions<JwtSettings>()
    .BindConfiguration("Jwt")
    .Validate(x => !string.IsNullOrWhiteSpace(x.SecretKey), "JWT SecretKey missing")
    .ValidateOnStart();

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<UserDbContext>(x =>
{
    x.UseSqlServer(builder.Configuration.GetConnectionString("DbConnectionString"));
});

builder.Services.AddAuthorization();

builder.Services.AddScoped<IUserService, UserService>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();
}

app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
