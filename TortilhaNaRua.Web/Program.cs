using Microsoft.EntityFrameworkCore;
using TortilhaNaRua.Data.Data;
using TortilhaNaRua.Web.Hubs;
using TortilhaNaRua.Web.Services;
using Microsoft.AspNetCore.Identity;
using TortilhaNaRua.Core.Models;
using TortilhaNaRua.Core.Enums;

var builder = WebApplication.CreateBuilder(args);

// 1. Configuração do DbContext e SQLite
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<TortilhaNaRuaDbContext>(options =>
    options.UseSqlite(connectionString));

// 2. Configuração de Autenticação e Autorização
builder.Services.AddAuthentication("CookieAuth")
    .AddCookie("CookieAuth", options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.Cookie.Name = "TortilhaAuth";
        // Segurança adicional para cookie
        options.Cookie.SecurePolicy = Microsoft.AspNetCore.Http.CookieSecurePolicy.Always;
        options.Cookie.SameSite = Microsoft.AspNetCore.Http.SameSiteMode.Lax;
        options.Cookie.HttpOnly = true;
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminPolicy", policy => policy.RequireClaim("TipoUsuario", "Admin"));
});

// 3. Configuração de Session
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// 4. Adiciona MVC, Razor Pages, e SignalR
builder.Services.AddControllersWithViews();
builder.Services.AddSignalR();

// Register HttpContextAccessor and Carrinho service
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICarrinhoService, CarrinhoService>();
// Register password hasher
builder.Services.AddScoped<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();

var app = builder.Build();

// Ensure database is created/migrated and seed admin password hashed
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var db = services.GetRequiredService<TortilhaNaRuaDbContext>();
        db.Database.Migrate();

        var hasher = services.GetRequiredService<IPasswordHasher<Usuario>>();
        var admin = db.Usuarios.FirstOrDefault(u => u.Email == "admin@tortilha.com");
        if (admin == null)
        {
            var newAdmin = new Usuario
            {
                Nome = "Admin Food Truck",
                Email = "admin@tortilha.com",
                TipoUsuario = TipoUsuario.Admin
            };
            newAdmin.SenhaHash = hasher.HashPassword(newAdmin, "admin123");
            db.Usuarios.Add(newAdmin);
            db.SaveChanges();
        }
        else
        {
            // If seed used a plaintext password in the database (e.g. "admin123"), re-hash it.
            if (!string.IsNullOrEmpty(admin.SenhaHash) && admin.SenhaHash == "admin123")
            {
                admin.SenhaHash = hasher.HashPassword(admin, "admin123");
                db.Usuarios.Update(admin);
                db.SaveChanges();
            }
        }
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while migrating or seeding the database.");
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseSession();
app.UseRouting();

// Middleware de Autenticação e Autorização
app.UseAuthentication();
app.UseAuthorization();

// Mapeamento dos Hubs (SignalR)
app.MapHub<PedidosHub>("/pedidosHub");

// Mapeamento de Rotas
app.MapControllerRoute(
    name: "admin",
    pattern: "Admin/{controller=Dashboard}/{action=Index}/{id?}",
    defaults: new { area = "Admin" }
);

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
