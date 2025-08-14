using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Nest;
using NETCore.MailKit.Extensions;
using NETCore.MailKit.Infrastructure.Internal;
using Quran;
using Quran.Context;
using Quran.Filter;
using Quran.Implementation.Repository;
using Quran.Implementation.Services;
using Quran.Interfaces.Repository;
using Quran.Interfaces.Services;
using Quran.Middleware;
using Quran.Models.Entities;
using System.Text.Json;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);
//HttpClient httpClient = new HttpClient();
//ChaptersService chaptersRepository = new ChaptersService(httpClient);
//await chaptersRepository.GetVersesByChapter(2);
builder.Services.AddDistributedMemoryCache(); // Needed for session
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddControllersWithViews();
builder.Services.AddMemoryCache();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IChaptersService, ChaptersService>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IBookmarkedVersesRepository, BookmarkedVersesRepository>();
builder.Services.AddScoped<IBookmarkService, BookmarkService>();
builder.Services.AddHttpClient();
builder.Services.AddScoped<IHistoryRepository, HistoryRepository>();
builder.Services.AddScoped<IReadingPlanRepository, ReadingPlanRepository>();
builder.Services.AddScoped<IDailyReadingPlanRepository, DailyReadingPlanRepository>();
builder.Services.AddScoped<IReadingPlanService, ReadingPlanService>();
builder.Services.AddScoped<IInstructorRepository, InstructorRepository>();
builder.Services.AddScoped<ISubscriptionRepository, SubscriptionRepository>();
builder.Services.AddScoped<IInstructorService, InstructorService>();
builder.Services.AddScoped<ISubscriptionService, SubscriptionService>();
builder.Services.AddScoped<IAdminRepository, AdminRepository>();
builder.Services.AddScoped<IAdminService, AdminService>();
builder.Services.AddScoped<IClassRepository, ClassRepository>();
builder.Services.AddScoped<IClassService, ClassService>();
builder.Services.AddScoped<IChatRepository, ChatRepository>();
builder.Services.AddScoped<IChatService, ChatService>();
builder.Services.AddHostedService<ReminderService>();
builder.Services.Configure<JsonSerializerOptions>(options =>
{
    options.PropertyNameCaseInsensitive = true;
    options.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
    options.AllowTrailingCommas = true;
    options.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
});
var mailSettings = builder.Configuration.GetSection("MailSettings").Get<MailSettings>();
builder.Services.AddMailKit(config =>
{
    config.UseMailKit(
        builder.Configuration.GetSection("MailSettings").Get<MailKitOptions>()
            ?? throw new InvalidOperationException("MailSettings section is missing or invalid in appsettings.json."));
});
builder.Services.AddMailKit(config =>
{
    config.UseMailKit(new MailKitOptions
    {
        Server = mailSettings.Server,
        Port = mailSettings.Port,
        SenderName = mailSettings.SenderName,
        SenderEmail = mailSettings.SenderEmail,
        Account = mailSettings.Account,
        Password = mailSettings.Password,
        Security = mailSettings.Security
    });
});
builder.Services.Configure<ElasticSearchSettings>(builder.Configuration.GetSection("ElasticSearchSettings"));
builder.Services.Configure<PayStackSettings>(builder.Configuration.GetSection("PayStack"));
builder.Services.Configure<OpenAI>(builder.Configuration.GetSection("OpenAI"));


builder.Services.AddSingleton<IElasticClient>(sp =>
{
    var settings = sp.GetRequiredService<IOptions<ElasticSearchSettings>>().Value;
    var connectionSettings = new ConnectionSettings(new Uri(settings.Uri))
    .BasicAuthentication(settings.Username, settings.Password)
    .ServerCertificateValidationCallback((sender, certificate, chain, sslPolicyErrors) => true)
        .DefaultIndex(settings.IndexName);

    return new ElasticClient(connectionSettings);
});

var connection = builder.Configuration.GetConnectionString("Default");
builder.Services.AddDbContext<MyContext>(options =>
    options.UseMySql(connection, ServerVersion.AutoDetect(connection)));

builder.Services.AddIdentity<MyUser, IdentityRole>(options =>
{
    options.Password.RequiredLength = 6;
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
})
.AddEntityFrameworkStores<MyContext>()
.AddDefaultTokenProviders();
builder.Services.AddHttpContextAccessor();
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add<ExecutionTime>();
});

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/User/Login";
    });
var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

    string[] roles = { "Admin", "Instructor", "User" };

    foreach (var role in roles)
    {
        var roleExists = await roleManager.RoleExistsAsync(role);
        if (!roleExists)
        {
            await roleManager.CreateAsync(new IdentityRole(role));
        }
    }
}

app.UseMiddleware<LogRequestMiddleware>();
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
else
{
    app.UseDeveloperExceptionPage(); 
}
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();


