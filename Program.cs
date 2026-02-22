using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
//builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
//    .AddCookie(option =>
//    {
//        //option.LoginPath = "/Acceso/Index";
//        option.ExpireTimeSpan = TimeSpan.FromMinutes(5);
//        option.AccessDeniedPath = "/home/privacy";
//    });

builder.Services.AddDbContext<GestionInventario.Datos.ApplicationDbContext>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseRouting();

app.UseAuthentication();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
     //pattern: "{controller=Home}/{action=Index}/{id?}")
     pattern: "{controller=Acceso}/{action=Login}/{id?}");
    //.WithStaticAssets();


app.Run();
