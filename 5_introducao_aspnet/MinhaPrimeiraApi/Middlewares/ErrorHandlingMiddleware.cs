using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;

namespace MinhaPrimeiraApi.Middlewares
{
    public class ErrorHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IWebHostEnvironment _environment;

        public ErrorHandlingMiddleware(RequestDelegate next, IWebHostEnvironment environment)
        {
            _next = next;
            _environment = environment;
        }

        // Esse método é chamado quando a requisição passa pelo middleware
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await TratarErroAsync(context, ex);
            }
        }

        private async Task TratarErroAsync(HttpContext context, Exception ex)
        {
            context.Response.ContentType = "application/json"; // ContentType é a resposta esperada, nessa caso, é um arquivo JSON
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError; // Armazena o status code, nesse caso, o erro 500.

            // Retorna uma resposta para o cliente caso de algum erro
            var resposta = new
            {
                sucesso = false,
                mensagem = "Erro interno do servidor.",
                detalhe = _environment.IsDevelopment() ? ex.Message : null
            };

            var json = JsonSerializer.Serialize(resposta); // Transforma a resposta para um arquivo "JSON"

            await context.Response.WriteAsync(json); // Aguarda até que o erro ocorra e envia a resposta para o cliente
        }
    }
}