using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Serilog;
using ECommerceApp.Services.CustomerService.Services;
using ECommerceApp.Shared.Infrastructure.EventBus;
using ECommerceApp.Shared.Infrastructure.RabbitMQ;

namespace ECommerceApp.Services.CustomerService
{
    public class Startup
    {
        private readonly IConfiguration _configuration;

        public Startup(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public void ConfigureServices(IServiceCollection services)
        {
            // Add controllers
            services.AddControllers();

            // Add Swagger
            services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
                {
                    Title = "Customer Service API",
                    Version = "v1",
                    Description = "Customer management microservice",
                    Contact = new Microsoft.OpenApi.Models.OpenApiContact
                    {
                        Name = "Support",
                        Email = "support@ecommerce.com"
                    }
                });
            });

            // Add CORS
            services.AddCors(options =>
            {
                options.AddPolicy("AllowAll", builder =>
                {
                    builder.AllowAnyOrigin()
                           .AllowAnyMethod()
                           .AllowAnyHeader();
                });
            });

            // Add logging
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Information()
                .WriteTo.Console()
                .WriteTo.File("logs/customer-service-.txt", rollingInterval: RollingInterval.Day)
                .CreateLogger();

            // Add domain services
            services.AddScoped<ICustomerService, CustomerService>();

            // Add event bus (using in-memory for demo, replace with RabbitMQ for production)
            services.AddSingleton<IEventPublisher, InMemoryEventBus>();
            services.AddSingleton<IEventSubscriber>(sp => sp.GetRequiredService<IEventPublisher>() as InMemoryEventBus);
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.UseSwagger();
                app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Customer Service v1"));
            }

            app.UseHttpsRedirection();
            app.UseRouting();
            app.UseCors("AllowAll");

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
                endpoints.MapGet("/health", () => "OK");
                endpoints.MapGet("/ready", () => "Ready");
            });

            app.UseSerilogRequestLogging();
        }
    }

    public class Program
    {
        public static void Main(string[] args)
        {
            CreateHostBuilder(args).Build().Run();
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .UseSerilog()
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    webBuilder.UseStartup<Startup>();
                });
    }
}
