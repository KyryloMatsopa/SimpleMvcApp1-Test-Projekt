var builder = WebApplication.CreateBuilder(args);

// Додати службу контролерів
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Налаштувати маршрутизацію
app.UseRouting();

// Додати сторінки та маршрути для контролерів
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
