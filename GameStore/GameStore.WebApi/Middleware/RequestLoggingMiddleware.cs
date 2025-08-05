using System.Diagnostics;
using System.Text;

namespace GameStore.WebApi.Middleware;

public class RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
{
    private readonly RequestDelegate _next = next;
    private readonly ILogger<RequestLoggingMiddleware> _logger = logger;

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();

        context.Request.EnableBuffering();
        string requestBody = await ReadRequestBodyAsync(context.Request, default);
        context.Request.Body.Position = 0;

        var originalResponseBody = context.Response.Body;
        using var responseBodyStream = new MemoryStream();
        context.Response.Body = responseBodyStream;

        try
        {
            await _next(context); // this may throw an exception
        }
        finally
        {
            stopwatch.Stop();

            context.Response.Body = originalResponseBody;

            responseBodyStream.Position = 0;
            var responseBody = await new StreamReader(responseBodyStream).ReadToEndAsync();

            responseBodyStream.Position = 0;
            await responseBodyStream.CopyToAsync(originalResponseBody);

            _logger.LogInformation(
                "Request from: {IP}\n Method: {Method}\n URL: {Url}\n " +
                "responded: {StatusCode} in {ElapsedMilliseconds}ms\n" +
                "RequestBody: {RequestBody}\nResponseBody: {ResponseBody}",
                context.Connection.RemoteIpAddress?.ToString(),
                context.Request.Method,
                context.Request.Path,
                context.Response.StatusCode,
                stopwatch.ElapsedMilliseconds,
                requestBody,
                responseBody);
        }
    }

    private static async Task<string> ReadRequestBodyAsync(HttpRequest request, CancellationToken token = default)
    {
        request.EnableBuffering();

        using var reader = new StreamReader(
            request.Body,
            encoding: Encoding.UTF8,
            detectEncodingFromByteOrderMarks: false,
            leaveOpen: true);

        string body = await reader.ReadToEndAsync(token);
        request.Body.Position = 0;
        return body;
    }
}
