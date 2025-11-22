var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.UseStaticFiles();   // to serve wwwroot files
app.MapGet("/", () => Results.Redirect("/index.html"));
app.MapGet("/api/hello", () => new { message = "Hello from the API!" });

app.Run();