using CME.Interfaces;
using CME.Services;
using CME.Services.Auth;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.OpenApi.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace CME
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddControllers();

            services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "CME APIs",
                    Version = "v1",
                    Description = "CME APIs",
                    Contact = new OpenApiContact
                    {
                        Name = "Developer",
                        Email = "developer.email@microsoft.com",
                    },
                });
            });

            services.AddSingleton<UserRepository>();
            services.AddSingleton<AuthService>();

            // Create a Configuration object by loading the appsettings.json file
            IConfiguration configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build();

            // Read configuration values
            string secretKey = configuration["JwtSettings:SecretKey"];
            string issuer = configuration["JwtSettings:Issuer"];
            string audience = configuration["JwtSettings:Audience"];

            // Register JwtService as a singleton with custom configuration
            services.AddSingleton(new JwtService(secretKey, issuer, audience));

            // Register the repository implementation
            services.AddScoped<ICMEEventRepository, CMEEventRepository>();
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseSwagger();
            app.UseSwaggerUI(options =>
            {
                options.SwaggerEndpoint("/swagger/v1/swagger.json", "My CME APIs v1");
            });

            app.UseHttpsRedirection();

            app.UseRouting();
            app.UseAuthentication(); // Add authentication middleware if using JWT
            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }
}
