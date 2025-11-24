using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
using (DAL003.Repository repository = new DAL003.Repository()) {
    app.MapGet("/Celebrities", () => repository.getAllCelebrities());
    app.MapGet("/Celebrities/{id:int}", (int id) => repository.GetCelebrityById(id));
    app.MapGet("/Celebrities/BySurname/{surname}", (string surname) => repository.GetCelebritiesBySurname(surname));
    app.MapGet("/Celebrities/PhotoPathById/{id:int}", (int id) => repository.GetPhotoPathById(id));
    app.MapGet("/", () => "Hello world!");
    app.UseStaticFiles(new StaticFileOptions
    {
        RequestPath = "/Photo",
        FileProvider = new PhysicalFileProvider(Path.Combine(Directory.GetCurrentDirectory(), "Photo")),
        OnPrepareResponse = ctx =>
        {
            if (ctx.Context.Request.Query.ContainsKey("download"))
            {
                ctx.Context.Response.Headers.Append("Content-Disposition", "attachment");
            }
        }
    });
    app.UseDirectoryBrowser(new DirectoryBrowserOptions {
        RequestPath = "/Photo/directory",
        FileProvider = new PhysicalFileProvider(Path.Combine(Directory.GetCurrentDirectory(), "Photo"))
    });
    app.UseStaticFiles(new StaticFileOptions
    {
        RequestPath = "/Photo/directory",
        FileProvider = new PhysicalFileProvider(Path.Combine(Directory.GetCurrentDirectory(), "Photo"))
    });
    app.Run();
}