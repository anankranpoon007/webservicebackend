using System.IO;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using WebServiceBackend.Core.Options;

namespace WebServiceBackend.Api.Middleware
{
    public class ResponeInjectionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly AppSettingOptions _options;

        public ResponeInjectionMiddleware(RequestDelegate next, AppSettingOptions options)
        {
            _next = next;
            _options = options;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var originalBodyStream = context.Response.Body;

            using var memoryStream = new MemoryStream();
            context.Response.Body = memoryStream;

            await _next(context); 

            memoryStream.Seek(0, SeekOrigin.Begin);
            var responseBody = await new StreamReader(memoryStream).ReadToEndAsync();

            if (context.Response.ContentType != null &&
                context.Response.ContentType.Contains("application/json") &&
                context.Response.StatusCode == StatusCodes.Status200OK)
            {
                try
                {
                    var originalData = JsonSerializer.Deserialize<object>(responseBody);

                    var modifiedResponse = new
                    {
                        data = originalData,
                        injected = new
                        {
                            version = _options.Version, 
                            environment = _options.Environment,
                            timestamp = DateTime.UtcNow
                        }
                    };

                    var modifiedJson = JsonSerializer.Serialize(modifiedResponse);

                    var modifiedBytes = Encoding.UTF8.GetBytes(modifiedJson);
                    context.Response.ContentLength = modifiedBytes.Length;
                    context.Response.Body = originalBodyStream;
                    await context.Response.Body.WriteAsync(modifiedBytes, 0, modifiedBytes.Length);
                    return;
                }
                catch
                {
                    // ถ้าแปลง JSON ไม่ได้ ก็คืนค่า response เดิม
                }
            }

            memoryStream.Seek(0, SeekOrigin.Begin);
            await memoryStream.CopyToAsync(originalBodyStream);
            context.Response.Body = originalBodyStream;
        }
    }
}
