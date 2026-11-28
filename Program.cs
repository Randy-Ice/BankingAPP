
using BankingAPP.Data;
using BankingAPP.Middleware;
using DotNetEnv;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.OData;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Serilog;

namespace BankingAPP
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            //Odata
            builder.Services.AddControllers()
                .AddOData(options =>
                {
                    options.Filter().Select().OrderBy().Count().SetMaxTop(100);
                });
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            //Connection string
            Env.Load();
            var connectionString = Environment.GetEnvironmentVariable("CONNECTION_STRING");
            //Project Database
            builder.Services.AddDbContext<ProjectDB>(options =>
            {
                options.UseSqlServer(connectionString);
            });
            //Auth
            builder.Services.AddDbContext<ProjectAuth>(options =>
            {
                options.UseSqlServer(connectionString);
            });
            builder.Services.AddAuthentication();
            builder.Services.AddIdentityApiEndpoints<IdentityUser>()
                .AddEntityFrameworkStores<ProjectAuth>();

            //Logging
            var logger = new LoggerConfiguration()
                .WriteTo.Console()
                .WriteTo.File("Logs/logs.txt", rollingInterval: RollingInterval.Day)

                .MinimumLevel.Information() //.Debug, .Information, .Warning, .Error, .Fatal
                .CreateLogger();
            builder.Logging.ClearProviders();
            builder.Logging.AddSerilog(logger);


            //Health + rate limit
            builder.Services.AddRateLimiter(options =>
            {
                options.AddFixedWindowLimiter("fixed", opt =>
                {
                    opt.Window = TimeSpan.FromMinutes(1);
                    opt.PermitLimit = 100;
                    opt.QueueProcessingOrder = System.Threading.RateLimiting.QueueProcessingOrder.OldestFirst;
                    opt.QueueLimit = 5;
                });
                options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            });

            builder.Services.AddHealthChecks();


            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.MapScalarApiReference();
            }
            app.UseMiddleware<HandleExceptionsMIddleware>();
            app.UseRateLimiter();
            app.UseHttpsRedirection();
            app.UseAuthentication();
            app.UseAuthorization();
            app.MapIdentityApi<IdentityUser>();
            app.MapHealthChecks("/Health");


            app.MapControllers();

            app.Run();
        }
    }
}
