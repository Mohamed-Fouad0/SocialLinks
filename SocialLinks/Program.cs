using Microsoft.EntityFrameworkCore;
using SocialLinks.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Register Database Context
builder.Services.AddDbContext<SocialLinksContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// Register Session
builder.Services.AddSession();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

// Enable Session
app.UseSession();

app.UseAuthorization();

app.MapStaticAssets();

// ================= Profile Routes =================

// ================= Public Profile Routes =================

// ================= Public Routes =================

app.MapControllerRoute(
    name: "PublicPost",
    pattern: "u/{username}/{postId:int}",
    defaults: new
    {
        controller = "Public",
        action = "Post"
    });

app.MapControllerRoute(
    name: "PublicProfile",
    pattern: "u/{username}",
    defaults: new
    {
        controller = "Public",
        action = "User"
    });
// ================= Default Route =================

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();