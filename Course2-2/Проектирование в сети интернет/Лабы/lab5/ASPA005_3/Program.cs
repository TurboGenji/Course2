using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Diagnostics;
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.UseExceptionHandler("/Error");
app.MapGet("/A/{x:max(101)}", (HttpContext context, [FromRoute] int? x) => Results.Ok(new {path = context.Request.Path.Value, x = x}));
app.MapPost("/A/{x:min(0):max(101)}", (HttpContext context, [FromRoute] int? x) => Results.Ok(new { path = context.Request.Path.Value, x = x }));
app.MapPut("A/{x:min(1)}/{y:min(1)}", (HttpContext context, [FromRoute] int? x, [FromRoute] int? y) => Results.Ok(new {path = context.Request.Path.Value, x = x, y = y }));
app.MapDelete("A/{x:min(1)}-{y:min(1):max(100)}", (HttpContext context, [FromRoute] int? x, [FromRoute] int? y) => Results.Ok(new { path = context.Request.Path.Value, x = x, y = y }));

app.MapGet("/B/{x:float}", (HttpContext context, [FromRoute] float? x) => Results.Ok(new { path = context.Request.Path.Value, x = x }));
app.MapPost("/B/{x:float}/{y:float}", (HttpContext context, [FromRoute] float? x, [FromRoute] float? y) => Results.Ok(new { path = context.Request.Path.Value, x = x, y = y}));
app.MapDelete("/B/{x:float}-{y:float}", (HttpContext context, [FromRoute] float? x, [FromRoute] float? y) => Results.Ok(new { path = context.Request.Path.Value, x = x, y = y }));

app.MapGet("/C/{x:bool}", (HttpContext c, [FromRoute] bool? x) => Results.Ok(new { path = c.Request.Path.Value, x = x }));
app.MapPost("/C/{x:bool},{y:bool}", (HttpContext c, [FromRoute] bool? x, [FromRoute] bool? y) => Results.Ok(new {path = c.Request.Path.Value, x = x, y = y}));

app.MapGet("/D/{x:datetime}", (HttpContext c, [FromRoute] DateTime? x) => Results.Ok(new { path = c.Request.Path.Value, x = x }));
app.MapPost("/D/{x:datetime}|{y:datetime}", (HttpContext c, [FromRoute] DateTime? x, [FromRoute] DateTime? y) => Results.Ok(new { path = c.Request.Path.Value, x = x, y = y}));

app.MapGet("/E/12-{x:required}", (HttpContext c, [FromRoute] string? x) => Results.Ok(new { path = c.Request.Path.Value, x = x }));
app.MapPut("/E/{x:alpha:minlength(2):maxlength(12)}", (HttpContext c, [FromRoute] string? x) => Results.Ok(new {path = c.Request.Path.Value, x = x}));

app.MapGet("/F/{x:regex(^[a-zA-Z0-9\\.]+@[a-zA-Z]+\\.by$)}", (HttpContext c, [FromRoute] string? x) => Results.Ok(new { path = c.Request.Path.Value, x = x }));

app.MapFallback((HttpContext ctx) => { return Results.NotFound(new { message = $"Path {ctx.Request.Path} is not supported"}); });
app.MapGet("/Error", (HttpContext ctx) =>
{
    Exception? exception = ctx.Features.Get<IExceptionHandlerFeature>()?.Error;
    return Results.Ok(new {message  = exception?.Message});
});

app.Run();
