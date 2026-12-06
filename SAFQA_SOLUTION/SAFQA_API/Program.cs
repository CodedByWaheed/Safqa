using Microsoft.AspNetCore.Connections;
using Microsoft.AspNetCore.Identity;
using SAFQA_BL.Interface;
using SAFQA_BL.Service;
using SAFQA_DL.Data;
using SAFQA_DL.Interfaces;
using SAFQA_DL.Models;
using SAFQA_DL.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<DbUnitOfWork>();
builder.Services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<DbUnitOfWork>());
builder.Services.AddScoped<IDbTransactionContext>(sp => sp.GetRequiredService<DbUnitOfWork>());
builder.Services.AddScoped<IDbConnectionFactory>(sp =>
{
    IConfiguration Configuraion = sp.GetRequiredService<IConfiguration>();
    string connectionString = Configuraion.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("RecallDb connection string is not configured.");
    return new DbConnectionFactory(connectionString);
});

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUserService, UserService>();

builder.Services.AddScoped<IPasswordHasher<UserModel>,PasswordHasher<UserModel>>();

var app = builder.Build();

// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
