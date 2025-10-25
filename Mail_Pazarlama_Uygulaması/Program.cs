using Microsoft.EntityFrameworkCore;
using Mail_Pazarlama_Uygulaması.Data;
using Mail_Pazarlama_Uygulaması.Models;
using Mail_Pazarlama_Uygulaması.Services;
using Mail_Pazarlama_Uygulaması.Repositories;
using Mail_Pazarlama_Uygulaması.Middleware;

var builder = WebApplication.CreateBuilder(args);

// ===== DATABASE =====
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        new MySqlServerVersion(new Version(8, 0, 36))
    ));

// ===== REPOSITORIES =====
builder.Services.AddScoped(typeof(IBaseRepository<>), typeof(BaseRepository<>));
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ISubscriberRepository, SubscriberRepository>();
builder.Services.AddScoped<ITemplateRepository, TemplateRepository>(); 
builder.Services.AddScoped<IMailSendingRepository, MailSendingRepository>(); 
builder.Services.AddScoped<IMailSettingsRepository, MailSettingsRepository>();

// ===== SERVICES =====
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<EmailService>();
builder.Services.AddScoped<SubscriberService>();
builder.Services.AddScoped<TemplateService>(); 
builder.Services.AddScoped<MailSendingService>(); 
builder.Services.AddScoped<StatisticsService>();
builder.Services.AddScoped<MailSettingsService>(); 

// ===== SESSION YAPISI =====
builder.Services.AddDistributedMemoryCache(); 
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(2);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.Name = "MailPazarlama.Session";
    options.Cookie.SecurePolicy = CookieSecurePolicy.None;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.Path = "/";
    options.Cookie.MaxAge = TimeSpan.FromHours(2);
});

// ===== MVC =====
builder.Services.AddControllersWithViews();

// ===== LOGGING =====
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();
builder.Logging.SetMinimumLevel(LogLevel.Information);

var app = builder.Build();

// ===== MIDDLEWARE PIPELINE =====
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseStaticFiles();
app.UseRouting();
app.UseSession();

// İKİ AYRI AUTH SİSTEMİ
app.UseMiddleware<SessionCheckMiddleware>();    // Kullanıcı paneli
app.UseMiddleware<AdminAuthMiddleware>();       // Admin paneli

app.UseAuthentication();
app.UseAuthorization();

// ===== ROUTING =====
app.MapGet("/", context =>
{
    context.Response.Redirect("/Home/Index");
    return Task.CompletedTask;
});

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
