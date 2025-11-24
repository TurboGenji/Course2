using Microsoft.Extensions.FileProviders;

internal class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        var app = builder.Build();
        var options = new DefaultFilesOptions();
        options.DefaultFileNames.Clear();
        options.DefaultFileNames.Add("Neumann.html");
        options.RequestPath = "/files";
        app.UseDefaultFiles(options);
        app.UseStaticFiles("/files");
        app.MapGet("/", () => "Hello World!");
        app.UseStaticFiles(new StaticFileOptions
        {
            RequestPath = "/Pictures",
            FileProvider = new PhysicalFileProvider(Path.Combine(Directory.GetCurrentDirectory(), "Pictures"))
        });
        app.Run();
    }
}