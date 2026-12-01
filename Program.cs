using EasyHousing.Auth.Data;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);// creates application's skeleton

// Add services to the container.
builder.Services.AddControllersWithViews();//this registers MVC services like controller view and razor views

builder.Services.AddDbContext<ApplicationDbContext>(options =>  //This is Dependency Injection registration.
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();//Now ASP.NET Core creates the real application.

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    
    app.UseHsts();//Http strict transport security
}

app.UseHttpsRedirection(); //It redirects from http://localhost:xxxx to https://localhost:xxxx
app.UseRouting();// Figures out:Which controller?Which action?should handle the request. Without it ASP.NET wouldn't know where to send requests.

app.UseAuthorization();

app.MapStaticAssets();//serves css,javascript, images without it wwwroor.css.auth would not load on the browser

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}") //This maps URL to controllers. Account/Login --> AccountController-->Login();
    .WithStaticAssets();


app.Run();//Application starts

//DbContext is the bridge between your C# code and SQL Server database.