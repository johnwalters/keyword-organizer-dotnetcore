using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace keyword_organizer_dotnetcore
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddControllers();
            var app = builder.Build();

            if (app.Environment.IsDevelopment())
                app.UseDeveloperExceptionPage();

            app.UseDefaultFiles();
            app.UseStaticFiles();
            app.MapControllers();
            app.MapFallbackToFile("/list", "index.html");
            app.MapFallbackToFile("/project/{*path:nonfile}", "index.html");
            app.MapFallbackToFile("/cells/{*path:nonfile}", "index.html");
            app.MapFallbackToFile("/totals/{*path:nonfile}", "index.html");
            app.Run();
        }
    }
}
