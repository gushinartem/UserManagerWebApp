



using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;
using UserManager.Data.DbConnection;
using UserManager.Data.Models;
using UserManager.Enums;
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

// check if the request is going from the blocked user 
app.Use(async (context, next) =>
{

    if (context.User.Identity?.IsAuthenticated == true)
    {
        var userManager = context.RequestServices.GetRequiredService<UserManager<AppUser>>();
        var user = await userManager.GetUserAsync(context.User);

        // checking if he's deleted or blocked
        if (user is null || user.IsBlocked)
        {
            await context.RequestServices
                .GetRequiredService<SignInManager<AppUser>>().SignOutAsync();


            // store the status message in tempdata by factory
            var tempData = context.RequestServices
                .GetRequiredService<ITempDataDictionaryFactory>().GetTempData(context);
            tempData["Status"] = (int)(user is null
                ? StatusMessageEnum.AccountDeleted
                : StatusMessageEnum.AccountBlocked);
            tempData.Save();

            // redirect to login page and short-circuit the middleware
            context.Response.Redirect("/");
            return;
        }
    }

    await next();
});

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
