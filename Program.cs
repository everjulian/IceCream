var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// Necesario para el carrito de sesión
builder.Services.AddSession();
builder.Services.AddDistributedMemoryCache();

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();
app.UseSession();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Heladeria}/{action=Index}/{id?}");

app.Run();