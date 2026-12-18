
using demoAPI.Repositories;
using demoAPI.Services;
using Microsoft.EntityFrameworkCore;


namespace demoAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            

            //--------------------------регистрация контекста БД----------------------------------
            builder.Services.AddDbContext<AppDbContect>();
            var conString = builder.Configuration.GetConnectionString("postgres")
                ?? throw new InvalidOperationException("Connection string not found.");

            builder.Services.AddDbContext<AppDbContect>(options =>
                options.UseNpgsql(conString));
            //------------------------------------------------------------------------------------


            //---------------------- регистрация репозиториев---------------
            builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            //---------------------------------------------------------------

            builder.Services.AddOpenApi();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
                app.MapOpenApi();
                app.UseSwaggerUI(options =>
                {
                    options.SwaggerEndpoint("/openapi/v1.json", "v1");
                });
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
