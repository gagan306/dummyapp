var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "this is the new versionof the app"); 
app.MapGet("/add/{a:int}/{b:int}", (int a, int b) => MathHelper.Add(a, b));

app.Run();

public static class MathHelper
{
    public static int Add(int a, int b) => a + b;
}