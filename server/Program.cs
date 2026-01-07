var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

// configure middleware
app.UseHttpsRedirection();

app.Run();
