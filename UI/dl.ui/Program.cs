using dl.ui.Services.Implementation;
using dl.ui.Services.Interface;

var builder = WebApplication.CreateBuilder(args);

var backendApiUrl = builder.Configuration["ApiSettings:BaseUrl"] ?? throw new InvalidOperationException("BackendApiUrl not configured in appsettings.");

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddHttpClient<IApiService, ApiService>(client =>
{
    client.BaseAddress = new Uri(backendApiUrl);
    client.Timeout = TimeSpan.FromMinutes(60);
});

builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddSingleton<IApiService, ApiService>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
