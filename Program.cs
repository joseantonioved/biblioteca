using BibliotecaMVC.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();


// Obtener la cadena de conexión desde appsettings.json
var connectionString =
builder.Configuration.GetConnectionString("DefaultConnection");


// Registrar el DbContext
builder.Services.AddDbContext<BibliotecaContext>(options =>
    options.UseMySql(connectionString,
    ServerVersion.AutoDetect(connectionString)));



var app = builder.Build();


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();


// Ruta por defecto (puedes cambiar Home por Libro si quieres)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Libro}/{action=Index}/{id?}");

app.Run();