
using CrudProject.Business.Interrfaces;
using CrudProject.Business.Services;
using CrudProject.Data.Connections;
using CrudProject.Data.Interfaces;
using CrudProject.Data.Repositories;
using Microsoft.AspNetCore.Mvc.Routing;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();
Console.WriteLine(
    builder.Environment.ContentRootPath
);

Console.WriteLine(
    builder.Configuration["ConnectionStrings:DefaultConnection"]
);

// Get Connection String from appsettings.json
var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string not found.");

// Dependency Injection
builder.Services.AddSingleton(
    new DbConnectionFactory(connectionString));

builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();

builder.Services.AddScoped<IEmployeeService, EmployeeService>();

var app = builder.Build();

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
