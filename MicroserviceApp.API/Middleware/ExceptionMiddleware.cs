using MicroserviceApp.Application.Models;
using MicroserviceApp.Domain.Exceptions;

namespace MicroserviceApp.API.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly Serilog.ILogger _logger;
        public ExceptionMiddleware(RequestDelegate next)
        {
            _next = next;
            _logger = Serilog.Log.ForContext<ExceptionMiddleware>();
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (NotFoundExceptions ex)
            {
                _logger.Warning("Not Found: {Message} | Path: {Path}",
                                    ex.Message, context.Request.Path);
                await HandleExceptionAsync(context, ex, StatusCodes.Status404NotFound);
            }
            catch (BadRequestExceptions ex)
            {
                _logger.Warning("Bad Request: {Message} | Path: {Path}",
                                    ex.Message, context.Request.Path);

                await HandleExceptionAsync(context, ex, StatusCodes.Status400BadRequest);
            }
            catch (ValidationExceptions ex)
            {
                _logger.Warning("Validation Error: {Message} | Path: {Path}",
                                    ex.Message, context.Request.Path);

                await HandleExceptionAsync(context, ex, StatusCodes.Status422UnprocessableEntity);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Unhandled Exception: {Message} | Path: {Path}",
                                    ex.Message, context.Request.Path);

                await HandleExceptionAsync(context, ex, StatusCodes.Status500InternalServerError);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception ex, int statusCode)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = statusCode;
            
            var errorResponse = ApiResponse<object>.FailureResult(ex.Message);

            await context.Response.WriteAsJsonAsync(errorResponse);
        }
    }
}
