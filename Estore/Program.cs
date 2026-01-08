using Estore.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<EstoreDbContext>(options =>
{
    options.UseSqlServer("Server=.;Database=Estore;Trusted_Connection=True;TrustServerCertificate=True;");
});
var app = builder.Build();

app.MapGet("/", () => "Hello World!");
app.UseStaticFiles();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}");
app.Run();
