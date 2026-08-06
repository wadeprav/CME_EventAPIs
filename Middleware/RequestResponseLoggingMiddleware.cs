using CME.Utilities;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace CME.Middlewares
{
    public class RequestResponseLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestResponseLoggingMiddleware> _logger;

        public RequestResponseLoggingMiddleware(
            RequestDelegate next,
            ILogger<RequestResponseLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var stopWatch = Stopwatch.StartNew();
            var requestId = Guid.NewGuid().ToString("N").Substring(0, 8);
            var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff zzz");

            // Enable buffering to allow reading body multiple times
            context.Request.EnableBuffering();

            // Read Request Body
            string requestBodyText = "[Empty Body]";
            if (context.Request.ContentLength.HasValue && context.Request.ContentLength.Value > 0)
            {
                context.Request.Body.Position = 0;
                using (var reader = new StreamReader(context.Request.Body, Encoding.UTF8, leaveOpen: true))
                {
                    requestBodyText = await reader.ReadToEndAsync();
                    context.Request.Body.Position = 0;
                }
            }

            // Extract Auth User Info if available
            var userEmail = context.User?.FindFirst(ClaimTypes.Email)?.Value ??
                            context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value ??
                            context.User?.FindFirst("sub")?.Value ?? "Anonymous";
            var userRole = context.User?.FindFirst(ClaimTypes.Role)?.Value ?? "Unassigned";

            // Capture Headers
            var requestHeadersSb = new StringBuilder();
            foreach (var header in context.Request.Headers)
            {
                if (header.Key.Equals("Authorization", StringComparison.OrdinalIgnoreCase))
                {
                    var tokenVal = header.Value.ToString();
                    var maskedToken = tokenVal.Length > 20 ? tokenVal.Substring(0, 20) + "..." : tokenVal;
                    requestHeadersSb.AppendLine($"  {header.Key}: {maskedToken}");
                }
                else
                {
                    requestHeadersSb.AppendLine($"  {header.Key}: {header.Value}");
                }
            }

            // Swap response stream to capture output
            var originalResponseBodyStream = context.Response.Body;
            using var responseBodyMemoryStream = new MemoryStream();
            context.Response.Body = responseBodyMemoryStream;

            Exception caughtException = null;

            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                caughtException = ex;
                throw;
            }
            finally
            {
                stopWatch.Stop();

                // Read Response Body
                responseBodyMemoryStream.Position = 0;
                string responseBodyText = "[Empty Response Body]";
                using (var reader = new StreamReader(responseBodyMemoryStream, Encoding.UTF8, leaveOpen: true))
                {
                    responseBodyText = await reader.ReadToEndAsync();
                }

                // Copy response stream back to original stream
                responseBodyMemoryStream.Position = 0;
                await responseBodyMemoryStream.CopyToAsync(originalResponseBodyStream);

                // Build Detailed Audit Log Block
                var clientIp = context.Connection.RemoteIpAddress?.ToString() ?? "Unknown IP";
                var method = context.Request.Method;
                var url = $"{context.Request.Scheme}://{context.Request.Host}{context.Request.Path}{context.Request.QueryString}";
                var statusCode = context.Response.StatusCode;

                var detailsSb = new StringBuilder();
                detailsSb.AppendLine($"REQUEST ID     : {requestId}");
                detailsSb.AppendLine($"TIMESTAMP      : {timestamp}");
                detailsSb.AppendLine($"CLIENT IP      : {clientIp}");
                detailsSb.AppendLine($"USER CONTEXT   : Email={userEmail} | Role={userRole}");
                detailsSb.AppendLine($"HTTP METHOD    : {method}");
                detailsSb.AppendLine($"REQUEST URL    : {url}");
                detailsSb.AppendLine($"STATUS CODE    : {statusCode}");
                detailsSb.AppendLine($"DURATION       : {stopWatch.ElapsedMilliseconds} ms");
                detailsSb.AppendLine("REQUEST HEADERS:");
                detailsSb.AppendLine(requestHeadersSb.ToString().TrimEnd());
                detailsSb.AppendLine("REQUEST BODY:");
                detailsSb.AppendLine(string.IsNullOrWhiteSpace(requestBodyText) ? "[Empty]" : requestBodyText);
                detailsSb.AppendLine("RESPONSE BODY:");
                detailsSb.AppendLine(string.IsNullOrWhiteSpace(responseBodyText) ? "[Empty]" : responseBodyText);

                if (caughtException != null)
                {
                    detailsSb.AppendLine("UNHANDLED EXCEPTION:");
                    detailsSb.AppendLine($"  Type: {caughtException.GetType().FullName}");
                    detailsSb.AppendLine($"  Message: {caughtException.Message}");
                    detailsSb.AppendLine($"  StackTrace:\n{caughtException.StackTrace}");
                }

                var logTitle = $"{method} {context.Request.Path} -> Status {statusCode} ({stopWatch.ElapsedMilliseconds}ms)";
                var logCategory = statusCode >= 400 || caughtException != null ? "HTTP_ERROR" : "HTTP_AUDIT";

                AppFileLogger.LogDetail(logCategory, logTitle, detailsSb.ToString(), caughtException);

                if (statusCode >= 400 || caughtException != null)
                {
                    _logger.LogWarning($"[HTTP TROUBLESHOOTING] {method} {url} returned HTTP {statusCode} in {stopWatch.ElapsedMilliseconds}ms. User: {userEmail}");
                }
                else
                {
                    _logger.LogInformation($"[HTTP AUDIT] {method} {url} - HTTP {statusCode} - {stopWatch.ElapsedMilliseconds}ms");
                }
            }
        }
    }
}
