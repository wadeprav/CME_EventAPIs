using CME.Interfaces;
using CME.Middlewares;
using CME.Model;
using CME.Services;
using CME.Utilities;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace CME
{
    public class Startup
    {
        private readonly IConfiguration _configuration;
        public Startup(IConfiguration configuration)
        {
            _configuration = configuration;
        }


        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {

            // Configure EmailSender
            EmailSender.Initialize(_configuration);

            // JWT Authentication
            var jwtSettings = _configuration.GetSection("JwtSettings");
            var key = Encoding.ASCII.GetBytes(jwtSettings["SecretKey"]);

            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.RequireHttpsMetadata = false;
                options.SaveToken = true;

                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = true,
                    ValidIssuer = jwtSettings["Issuer"],
                    ValidateAudience = true,
                    ValidAudience = jwtSettings["Audience"],
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero
                };

                // ✅ CUSTOM ERROR HANDLING
                options.Events = new JwtBearerEvents
                {
                    OnChallenge = context =>
                    {
                        context.HandleResponse();

                        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                        context.Response.ContentType = "application/json";

                        var message = context.Error switch
                        {
                            "invalid_token" => "Invalid or expired authorization token.",
                            _ => "Authorization token is missing."
                        };

                        var result = System.Text.Json.JsonSerializer.Serialize(new
                        {
                            statusCode = 401,
                            message
                        });

                        return context.Response.WriteAsync(result);
                    },

                    OnForbidden = context =>
                    {
                        context.Response.StatusCode = StatusCodes.Status403Forbidden;
                        context.Response.ContentType = "application/json";

                        var result = System.Text.Json.JsonSerializer.Serialize(new
                        {
                            statusCode = 403,
                            message = "You do not have permission to access this resource."
                        });

                        return context.Response.WriteAsync(result);
                    }
                };
            });

            services.AddHttpClient(); // Register IHttpClientFactory

            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "CME Backend API Services", Version = "v1" });


                // Add the security definition for JWT Bearer Authentication
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    In = ParameterLocation.Header,
                    Description = "JWT Authorization header using the Bearer scheme.",
                    Name = "Authorization",
                    Type = SecuritySchemeType.ApiKey
                });

                // Add a security requirement for JWT Bearer Authentication
                c.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }
                        },
                        new string[] {}
                    }
                });
            });

            // Register MongoDB client
            services.AddSingleton<IMongoClient>(s => new MongoClient(_configuration.GetValue<string>("MongoDb:DefaultConnection")));

            // Register User service
            services.AddScoped<IUserService, UserService>();

            // Register CME Registration service
            services.AddScoped<ICMERegistrationService, CMERegistrationService>();

            // Register CME Service
            services.AddScoped<ICMEService, CMEService>();

            // Register Admin Service
            services.AddScoped<IAdminService, AdminService>();

            // Register AI Assistant Service
            services.AddScoped<IAIAssistantService, AIAssistantService>();

            // Register Forgot Password Service
            services.AddScoped<ForgotPasswordService>();

            // 🔐 Bind JWT settings
            services.Configure<JwtSettings>(
                _configuration.GetSection("JwtSettings"));

            services.Configure<WhatsAppSettings>(
                _configuration.GetSection("WhatsAppSettings"));

            // 🔐 Register JWT service
            services.AddScoped<IJwtService, JwtService>();

            // ✅ WhatsApp Notification Service (DI SAFE)
            services.AddScoped<IWhatsAppNotificationService, WhatsAppNotificationService>();

            services.AddMemoryCache();
            services.AddCors(options =>
            {
                options.AddPolicy("CorsPolicy", builder =>
                {
                    builder
                        .AllowAnyOrigin() // Allow any origin to access the API
                        .AllowAnyMethod() // Allow any HTTP method (GET, POST, PUT, DELETE, etc.)
                        .AllowAnyHeader(); // Allow any header to be sent
                });
            });

            services.AddControllers(options =>
            {
                options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
            })
                .AddJsonOptions(options =>
                {
                    options.JsonSerializerOptions.Converters.Add(
                        new JsonStringEnumConverter()
                    );
                });

            // ✅ CUSTOM VALIDATION ERROR RESPONSE
            services.Configure<ApiBehaviorOptions>(options =>
            {
                options.InvalidModelStateResponseFactory = context =>
                {
                    var errors = context.ModelState
                        .Where(e => e.Value.Errors.Count > 0)
                        .ToDictionary(
                            e => e.Key,
                            e => e.Value.Errors.Select(x => x.ErrorMessage).ToArray()
                        );

                    return new BadRequestObjectResult(new
                    {
                        message = "Some of the information you provided is invalid. Please review the highlighted fields and try again.",
                        errors
                    });
                };
            });

            // ✅ REGISTER FILE LOGGER FOR APP LOGS IN /logs DIRECTORY
            services.AddLogging(builder =>
            {
                builder.AddProvider(new FileLoggerProvider());
            });
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env, ILoggerFactory loggerFactory)
        {
            loggerFactory.AddProvider(new FileLoggerProvider());

            app.UseMiddleware<RequestResponseLoggingMiddleware>();
            app.UseMiddleware<GlobalExceptionMiddleware>();

            app.UseCors("CorsPolicy");

            // Set Referrer Policy
            app.Use(async (context, next) =>
            {
                context.Response.Headers.Add("Referrer-Policy", "strict-origin-when-cross-origin");
                await next.Invoke();
            });

            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseStaticFiles(); // Add this line to enable serving static files

            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "CME Backend API Services v1");
            });

            app.UseRouting();
            app.UseAuthentication(); // 🔴 MUST come first
            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }
}
