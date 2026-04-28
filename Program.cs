using PropertyManagementAPI.Interfaces;
using PropertyManagementAPI.Repositories;
using PropertyManagementAPI.Services;
using PropertyManagementAPI.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Controllers
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Dependency Injection
builder.Services.AddScoped<IPropertyRepository, PropertyRepository>();
builder.Services.AddScoped<IPropertyService, PropertyService>();

// (ADD THESE when you create them)
//builder.Services.AddScoped<ITenantRepository, TenantRepository>();
//builder.Services.AddScoped<ITenantService, TenantService>();

//builder.Services.AddScoped<IOwnerRepository, OwnerRepository>();
//builder.Services.AddScoped<IOwnerService, OwnerService>();

var app = builder.Build();

// Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Middleware
app.UseHttpsRedirection();

app.UseAuthorization(); // add this (safe even if no auth yet)

app.MapControllers();

app.Run();