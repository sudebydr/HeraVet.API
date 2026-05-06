using System.Net;
using System.Text.Json;
 
namespace HeraVet.API.Middlewares;
 
public class ExceptionMiddleware
{
  private readonly RequestDelegate             _next;
  private readonly ILogger<ExceptionMiddleware> _logger;
 
  public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
  {
    _next   = next;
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
      _logger.LogError(ex, "Beklenmeyen hata: {Message}", ex.Message);
      await HandleExceptionAsync(context, ex);
    }
  }
 
  private static async Task HandleExceptionAsync(HttpContext context, Exception ex)
  {
    context.Response.ContentType = "application/json";
 
    var (statusCode, message) = ex switch
    {
      UnauthorizedAccessException => (HttpStatusCode.Unauthorized,           "Yetkisiz erisim."),
      KeyNotFoundException        => (HttpStatusCode.NotFound,               "Kaynak bulunamadi."),
      ArgumentException           => (HttpStatusCode.BadRequest,             ex.Message),
      _                           => (HttpStatusCode.InternalServerError,    "Sunucu hatasi. Lutfen tekrar deneyin.")
    };
 
    context.Response.StatusCode = (int)statusCode;
 
    var response = JsonSerializer.Serialize(new
    {
      statusCode = (int)statusCode,
      message
    });
 
    await context.Response.WriteAsync(response);
  }
}
