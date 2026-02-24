using System.Net;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace Metaflux.Api.Middlewares;

public sealed class MiddlewareExcecoes
{
    private readonly RequestDelegate _next;
    private readonly ILogger<MiddlewareExcecoes> _logger;

    public MiddlewareExcecoes(RequestDelegate next, ILogger<MiddlewareExcecoes> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (ValidationException ex)
        {
            await EscreverProblemaAsync(context, (int)HttpStatusCode.BadRequest, "Validacao", ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro nao tratado");
            await EscreverProblemaAsync(context, (int)HttpStatusCode.InternalServerError, "ErroInterno", "Ocorreu um erro inesperado.");
        }
    }

    private static async Task EscreverProblemaAsync(HttpContext context, int statusCode, string titulo, string detalhe)
    {
        context.Response.StatusCode = statusCode;

        var problema = new ProblemDetails
        {
            Title = titulo,
            Detail = detalhe,
            Status = statusCode,
            Instance = context.Request.Path
        };

        await context.Response.WriteAsJsonAsync(problema);
    }
}
