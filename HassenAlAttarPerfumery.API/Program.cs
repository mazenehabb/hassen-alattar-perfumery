using HassenAlAttarPerfumery.Repository.Data;
using HassenAlAttarPerfumery.Repository.Interfaces;
using HassenAlAttarPerfumery.Repository.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using HassenAlAttarPerfumery.Core.Entities;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// تسجيل DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// تسجيل Identity
builder.Services.AddIdentity<User, Role>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

// تسجيل Unit of Work و Repositories
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
// الـ Generic Repository مش محتاج نسجله لأنه بيتعمل dynamically جوه UnitOfWork

builder.Services.AddControllers();
builder.Services.AddAutoMapper(typeof(Program));

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();