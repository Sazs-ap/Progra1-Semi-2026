using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using ProyectoFinalSistemaDeRegistroMaferrerWeb.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews(options =>
{
    options.ModelBindingMessageProvider.SetValueMustNotBeNullAccessor(_ => "Este campo es obligatorio.");
    options.ModelBindingMessageProvider.SetMissingBindRequiredValueAccessor(name => $"El campo {name} es obligatorio.");
    options.ModelBindingMessageProvider.SetAttemptedValueIsInvalidAccessor((val, name) => $"El valor '{val}' no es válido para {name}.");
    options.ModelBindingMessageProvider.SetValueIsInvalidAccessor(val => $"El valor '{val}' no es válido.");
    options.ModelBindingMessageProvider.SetValueMustBeANumberAccessor(name => $"El campo {name} debe ser un número válido.");
});
builder.Services.AddDbContext<MaferrerDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("MaferrerDb")));

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/Login";
    });

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<MaferrerDbContext>();
    db.Database.EnsureCreated();
    ProyectoFinalSistemaDeRegistroMaferrerWeb.Data.DbInitializer.Inicializar(db);
}

// Configure the HTTP request pipeline.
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


