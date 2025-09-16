using JwtAuthWebApi.AppDatabases;
using JwtAuthWebApi.Entities;
using JwtAuthWebApi.Services.Account.Interfaces;
using JwtAuthWebApi.Services.Account.Repos;
using JwtAuthWebApi.Services.JwtTokenService;
using JwtAuthWebApi.Services.JwtTokenService.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddOpenApi();

builder.Services.AddDbContext<SqlServerDbConnection>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("SqlServerDbConnection"));
});

builder.Services.AddIdentity<AppUser, IdentityRole>()
    .AddEntityFrameworkStores<SqlServerDbConnection>()
    .AddDefaultTokenProviders()
    .AddRoles<IdentityRole>();
builder.Services.AddScoped<IAccountService, AccountService>();
builder.Services.AddScoped<ITokenService, TokenService>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
