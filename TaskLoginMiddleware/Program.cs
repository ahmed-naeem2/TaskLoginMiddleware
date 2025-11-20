using TaskLoginMiddleware.Middleware;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.UseAuthenticationMiddleware();

app.Run();
