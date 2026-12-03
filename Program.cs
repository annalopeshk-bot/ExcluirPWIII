
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ProjetoCadastroMVC.Data;
using ProjetoCadastroMVC.Models;
using ProjetoCadastroMVC.Repository;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

var connectionString =
    builder.Configuration.GetConnectionString("Database");

builder.Services.AddDbContext<DatabaseContext>(options =>
    options.UseMySql(
        connectionString,
        ServerVersion.AutoDetect(connectionString))
);

builder.Services.AddScoped<IAnimalRepository, AnimalRepository>();

builder.Services.AddScoped<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();

builder.Services.AddAuthentication("Cookies")
    .AddCookie("Cookies", options =>
    {
        options.LoginPath = "/Usuario/Login";
        options.AccessDeniedPath = "/Usuario/Login";
    });

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider
        .GetRequiredService<DatabaseContext>();

    context.Database.ExecuteSqlRaw(@"
        CREATE TABLE IF NOT EXISTS Usuarios (
            Id INT NOT NULL AUTO_INCREMENT,
            Nome VARCHAR(255) NOT NULL,
            Email VARCHAR(255) NOT NULL,
            SenhaHash VARCHAR(255) NOT NULL,
            PRIMARY KEY (Id),
            UNIQUE (Email)
        );
    ");
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
