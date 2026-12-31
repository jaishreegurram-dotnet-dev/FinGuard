using System;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace FinGuard.API.Controllers;

[ApiController]
[Route("error")]
public class ErrorController : ControllerBase
{
    private readonly ILogger<ErrorController> _logger;
    public ErrorController(ILogger<ErrorController> logger)
    {
        _logger = logger;
    }

        [Route("")]
        public IActionResult HandleError()
        {
            var exceptionFeature = HttpContext.Features.Get<IExceptionHandlerPathFeature>();

            if (exceptionFeature?.Error is not null)
            {
                _logger.LogError(exceptionFeature.Error, "An unhandled exception occurred.");
            }

            return Problem(
                detail: exceptionFeature?.Error.Message,
                title: "An error occurred while processing your request.",
                statusCode: 500);
        }

        [HttpGet]
        public IActionResult TestException()
        {
            throw new Exception("Testing global exception handling.");
        }
    
}
