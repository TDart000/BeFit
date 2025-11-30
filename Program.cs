using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using BeFitApp.Data;
using BeFitApp.Models;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddDefaultIdentity<ApplicationUser>(options => options.SignIn.RequireConfirmedAccount = false)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.AddControllersWithViews();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    // Wymuœ usuniêcie i ponowne utworzenie bazy
    db.Database.EnsureDeleted();
    db.Database.EnsureCreated();

    // Seeding typów æwiczeñ
    if (!db.ExerciseTypes.Any())
    {
        db.ExerciseTypes.AddRange(
            new ExerciseType { Name = "Wyciskanie na ³awce" },
            new ExerciseType { Name = "Przysiad" },
            new ExerciseType { Name = "Martwy ci¹g" },
            new ExerciseType { Name = "Podci¹ganie" },
            new ExerciseType { Name = "Wios³owanie" },
            new ExerciseType { Name = "Wyciskanie sztangi z g³owy" }
        );
        db.SaveChanges();
    }
}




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

app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();
/*
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    if (!roleManager.RoleExistsAsync("Admin").Result)
        roleManager.CreateAsync(new IdentityRole("Admin")).Wait();
}
*/
app.Run();
