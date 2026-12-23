



using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using UserManager.Data.DbConnection;
using UserManager.Data.Models;
using UserManager.Services;

var builder = WebApplication.CreateBuilder(args);

// make all routes lowercase
builder.Services.Configure<RouteOptions>(options =>
{
    options.LowercaseUrls = true;
});


// change convension since we don't have Index page , Login page is used as Index
builder.Services.AddRazorPages(options =>
{
    options.Conventions.AddPageRoute("/Login", "");
});







builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Default")));

// settings the requirements about our AppUser identity
builder.Services.AddIdentity<AppUser, IdentityRole>(options =>
{
    // turning off all restrictions 
    options.Password.RequiredLength = 1;
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;


    // code based check of unique emails
    options.User.RequireUniqueEmail = true;

    // empty string turns off any checks on permited characters
    options.User.AllowedUserNameCharacters = "";

}).AddEntityFrameworkStores<AppDbContext>().AddDefaultTokenProviders();


// to redirect all not authorize requests
// MUST be after AddIdentity because can be overwritten
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/";


    // override the url on redirect to login
    // since we have only one page return url is not needed
    options.Events.OnRedirectToLogin = context =>
    {
        context.Response.Redirect("/");
        return Task.CompletedTask;
    };
});

builder.Services.AddScoped<UserService>();


var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStatusCodePagesWithRedirects("/");

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
