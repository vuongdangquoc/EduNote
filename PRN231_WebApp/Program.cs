
using Hangfire;
using Hangfire.MemoryStorage;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using PRN231_WebApp.Hangfire;
using PRN231_WebApp.Helpers;

var builder = WebApplication.CreateBuilder(args);


builder.Configuration.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);

// Razor + Auth + HTTP
builder.Services.AddHttpContextAccessor();



builder.Services.AddControllers();
builder.Services.AddHttpClient();
builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = GoogleDefaults.AuthenticationScheme;
})
.AddCookie()
.AddGoogle(GoogleDefaults.AuthenticationScheme, options =>
{
    options.ClientId = builder.Configuration["Authentication:Google:ClientId"];
    options.ClientSecret = builder.Configuration["Authentication:Google:ClientSecret"];
    options.Events.OnRemoteFailure = context =>
    {
        Console.WriteLine($"Google OAuth failed: {context.Failure?.Message}");
        context.Response.Redirect("/Login?ErrorMessage=" + Uri.EscapeDataString("Đăng nhập Google thất bại: " + context.Failure?.Message));
        context.HandleResponse();
        return Task.CompletedTask;
    };
});

builder.Services.AddRazorPages();
builder.Services.AddSession();
builder.Services.AddHttpContextAccessor();
builder.Services.AddTransient<RefreshTokenHandler>();
// 🔧 Cookie config giúp tránh lỗi state
builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.SameSite = SameSiteMode.None;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
});

builder.Services.AddHangfire(config =>
    config.UseMemoryStorage()); // không cần SQL Server

builder.Services.AddHangfireServer();
builder.Services.AddScoped<ResetLimit>();
// Đọc URL API từ cấu hình
var apiBase = builder.Configuration["Api:BaseUrl"];

// Đăng ký HttpClient có tên "ApiClient"
builder.Services.AddHttpClient("ApiClient", client =>
{
    client.BaseAddress = new Uri(apiBase!);
    client.Timeout = TimeSpan.FromSeconds(30); // tuỳ chọn
}).AddHttpMessageHandler<RefreshTokenHandler>(); ;


var app = builder.Build();

// Đảm bảo HTTPS
app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthentication(); // Quan trọng, phải trước UseAuthorization
app.UseAuthorization();

//app.UseHangfireDashboard();

app.Lifetime.ApplicationStarted.Register(() =>
{
    using var scope = app.Services.CreateScope();
    var jobManager = scope.ServiceProvider.GetRequiredService<IRecurringJobManager>();

    jobManager.AddOrUpdate<ResetLimit>(
        "monthly-ResetLimit-job",
        x => x.ExecuteAsync(),
        "0 0 1 * *"
    );
});


app.MapRazorPages();
app.MapControllers(); // 👈 thêm dòng này
app.Run();
