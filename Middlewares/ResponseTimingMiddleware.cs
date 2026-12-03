using System.Diagnostics;
using API_de_Gestão_de_Usuários.Responses;
using API_de_Gestão_de_Usuários.Services;

namespace API_de_Gestão_de_Usuários.Middlewares;

public sealed class ResponseTimingMiddleware
{
    public const string StopwatchItemKey = ApiResponseFactory.StopwatchItemKey;

    private readonly RequestDelegate _next;
    private readonly ILogger<ResponseTimingMiddleware> _logger;

    public ResponseTimingMiddleware(RequestDelegate next, ILogger<ResponseTimingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();
        context.Items[StopwatchItemKey] = stopwatch;

        try
        {
            await _next(context);
        }
        catch (UsuarioValidationException exception)
        {
            await EscreverErro(context, StatusCodes.Status400BadRequest, "entrada_invalida", exception.Message);
        }
        catch (EmailDuplicadoException exception)
        {
            await EscreverErro(context, StatusCodes.Status409Conflict, "email_duplicado", exception.Message);
        }
        catch (UsuarioNaoEncontradoException)
        {
            await EscreverErro(context, StatusCodes.Status404NotFound, "usuario_nao_encontrado", "O usuário informado não foi encontrado.");
        }
        catch (BadHttpRequestException)
        {
            await EscreverErro(context, StatusCodes.Status400BadRequest, "entrada_invalida", "A requisição contém dados inválidos.");
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Erro inesperado ao processar {Metodo} {Rota}", context.Request.Method, context.Request.Path);
            await EscreverErro(context, StatusCodes.Status500InternalServerError, "erro_interno", "Ocorreu um erro interno ao processar a solicitação.");
        }
        finally
        {
            stopwatch.Stop();
            _logger.LogInformation(
                "Requisição {Metodo} {Rota} concluída com status {StatusCode} em {DuracaoMs} ms",
                context.Request.Method,
                context.Request.Path,
                context.Response.StatusCode,
                stopwatch.ElapsedMilliseconds);
        }
    }

    private static async Task EscreverErro(HttpContext context, int statusCode, string codigo, string mensagem)
    {
        if (context.Response.HasStarted)
        {
            return;
        }

        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json; charset=utf-8";

        var resposta = ApiResponseFactory.Create(context, new ApiError(codigo, mensagem));
        await context.Response.WriteAsJsonAsync(resposta, context.RequestAborted);
    }
}
