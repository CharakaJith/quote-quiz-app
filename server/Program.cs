using Microsoft.EntityFrameworkCore;
using server.Data;
using server.Data.Seeds;
using server.Helpers;

var builder = WebApplication.CreateBuilder(args);

// config dbcontext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// add services
builder.Services.AddControllers();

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
