using FluentValidation;
using System.Net;
using System.Text.Json;

namespace PlanosSaude.API.Middlewares
{
    public class ManipuladorDeErrosMiddleware(RequestDelegate next, ILogger<ManipuladorDeErrosMiddleware> logger)
    {
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await next(context);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Erro não tratado: {Mensagem}", ex.Message);
                await TratarExcecaoAsync(context, ex);
            }
        }

        private static async Task TratarExcecaoAsync(HttpContext context, Exception ex)
        {
            context.Response.ContentType = "application/json";

            var (statusCode, mensagem) = ex switch
            {
                ValidationException validacao => (HttpStatusCode.BadRequest, string.Join(", ", validacao.Errors.Select(e => e.ErrorMessage))),
                KeyNotFoundException => (HttpStatusCode.NotFound, ex.Message),
                InvalidOperationException => (HttpStatusCode.BadRequest, ex.Message),
                _ => (HttpStatusCode.InternalServerError, "Ocorreu um erro interno. Por favor, tente novamente.")
            };

            context.Response.StatusCode = (int)statusCode;

            var resposta = new
            {
                Mensagem = mensagem,
                DataHora = TimeZoneInfo.ConvertTimeFromUtc(
                    DateTime.UtcNow,
                    TimeZoneInfo.FindSystemTimeZoneById("E. South America Standard Time"))
            };

            await context.Response.WriteAsync(JsonSerializer.Serialize(resposta, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            }));
        }
    }
}