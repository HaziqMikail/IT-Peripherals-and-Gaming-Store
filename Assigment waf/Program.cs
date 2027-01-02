var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews(); // Register MVC controllers and views
builder.Services.AddDistributedMemoryCache(); // Required for session storage
builder.Services.AddSession(); // Enable session state (cart and login)

// Point |DataDirectory| in appsettings.json to the App_Data folder
AppDomain.CurrentDomain.SetData(
    "DataDirectory",
    Path.Combine(builder.Environment.ContentRootPath, "App_Data")
);

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles(); // Serve CSS and images from wwwroot
app.UseRouting();
app.UseSession(); // Enable session before mapping routes

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
