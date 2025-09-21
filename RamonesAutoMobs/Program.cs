using RamonesAutoMobs.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;



var builder = WebApplication.CreateBuilder(args);


// Connection strings: replace with your real connection strings in appsettings.json
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=greed_island.db";
var identityConnection = builder.Configuration.GetConnectionString("IdentityConnection") ?? "Data Source=identity.db";


// Greed DB (cards)
builder.Services.AddDbContext<GreedDbContext>(options =>
options.UseSqlite(connectionString));


// Identity DB
builder.Services.AddDbContext<ApplicationDbContext>(options =>
options.UseSqlite(identityConnection));


builder.Services.AddDefaultIdentity<IdentityUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>();


builder.Services.AddControllersWithViews();


var app = builder.Build();


if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}


app.UseHttpsRedirection();
app.UseStaticFiles();


app.UseRouting();


app.UseAuthentication();
app.UseAuthorization();


app.MapControllerRoute(
name: "default",
pattern: "{controller=Home}/{action=Index}/{id?}");


app.MapRazorPages(); // Identity UI endpoints


app.Run();