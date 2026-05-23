using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MinhaPrimeiraApi.Middlewares
{
    public class RequestLoggingMiddleware
    {
        // Representa o próximo middleware do pipeline
        private readonly RequestDelegate _next;

        // O ASP.NET Core injeta automaticamente o próximo middleware no construtor
        public RequestLoggingMiddleware(RequestDelegate next)
        {
            _next = next;
        }
        
        // Esse método é chamado quando a requisição passa pelo middleware
        public async Task InvokeAsync(HttpContext context)
        {
            Console.WriteLine($"Requisição recebida: {context.Request.Method} {context.Request.Path}");
            // {context.Request.Method} Pega o método HTTP da requisição (GET,POST,PUT,DELETE)
            // {context.Request.Path} Pega o caminho acessado: /api/produtos; /api/produtos/1; /swagger

            // Envia a requisição para o próximo middleware.
            await _next(context);
            // Essa é uma das partes mais importantes.
            // O next() manda a requisição para o próximo middleware do pipeline
            // Sem await next(), a requisição pararia ali e nunca chegaria no Controller

            Console.WriteLine($"Respota enviada: {context.Response.StatusCode}");
            // {context.Response.StatusCode} Pega o status code da resposta: 200, 201, 204, 404, 500, ...
        }
    }
}