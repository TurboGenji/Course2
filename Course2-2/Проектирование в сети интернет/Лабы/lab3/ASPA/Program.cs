using DAL004;
using Microsoft.AspNetCore.Diagnostics;


using (Repository repository = new Repository())
{
    var builder = WebApplication.CreateBuilder(args);
    builder.WebHost.ConfigureKestrel(options =>
    {
        options.ListenAnyIP(3000);
    });
    var app = builder.Build();
    app.UseExceptionHandler("/Celebrities/Error");

    app.MapDelete("/Celebrities/{id:int}", (int id) =>
    {
        if (!repository.DelCelebrityById(id)) throw new DeleteCelebrityException($"Unable to delete {id}, doesn't exist");
        if (repository.SaveChanges() >= 0) throw new SaveException("/Celebrities error, SaveChanges <= 0");
        return "Success";
    });

    app.MapGet("/Celebrities", () => repository.GetAllCelebrities());
    app.MapGet("/Celebrities/{id:int}", (int id) =>
    {
        Celebrity? celebrity = repository.GetCelebrityById(id);
        if (celebrity == null) throw new FoundByIdException($"Found by Id = {id}");
        return celebrity;
    });
    app.MapPost("/Celebrities", (Celebrity c) =>
    {
        int? id = repository.AddCelebrity(c);
        if (id == null) throw new AddCelebritiesException("/Celebrities error, id == null");
        if (repository.SaveChanges() <= 0) throw new SaveException("/Celebrities error, SaveChanged() <= 0");
        return new Celebrity((int)id, c.Firstname, c.Surname, c.PhotoPath);
    });

    app.MapFallback((HttpContext ctx) => Results.NotFound(new { error = $"Path {ctx.Request.Path} is not supported!" }));

    app.MapPut("/Celebrities/{id:int}", (int id, Celebrity c) =>
    {
        int? temp = repository.UpdCelebrityById(id, c);
        if (temp == null) throw new UpdateCelebrityException("Doesn't exist");
        repository.SaveChanges();
        return "Succesfully updated";
    });

    app.MapGet("/Celebrities/Error", (HttpContext ctx) =>
    {
        Exception? ex = ctx.Features.Get<IExceptionHandlerFeature>()?.Error;
        IResult rc = Results.Problem(detail: "Panic", instance: app.Environment.EnvironmentName, title: "ASPA", statusCode: 500);
        if (ex != null)
        {
            if (ex is UpdateCelebrityException) rc = Results.Problem(detail: ex.Message, title: "ASPA/UpdateCelebrity", instance: app.Environment.EnvironmentName, statusCode: 500);
            if (ex is DeleteCelebrityException) rc = Results.Problem(detail: ex.Message, title: "ASPA/DeleteCelebrity", instance: app.Environment.EnvironmentName, statusCode: 500);
            if (ex is FoundByIdException) rc = Results.NotFound(ex.Message);
            if (ex is BadHttpRequestException) rc = Results.BadRequest(ex.Message);
            if (ex is SaveException) rc = Results.Problem(title: "ASPA/SaveChanges", detail: ex.Message, instance: app.Environment.EnvironmentName, statusCode: 500);
            if (ex is AddCelebritiesException) rc = Results.Problem(title: "ASPA/AddCelebritiy", detail: ex.Message, instance: app.Environment.EnvironmentName, statusCode: 500);
        }
        return rc;
    });


    app.Run();
}

public class FoundByIdException:Exception { public FoundByIdException(string s): base($"Found by Id: {s}") { } }
public class SaveException:Exception { public SaveException(string s): base($"SaveChanges error {s}") { } }
public class AddCelebritiesException:Exception { public AddCelebritiesException(string s): base($"AddCelebrities error: {s}") { } }
public class DeleteCelebrityException:Exception { public DeleteCelebrityException(string s): base($"DeleteCelebrity error: {s}") { } }
public class UpdateCelebrityException:Exception { public UpdateCelebrityException(string s): base($"UpdateCelebrity error: {s}") { } }