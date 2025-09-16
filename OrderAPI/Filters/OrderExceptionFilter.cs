using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Hosting;
using OrderAPI.Controllers;

namespace OrderAPI.Filters
{
    public class OrderExceptionFilter : IExceptionFilter
    {
        private readonly IHostEnvironment _hostEnvironment;
        private readonly ILogger _logger;
        public OrderExceptionFilter(IHostEnvironment hostEnvironment, ILogger<OrderExceptionFilter> logger)
        {
            _hostEnvironment = hostEnvironment;
            _logger = logger;
        }


        public void OnException(ExceptionContext context)
        {
            _logger.LogError("Get Error at {DT}: :{1}", DateTime.UtcNow.ToLongTimeString(), context.Exception.ToString());
            if (!_hostEnvironment.IsDevelopment())
            {
                // Don't display exception details unless running in Development.
                return;
            }

            context.Result = new ContentResult
            {
                Content = context.Exception.ToString()
            };
        }
    }
}
