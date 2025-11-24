using DAL_Celebrity_MSSQL;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.Http;


var builder = WebApplication.CreateBuilder(args);
builder.Configuration.AddJsonFile("Celebrities.config.json", optional: false);

builder.Services.Configure<CelebritiesConfig>(
    builder.Configuration.GetSection("Celebrities"));

builder.Services.AddScoped<IRepository, Repository>((IServiceProvider p) =>
{
    CelebritiesConfig config = p.GetRequiredService<IOptions<CelebritiesConfig>>().Value;
    return new Repository(config.ConnectionString);
});


builder.Services.AddRazorPages();
builder.Services.AddRazorPages(o =>
{
    o.Conventions.AddPageRoute("/Celebrities", "/");
    o.Conventions.AddPageRoute("/NewCelebrity", "/0");
    o.Conventions.AddPageRoute("/Celebrity", "/Celebrity/{id:int:min(1)}");
    o.Conventions.AddPageRoute("/Celebrity", "/{id:int:min(1)}"); //идентично верхнему
});


var app = builder.Build();
app.UseDefaultFiles();
app.MapRazorPages();
app.UseStaticFiles();
var celebrities = app.MapGroup("api/Celebrities");
celebrities.MapGet("/", (IRepository repo) => repo.GetAllCelebrities());
celebrities.MapGet("/{id:int:min(1)}", (IRepository repo, int id) => repo.GetCelebrityById(id));
celebrities.MapGet("/Lifeevents/{id:int:min(1)}", (IRepository repo, int id) => repo.GetCelebrityByLifeEventId(id));
celebrities.MapDelete("/{id:int:min(1)}", (IRepository repo, int id) => repo.DelCelebrity(id));
celebrities.MapPost("/", (IRepository repo, Celebrity celebrity) => repo.AddCelebrity(celebrity));
celebrities.MapPut("/{id:int:min(1)}", (IRepository repo, int id, Celebrity celebrity) => repo.UpdCelebrity(id, celebrity));
app.MapPost("/PhotoUpload", async (HttpRequest req) =>
{
    var form = await req.ReadFormAsync();
    var file = form.Files.GetFile("photo");

    if (file != null && file.Length > 0)
    {
        var path = Path.Combine("wwwroot/Photo", file.FileName);
        using var stream = new FileStream(path, FileMode.Create);
        await file.CopyToAsync(stream);
        return Results.Ok("Фото загружено.");
    }
    return Results.BadRequest("Файл не найден");
});

var lifeevents = app.MapGroup("api/Lifeevents");
lifeevents.MapGet("/", (IRepository repo) => repo.GetAllLifeEvents());
lifeevents.MapGet("/{id:int:min(1)}", (IRepository repo, int id) => repo.GetLifeEventById(id));
lifeevents.MapGet("/Celebrities/{id:int:min(1)}", (IRepository repo, int id) => repo.GetLifeEventsByCelebrityId(id));
lifeevents.MapDelete("/{id:int:min(1)}", (IRepository repo, int id) => repo.DelLifeEvent(id));
lifeevents.MapPost("/", (IRepository repo, LifeEvent levent) => repo.AddLifeEvent(levent));
lifeevents.MapPut("/{id:int:min(1)}", (IRepository repo, int id, LifeEvent levent) => repo.UpdLifeEvent(id, levent));


app.Run();

public class CelebritiesConfig
{
    public string PhotosFolder { get; set; }
    public string ConnectionString { get; set; }
}