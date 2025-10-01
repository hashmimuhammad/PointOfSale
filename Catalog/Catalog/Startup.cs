
//using Catalog.Application;
//using Catalog.Infrastructure;

//using Microsoft.AspNetCore.Builder;
//using Microsoft.AspNetCore.Hosting;
//using Microsoft.Extensions.Configuration;
//using Microsoft.Extensions.DependencyInjection;
//using Microsoft.Extensions.Hosting;
//using Microsoft.EntityFrameworkCore;
//using Catalog.Infrastructure.Persistence;

//namespace Catalog
//{
//    public class Startup
//    {
//        public Startup(IConfiguration configuration)
//        {
//            Configuration = configuration;
//        }

//        public IConfiguration Configuration { get; }

//        // This method gets called by the runtime. Use this method to add services to the container.
//        public void ConfigureServices(IServiceCollection services)
//        {
//            var connectionString = Configuration.GetConnectionString("DefaultConnection")
//                                   ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found in appsettings.json.");

//            services.AddDbContext<CatalogContext>(options =>
//                options.UseSqlServer(connectionString)
//                       .EnableSensitiveDataLogging() // optional for debug
//            );
//            services
//                .AddInfrastructure(Configuration)
//                .AddApplication();

//            services
//                .AddControllers()
//                .AddNewtonsoftJson();

//            services.AddHttpContextAccessor();

//            // Register the Swagger services
//            //services.AddOpenApiDocument(config =>
//            //{
//            //    config.Title = "Catalog API";
//            //    config.Version = "v1";
//            //});

//            services.AddOpenApiDocument(config =>
//            {
//                config.Title = "Catalog API";
//                config.Version = "v1";
//                config.Description = "Catalog microservice API documentation";

//                // Prevent null reference inside NSwag
//                config.PostProcess = document =>
//                {
//                    document.Info.Contact = new NSwag.OpenApiContact
//                    {
//                        Name = "Catalog Team",
//                        Email = "support@yourcompany.com"
//                    };
//                };
//            });


//            services.AddStackExchangeRedisCache(o =>
//            {
//                o.Configuration = Configuration.GetConnectionString("redis");
//            });
//        }

//        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
//        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
//        {
//            if (env.IsDevelopment())
//            {
//                app.UseDeveloperExceptionPage();

//                app.UseOpenApi();
//                app.UseSwaggerUi3(c => c.DocumentTitle = "Catalog v1");
//            }

//            app.UseHttpsRedirection();

//            app.UseRouting();

//            app.UseAuthorization();

//            app.UseEndpoints(endpoints =>
//            {
//                endpoints.MapControllers();
//            });
//        }
//    }
//}




using Catalog.Application;
using Catalog.Infrastructure;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore;
using Catalog.Infrastructure.Persistence;
using Microsoft.Extensions.Caching.StackExchangeRedis;

namespace Catalog
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        public void ConfigureServices(IServiceCollection services)
        {
            var connectionString = Configuration.GetConnectionString("DefaultConnection")
                                   ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found in appsettings.json.");

            services.AddDbContext<CatalogContext>(options =>
                options.UseSqlServer(connectionString)
                       .EnableSensitiveDataLogging()
            );

            services.AddInfrastructure(Configuration)
                    .AddApplication();

            services.AddControllers().AddNewtonsoftJson();

            services.AddHttpContextAccessor();

            // NSwag Swagger configuration
           
            services.AddOpenApiDocument(config =>
            {
                config.Title = "Catalog API";
                config.Version = "v1";
                config.Description = "Catalog microservice API documentation";

                config.PostProcess = document =>
                {
                    document.Info ??= new NSwag.OpenApiInfo();
                    document.Info.Contact ??= new NSwag.OpenApiContact
                    {
                        Name = "Catalog Team",
                        Email = "support@yourcompany.com"
                    };
                };
            });


            
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();

                app.UseOpenApi();
                app.UseSwaggerUi3(c => c.DocumentTitle = "Catalog v1");
            }

            app.UseHttpsRedirection();
            app.UseRouting();
            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
                endpoints.MapGet("/", context =>
                {
                    context.Response.Redirect("/swagger");
                    return System.Threading.Tasks.Task.CompletedTask;
                });
            });
        }
    }
}
