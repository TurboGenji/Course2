using lab8.Filters;
using lab8.Services;
using DAL_Celebrity_MSSQL;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.Extensions.Options;

internal partial class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        builder.Configuration.AddJsonFile("Celebrities.config.json");
        builder.Services.Configure<CelebritiesConfig>(builder.Configuration.GetSection("Celebrities"));
        builder.Services.AddScoped<IRepository, Repository>((IServiceProvider p) =>
        {
            CelebritiesConfig config = p.GetRequiredService<IOptions<CelebritiesConfig>>().Value;
            return new Repository(config.connectionString);
        });
        builder.Services.AddScoped<InfoAsyncActionFilter>();
        builder.Services.AddScoped<CountrySelectionService>();
        builder.Services.AddControllersWithViews();

        var app = builder.Build();

        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Home/Error");
            app.UseHsts();
        }

        app.UseHttpsRedirection();
        app.UseStaticFiles();
        app.UseRouting();

        app.UseExceptionHandler("/Error");
        app.MapGet("/Error", (HttpContext ctx) =>
        {
            Exception? ex = ctx.Features.Get<IExceptionHandlerFeature>()?.Error;
            IResult rc = Results.Problem(detail: "Panic", instance: app.Environment.EnvironmentName, title: "ASPA004", statusCode: 500);
        });


        app.MapControllerRoute(
            name: "celebrity",
            pattern: "celebrity/0",
            defaults: new { controller = "Celebrities", action = "NewHumanForm" });
        app.MapControllerRoute(
            name: "celebrity",
            pattern: "celebrity/{id:int:min(1)}",
            defaults: new { controller = "Celebrities", action = "Human" });
        app.MapControllerRoute(
            name: "default",
            pattern: "{controller=Celebrities}/{action=Index}/{id?}");
        app.MapControllerRoute(
            name: "home",
            pattern: "/Home",
            defaults: new { controller = "Celebrities", action = "Index" });

        app.Run();
    }
    public class CelebritiesConfig
    {
        public string connectionString { get; set; }
        public string photoFolder { get; set; }
    }
}