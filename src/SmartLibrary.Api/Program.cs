using Scalar.AspNetCore;
using Microsoft.EntityFrameworkCore;
using SmartLibrary.Api.Data;

namespace SmartLibrary.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            var connectionString = builder.Configuration.GetConnectionString("SmartLibrary") ?? throw new InvalidOperationException("Falta la conexión ConnectionStrings:SmartLibrary."); 
            builder.Services.AddDbContext<SmartLibraryDbContext>(Options => Options.UseNpgsql(connectionString));

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            
            builder.Services.AddOpenApi();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.MapScalarApiReference();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.MapControllers();
            app.MapGet("/api/ping", () => Results.Ok(new
            {
                message = "Smart Library está funcionando"
            }));
         
            app.Run();
        }
    }
}
