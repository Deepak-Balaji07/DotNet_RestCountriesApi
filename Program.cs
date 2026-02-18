using RestCountriesApi.Service;

namespace RestCountriesApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();

            builder.Services.AddHttpClient<RestService>();

            builder.Services.AddScoped<RestService>();

            builder.Services.AddCors(Options =>
            {
                Options.AddPolicy("AllowAngular", policy =>
                {
                    policy.WithOrigins("http://localhost:4200")
                          .AllowAnyMethod()
                          .AllowAnyHeader();
                });
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.

            app.UseAuthorization();

            app.UseCors("AllowAngular");


            app.MapControllers();

            app.Run();
        }
    }
}
