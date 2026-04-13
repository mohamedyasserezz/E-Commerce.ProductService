namespace ProductMicroService.Api.Middlewares
{
    // You may need to install the Microsoft.AspNetCore.Http.Abstractions package into your project
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;

        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(HttpContext httpContext)
        {
            try
            {
                await _next(httpContext);
            }
            catch (Exception ex)
            {

                // Log the exception details
                _logger.LogError($"{ex.GetType().ToString()}: {ex.Message}");


                if (ex.InnerException is not null)
                {
                    // Log inner exception details if available
                    _logger.LogError($"Inner Exception: {ex.InnerException.GetType().ToString()}: {ex.InnerException.Message}");
                }


                // Set the response status code to 500 (Internal Server Error)
                httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;



                // Return a JSON response with the error message and exception type
                await httpContext.Response.WriteAsJsonAsync(
                    new
                    {
                        Message = ex.Message,
                        Type = ex.GetType().ToString()
                    });


            }


        }
    }

    // Extension method used to add the middleware to the HTTP request pipeline.
    public static class MiddlewareExtensions
    {
        public static IApplicationBuilder UseExceptionHandligMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<ExceptionHandlingMiddleware>();
        }
    }
}
