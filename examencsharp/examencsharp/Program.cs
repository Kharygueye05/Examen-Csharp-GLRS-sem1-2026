using examencsharp.Data;
using examencsharp.Services;
using Microsoft.EntityFrameworkCore;
using Npgsql.EntityFrameworkCore.PostgreSQL;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<examencsharp.Data.AppDbContext>(static options =>
    options.UseNpgsql("Host=ep-crimson-moon-a4zu2xk0-pooler.us-east-1.aws.neon.tech;" +
                     "Database=GestionInscription;" +
                     "User  name=neondb_owner;" +
                     "Password=npg_SF38CPYrwDmQ;" +
                     "SSL Mode=Require;"));

builder.Services.AddScoped<IInscriptionService, InscriptionService>();
builder.Services.AddScoped<IEtudiantService, EtudiantService>();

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

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Inscription}/{action=Index}/{id?}");

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

app.Run();