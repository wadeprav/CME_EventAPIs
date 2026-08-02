using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using System;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;

namespace CME.Middlewares
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        public GlobalExceptionMiddleware(
            RequestDelegate next,
            ILogger<GlobalExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception occurred");
                await HandleExceptionAsync(context, ex);
            }
        }

        private static async Task HandleExceptionAsync(
            HttpContext context,
            Exception exception)
        {
            context.Response.ContentType = "application/json";

            int statusCode = (int)HttpStatusCode.InternalServerError;
            string message = "An unexpected error occurred.";
            string detail = exception.Message;

            if (exception is ArgumentNullException ||
                exception is ArgumentException)
            {
                statusCode = (int)HttpStatusCode.BadRequest;
                message = !string.IsNullOrWhiteSpace(exception.Message) ? exception.Message : "Invalid request data.";
            }
            else if (exception is InvalidOperationException)
            {
                statusCode = (int)HttpStatusCode.BadRequest;
                message = !string.IsNullOrWhiteSpace(exception.Message) ? exception.Message : "Operation not allowed.";
            }
            else if (exception is FormatException ||
                     exception is BsonSerializationException)
            {
                statusCode = (int)HttpStatusCode.InternalServerError;
                message = "Data format error while processing records.";
            }

            context.Response.StatusCode = statusCode;

            var response = new
            {
                status = statusCode,
                message,
                detail
            };

            await context.Response.WriteAsync(
                JsonSerializer.Serialize(response));
        }
    }
}
