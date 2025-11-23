using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Options;

namespace GlobalNet2.Utils;

public class ApiKeyAuthFilter : IAsyncActionFilter
{
    private readonly ApiKeySettings _settings;
    private readonly ILogger<ApiKeyAuthFilter> _logger;

    public ApiKeyAuthFilter(IOptions<ApiKeySettings> options, ILogger<ApiKeyAuthFilter> logger)
    {
        _settings = options.Value;
        _logger = logger;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        if (string.IsNullOrWhiteSpace(_settings.Key))
        {
            _logger.LogError("API Key configuration is missing.");
            context.Result = new StatusCodeResult(StatusCodes.Status500InternalServerError);
            return;
        }

        var headerName = _settings.EffectiveHeaderName;

        if (!context.HttpContext.Request.Headers.TryGetValue(headerName, out var providedApiKey))
        {
            context.Result = new UnauthorizedObjectResult(new { mensagem = "API Key ausente." });
            return;
        }

        if (!string.Equals(providedApiKey, _settings.Key, StringComparison.Ordinal))
        {
            context.Result = new UnauthorizedObjectResult(new { mensagem = "API Key invalida." });
            return;
        }

        await next();
    }
}
