using ConsumoProyectoFinal_Pro_Cat_Usu.Service;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddHttpContextAccessor();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddHttpClient<CategoriaService>(client =>
{
    client.BaseAddress = new Uri("https://localhost:7126/");
});
builder.Services.AddHttpClient<ProductoService>(client =>
{
    client.BaseAddress = new Uri("https://localhost:7126/");
});
builder.Services.AddHttpClient<ClienteService>(client =>
{
    client.BaseAddress = new Uri("https://localhost:7126/");
});
builder.Services.AddHttpClient<VentaService>(client =>
{
    client.BaseAddress = new Uri("https://localhost:7126/");
});
builder.Services.AddHttpClient<UsuarioService>(client =>
{
    client.BaseAddress = new Uri("https://localhost:7126/");
});
builder.Services.AddHttpClient<DetalleVentaService>(client =>
{
    client.BaseAddress = new Uri("https://localhost:7126/");
});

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

app.UseSession();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Tienda}/{action=Index}/{id?}");

app.Run();
