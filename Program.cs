
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer;
using ProductRoleApp.Data;
using ProductRoleApp.Models;
using ProductRoleApp.Services;
#pragma warning restore format
var builder = WebApplication.CreateBuilder(args);


// === Database ===
builder.Services.AddDbContext<ApplicationDbContext>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));


// === Identity & Password Policy ===
builder.Services
.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequiredLength = 8; // min length
    options.Password.RequireDigit = true; // at least one digit
    options.Password.RequireUppercase = true; // uppercase
    options.Password.RequireLowercase = true; // lowercase
    options.Password.RequireNonAlphanumeric = true; // special character
    options.User.RequireUniqueEmail = true;
    options.SignIn.RequireConfirmedAccount = false; // simplify demo
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// Adding Services here
builder.Services.AddScoped<IPriceProtector, PriceProtector>();
// Cookie paths (login/access denied)
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Home/AccessDenied";
    options.SlidingExpiration = true;
});


// HTTPS enforcement and global antiforgery auto-validation (POST only)
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
    options.Filters.Add(new RequireHttpsAttribute());
});


// Data Protection (for encrypting sensitive values like product prices)
builder.Services.AddDataProtection();
builder.Services.AddScoped<IPriceProtector, PriceProtector>();


var app = builder.Build();


// === Pipeline ===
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


// Default route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");


// === Seed roles and an Admin user ===
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
    await EnsureSeedData(roleManager, userManager);
}


app.Run();


static async Task EnsureSeedData(RoleManager<IdentityRole> roleManager, UserManager<ApplicationUser> userManager)
{
    foreach (var role in new[] { RoleNames.Admin, RoleNames.Manager })
    {
        if (!await roleManager.RoleExistsAsync(role))
            await roleManager.CreateAsync(new IdentityRole(role));
    }


    // Seed a demo admin (matches sample input)
    var adminEmail = "admin@local.test";
    var adminUser = await userManager.FindByNameAsync("admin");
    if (adminUser == null)
    {
        adminUser = new ApplicationUser { UserName = "admin", Email = adminEmail, EmailConfirmed = true };
        var result = await userManager.CreateAsync(adminUser, "Admin@123");
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(adminUser, RoleNames.Admin);
        }
    }
}