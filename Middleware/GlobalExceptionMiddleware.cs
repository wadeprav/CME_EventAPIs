using CME.Utilities;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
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
                _logger.LogError(ex, $"[UNHANDLED EXCEPTION] RequestPath: {context.Request.Path} | Message: {ex.Message}");
                await LogAndHandleExceptionAsync(context, ex);
            }
        }

        private static async Task LogAndHandleExceptionAsync(
            HttpContext context,
            Exception exception)
        {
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
            else if (exception is KeyNotFoundException)
            {
                statusCode = (int)HttpStatusCode.NotFound;
                message = !string.IsNullOrWhiteSpace(exception.Message) ? exception.Message : "Resource not found.";
            }

            // Build detailed troubleshooting report for file log
            var sb = new StringBuilder();
            sb.AppendLine($"PATH           : {context.Request.Method} {context.Request.Path}{context.Request.QueryString}");
            sb.AppendLine($"STATUS CODE    : {statusCode}");
            sb.AppendLine($"EXCEPTION TYPE : {exception.GetType().FullName}");
            sb.AppendLine($"ERROR MESSAGE  : {exception.Message}");
            if (exception.InnerException != null)
            {
                sb.AppendLine($"INNER EXCEPTION: {exception.InnerException.GetType().FullName} - {exception.InnerException.Message}");
            }
            sb.AppendLine($"TARGET SITE    : {exception.TargetSite}");
            sb.AppendLine($"STACK TRACE    :\n{exception.StackTrace}");

            AppFileLogger.LogDetail("UNHANDLED_EXCEPTION", $"Exception in {context.Request.Method} {context.Request.Path}", sb.ToString(), exception);

            if (statusCode == (int)HttpStatusCode.InternalServerError)
            {
                try
                {
                    var errorHtml = EmailTemplates.BuildSystemErrorEmail(context.Request.Path, context.Request.Method, exception);
                    EmailSender.SendEmail($"⚠️ CME Platform Exception: {context.Request.Method} {context.Request.Path}", errorHtml);
                }
                catch
                {
                    // Fallback to prevent secondary email exception
                }
            }

            context.Response.ContentType = "application/json";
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
