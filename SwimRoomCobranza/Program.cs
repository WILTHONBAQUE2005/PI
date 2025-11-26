using Microsoft.EntityFrameworkCore;
using SwimRoomCobranza.Data;
using Pomelo.EntityFrameworkCore.MySql.Infrastructure;


var builder = WebApplication.CreateBuilder(args);

// MVC con vistas
builder.Services.AddControllersWithViews();

// DbContext apuntando a MariaDB (OLTP)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// Versión aproximada de MariaDB de XAMPP (no tiene que ser exacto el patch)
var serverVersion = new MariaDbServerVersion(new Version(10, 4, 0));

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, serverVersion)
);



var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

// Ruta por defecto: dashboard de cobranza
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
