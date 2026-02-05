using Askmethat.Aspnet.JsonLocalizer.Extensions;
using Askmethat.Aspnet.JsonLocalizer.JsonOptions;
using Microsoft.AspNetCore.Builder.Extensions;
using Microsoft.AspNetCore.Localization;
using PravaLite.Infrastructure;
using PravaLite.Infrastructure.Repository;

namespace PravaLite;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddControllersWithViews()
            .AddRazorRuntimeCompilation()
            .AddDataAnnotationsLocalization()
            .AddViewLocalization();
        builder.Services.AddRazorPages()
            .AddDataAnnotationsLocalization()
            .AddViewLocalization();
        builder.Services.AddHttpContextAccessor();
        builder.Services.AddMemoryCache();
        builder.Services.Configure<DatabaseOptions>(builder.Configuration.GetSection("SqlDatabaseOptions"));
        builder.Services.Configure<AppOptions>(builder.Configuration.GetSection("AppOptions"));
        builder.Services.AddTransient<CommonRepository>();
        builder.Services.AddTransient<UserRepository>();
        builder.Services.AddTransient<MojePravaRepository>();
        builder.Services.AddTransient<VyhledavaniRepository>();
        builder.Services.AddTransient<DelegaceRepository>();
        builder.Services.AddTransient<ZrusitRepository>();
        builder.Services.AddTransient<SchvaleniRepository>();
        builder.Services.AddTransient<ZadatRepository>();
        builder.Services.AddTransient<CovidRepository>();
        builder.Services.AddTransient<DatabaseRepository>();
        builder.Services.AddTransient<VpnRepository>();
        builder.Services.AddTransient<LoggedUser>();

        var jsonLocalizationOptions = builder.Configuration.GetSection(nameof(JsonLocalizationOptions)).Get<JsonLocalizationOptions>();
        var defaultRequestCulture = new RequestCulture(jsonLocalizationOptions!.DefaultCulture, jsonLocalizationOptions.DefaultUICulture);
        var supportedCultures = jsonLocalizationOptions.SupportedCultureInfos.ToList();

        builder.Services.AddJsonLocalization(options =>
        {
            options.ResourcesPath = jsonLocalizationOptions.ResourcesPath;
            options.UseBaseName = jsonLocalizationOptions.UseBaseName;
            options.CacheDuration = jsonLocalizationOptions.CacheDuration;
            options.SupportedCultureInfos = jsonLocalizationOptions.SupportedCultureInfos;
            options.FileEncoding = jsonLocalizationOptions.FileEncoding;
            options.IsAbsolutePath = jsonLocalizationOptions.IsAbsolutePath;
            options.DefaultCulture = defaultRequestCulture.Culture;
            options.DefaultUICulture = defaultRequestCulture.UICulture;
        });

        builder.Services.Configure<RequestLocalizationOptions>(options =>
        {
            options.DefaultRequestCulture = defaultRequestCulture;
            options.SupportedCultures = supportedCultures;
            options.SupportedUICultures = supportedCultures;
        });

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Error");
            // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
            app.UseHsts();
        }

        app.UseHttpsRedirection();
        app.UseStaticFiles();

        app.UseRouting();

        app.UseAuthorization();

        app.MapRazorPages();

        app.UseEndpoints(endpoints =>
        {
            endpoints.MapRazorPages();
            endpoints.MapControllers();
        });

        app.UseRequestLocalization(new RequestLocalizationOptions
        {
            DefaultRequestCulture = defaultRequestCulture,
            SupportedCultures = supportedCultures,
            SupportedUICultures = supportedCultures
        });

        app.Run();
    }
}