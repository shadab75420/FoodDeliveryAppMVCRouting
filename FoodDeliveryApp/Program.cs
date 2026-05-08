var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

var app = builder.Build();

app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();


// DEFAULT ROUTING

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");



// CUSTOM ROUTING
app.MapControllerRoute(
    name: "foodOrder",
    pattern: "order-food",
    defaults: new
    {
        controller = "Restaurant",
        action = "Menu"
    });

app.Run();