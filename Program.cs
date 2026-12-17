using GymManagementSystemGroup03;
using GymManagementSystemGroup03.Repositories.Classes;
using GymManagementSystemGroup03.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddScoped<IPlanRepository, PlanRepository>();
//builder.Services.AddScoped<IPlanRepository, FakeRepos>();

builder.Services.AddDbContext<GymDbContext>(
    options =>
    {
        options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
    }
);

// Singleton  -> one instance for the whole application
// Scoped     -> one instance per request (DbContext, repositories)
// Transient  -> a new instance every time it is requested
// A singleton must never depend on a scoped service.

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
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
