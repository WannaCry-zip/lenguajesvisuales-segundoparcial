using BancoJaponesaAPI.Data;
using BancoJaponesaAPI.Models;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace BancoJaponesaAPI.Middleware
{
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestLoggingMiddleware> _logger;

        public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context, BancoJaponesaContext dbContext)
        {
            // Habilitar buffering para poder leer el body múltiples veces
            context.Request.EnableBuffering();

            var requestBody = await ReadRequestBodyAsync(context.Request);
            var originalBodyStream = context.Response.Body;

            using var responseBody = new MemoryStream();
            context.Response.Body = responseBody;

            var log = new LogApi
            {
                DateTime = DateTime.Now,
                UrlEndpoint = $"{context.Request.Scheme}://{context.Request.Host}{context.Request.Path}{context.Request.QueryString}",
                MetodoHttp = context.Request.Method,
                DireccionIp = context.Connection.RemoteIpAddress?.ToString(),
                RequestBody = requestBody
            };

            try
            {
                await _next(context);

                log.StatusCode = context.Response.StatusCode;
                log.TipoLog = context.Response.StatusCode >= 400 ? "Error" : "Info";
                log.ResponseBody = await ReadResponseBodyAsync(context.Response);
                log.Detalle = $"Request completado con status {context.Response.StatusCode}";
            }
            catch (Exception ex)
            {
                log.TipoLog = "Error";
                log.StatusCode = 500;
                log.Detalle = $"Excepción: {ex.Message}";
                log.ResponseBody = ex.ToString();

                _logger.LogError(ex, "Error no controlado en la aplicación");

                context.Response.StatusCode = 500;
                await context.Response.WriteAsJsonAsync(new
                {
                    error = "Error interno del servidor",
                    mensaje = ex.Message
                });
            }
            finally
            {
                // Guardar el log en la base de datos
                try
                {
                    dbContext.LogsApi.Add(log);
                    await dbContext.SaveChangesAsync();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error al guardar el log en la base de datos");
                }

                // Copiar el response body al stream original
                await responseBody.CopyToAsync(originalBodyStream);
            }
        }

        private async Task<string> ReadRequestBodyAsync(HttpRequest request)
        {
            request.Body.Position = 0;
            using var reader = new StreamReader(request.Body, Encoding.UTF8, leaveOpen: true);
            var body = await reader.ReadToEndAsync();
            request.Body.Position = 0;
            return body;
        }

        private async Task<string> ReadResponseBodyAsync(HttpResponse response)
        {
            response.Body.Seek(0, SeekOrigin.Begin);
            var text = await new StreamReader(response.Body).ReadToEndAsync();
            response.Body.Seek(0, SeekOrigin.Begin);
            return text;
        }
    }
}
