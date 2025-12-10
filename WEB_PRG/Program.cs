namespace WEB_PRG

{ 
    public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Services konfigurieren
        builder.Services.AddControllersWithViews();

        var app = builder.Build();

        // HTTP Request Pipeline konfigurieren
        if (app.Environment.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
        }

        app.UseRouting();

        app.MapControllerRoute(
            name: "default",
            pattern: "{controller=Home}/{action=Index}/{id?}");

        app.Run();
    }
}
}


