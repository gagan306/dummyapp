var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello from CI/CD! im doing continiuos integration and continuous ");
app.MapGet("/add/{a:int}/{b:int}", (int a, int b) => MathHelper.Add(a, b));

app.Run();

public static class MathHelper
{
    public static int Add(int a, int b) => a + b;
}