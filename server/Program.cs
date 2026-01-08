using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Serilog;
using server.Data;
using server.Data.Seeds;
using server.Helpers;
using server.Repositories.Interfaces.V1;
using server.Repositories.V1;
using server.Services.V1;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddScoped<IAdminRepository, AdminRepository>();
builder.Services.AddScoped<AdminService>();

// config dbcontext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// add API behavior config
builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        // custom validation error response
        options.InvalidModelStateResponseFactory = context =>
        {
            var errors = context.ModelState
                .Where(x => x.Value.Errors.Count > 0)
                .ToDictionary(
                    kvp => StringHelpers.ToCamelCase(kvp.Key),
                    kvp => kvp.Value.Errors.Select(e => e.ErrorMessage).ToArray()
                );

            var response = new
            {
                success = false,
                statusCode = 400,
                data = new
                {
                    message = "Validation failed",
                    error = errors,
                }
            };

            return new BadRequestObjectResult(response);
        };
    });

// add FluentValidation
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<Program>();

// configure Serilog 
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("Logs/log-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

// build app
var app = builder.Build();

// check db connection
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();

    try
    {
        if (db.Database.CanConnect())
        {
            Console.WriteLine(Messages.DbConnectionSuccess);

            // seed initial admin
            AdminSeed.Seed(db, config);
        }
        else
        {
            Console.WriteLine(Messages.DbConnectionFail);
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine(string.Format(Messages.DbConnectionError, ex.Message));
    }
}

// configure middleware
app.UseHttpsRedirection();

// map controllers
app.MapControllers();

app.Run();