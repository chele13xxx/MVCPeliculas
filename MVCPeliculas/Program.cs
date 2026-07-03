var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

// Ruta específica para acciones que reciben 'nombre' e 'id' como parámetros de ruta.
// Debe registrarse antes de la ruta por defecto para que tenga prioridad.
// Ruta específica para acciones que reciben 'nombre', 'apellido' y 'numVeces' como parámetros de ruta.
// Debe registrarse antes de la ruta por defecto para que tenga prioridad.
app.MapControllerRoute(
    name: "saludar",
    pattern: "{controller}/{action}/{nombre}/{apellido}/{numVeces}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
