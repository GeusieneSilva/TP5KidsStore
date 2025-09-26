using Microsoft.EntityFrameworkCore;
using TP5KidsStore.Data;
using TP5KidsStore.Services;

var builder = WebApplication.CreateBuilder(args);

// ===== Configuração de Serviços =====

// Banco de dados
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Razor Pages
builder.Services.AddRazorPages();

// Serviços de negócio
builder.Services.AddScoped<UsuarioService>();
builder.Services.AddScoped<CarrinhoService>();

// HTTP Context e sessão
builder.Services.AddHttpContextAccessor();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

// ===== Inicializa banco de dados =====
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<AppDbContext>();
    DbInitializer.Initialize(context);
}

// ===== Configuração do pipeline =====
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Habilita sessão antes de endpoints
app.UseSession();

app.UseAuthorization();

app.MapRazorPages();

app.Run();
