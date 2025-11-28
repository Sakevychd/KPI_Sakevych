
using WebApplication1.Data;
using WebApplication1.Repositories;

var builder = WebApplication.CreateBuilder(args);

// MVC + Views
builder.Services.AddControllersWithViews();

// Наш простий "репозиторій" в пам’яті
builder.Services.AddSingleton<IAirlineRepository, InMemoryAirlineRepository>();
builder.Services.AddSingleton<IManufacturerRepository, InMemoryManufacturerRepository>();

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

// Маршрути для MVC
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Planes}/{action=Index}/{id?}");

app.Run();
