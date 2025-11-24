internal class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        var app = builder.Build();


        app.UseWelcomePage("/aspnetcore");

        app.UseDefaultFiles("/files");

        app.UseStaticFiles("/files");

        app.MapGet("/", () => "Hello World!");

        app.Run();
    }
}   