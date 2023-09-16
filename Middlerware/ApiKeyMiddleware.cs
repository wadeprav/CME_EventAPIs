using Microsoft.AspNetCore.Http;
using System;
using System.Threading.Tasks;

public class ApiKeyMiddleware
{
    private readonly RequestDelegate _next;
    private const string ApiKeyName = "ApiKey"; // Customize this header name

    public ApiKeyMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Extract the API key from the request headers
        if (!context.Request.Headers.TryGetValue(ApiKeyName, out var apiKey))
        {
            context.Response.StatusCode = 401; // Unauthorized
            await context.Response.WriteAsync("API Key is missing.");
            return;
        }

        // Validate the API key (compare with a stored list of valid keys)
        if (!IsValidApiKey(apiKey))
        {
            context.Response.StatusCode = 401; // Unauthorized
            await context.Response.WriteAsync("Invalid API Key.");
            return;
        }

        // API key is valid, continue with the request
        await _next(context);
    }

    private bool IsValidApiKey(string apiKey)
    {
        // Implement your logic to validate the API key
        // This can involve checking against a database, configuration, etc.
        // Return true if the key is valid; otherwise, return false.
        return apiKey == "MyValidApiKeyForDeveloper"; // Replace with your valid API key
    }
}
