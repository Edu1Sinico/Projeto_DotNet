/* O program.cs é o ponto de entrada para a aplicação.

Ele configura:
• serviços;
• Swagger;
• middlewares;
• rotas;
• execução da API.

*/

// Pacotes para criação do banco de dados
using Microsoft.EntityFrameworkCore;
using MinhaApi.Infrastructure.Data;

// Criar o construtor da aplicação. É onde começamos a configurar a API.
using MinhaApi.Application.Interfaces;
using MinhaApi.Application.Services;
using MinhaApi.Infrastructure.Repositories;

// Utilizando os Middleswares que nós criamos
using MinhaApi.API.Middlewares;



var builder = WebApplication.CreateBuilder(args);

// Ativa o uso dos Controllers.
builder.Services.AddControllers();

// Avisando o Program.cs que existe um novo service (ProdutoService).
builder.Services.AddScoped<IProdutoService, ProdutoService>(); // Isso registra o IProdutoService no container de Dependency Injection.
builder.Services.AddScoped<IProdutoRepository, ProdutoRepository>(); // Isso registra o IProdutoRepository no container de Dependency Injection.

/*
    Aqui estamos dizendo ao ASP.NET Core:

        Quando alguém pedir IProdutoService, entregue ProdutoService.
        Quando alguém pedir IProdutoRepository, entregue ProdutoRepository.
*/


// Registrando o AppDbContext:
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

/*
    Estamos dizendo ao ASP.NET Core:
        → Registre o AppDbContext no container de Dependency Injection.
        → Quando alguém precisar de AppDbContext, use SQLite.
        → A connection string está no appsettings.json.
*/


/* 
    Nesse caso, estamos usando Scoped.

        Scoped = uma instância por requisição HTTP

    Ou seja:

        Uma requisição chega → ASP.NET cria/fornece ProdutoService
        A requisição termina → escopo acaba

    Para services e repositories em Web APIs, Scoped é muito comum.
*/

// Ativa o suporte ao Swagger, que é a tela usada para testar a API.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Constrói a aplicação com base nas configurações feitas.
var app = builder.Build();

// Middlewares (ordem de pipeline):

// Registrando nossas middlewares criadas

app.UseMiddleware<ErrorHandlingMiddleware>();
// ErrorHandlingMiddleware vem primeiro
// porque ele consegue capturar erros dos próximos middlewares e controllers.

app.UseMiddleware<RequestLoggingMiddleware>();

if (app.Environment.IsDevelopment())
{
    // Ativa a documentação visual da API no navegador.
    app.UseSwagger();
    app.UseSwaggerUI();
}

/*
// Criando nossa middleware que mostra no console cada requisição recebida.
// Aqui estamos criando um middleware inline, ou seja, diretamente no Program.cs
app.Use(async (context,next) =>
{
    Console.WriteLine($"Requisição recebida: {context.Request.Method} {context.Request.Path}");
    // {context.Request.Method} Pega o método HTTP da requisição (GET,POST,PUT,DELETE)
    // {context.Request.Path} Pega o caminho acessado: /api/produtos; /api/produtos/1; /swagger

    await next();
    // Essa é uma das partes mais importantes.
    // O next() manda a requisição para o próximo middleware do pipeline
    // Sem await next(), a requisição pararia ali e nunca chegaria no Controller

    Console.WriteLine($"Respota enviada: {context.Response.StatusCode}");
    // {context.Response.StatusCode} Pega o status code da resposta: 200, 201, 204, 404, 500, ...
});

*/

// Redireciona requisições HTTP para HTTPS
app.UseHttpsRedirection();

// Ativa o middleware de autorização
app.UseAuthorization();

// Mapeia os Controllers, ou seja, permite que as rotas dos controllers funcionem.
app.MapControllers();

// Inicia a aplicação.
app.Run();


/*
    Resumo da etapa de Middlewares:

        1. Middleware é um componente do pipeline HTTP.
        2. A requisição passa por middlewares antes de chegar ao Controller.
        3. A resposta volta pelo pipeline.
        4. A ordem dos middlewares importa.
        5. await next() permite seguir para o próximo middleware.
        6. Sem next(), o middleware pode interromper a requisição.
        7. UseAuthentication vem antes de UseAuthorization.
        8. Middleware pode ser inline no Program.cs ou uma classe separada.
        9. Tratamento global de erros evita repetir try/catch em todos os Controllers.
        10. ErrorHandlingMiddleware captura exceções e retorna 500 padronizado.

    Fluxo atual do sistema:

        Cliente
           ↓
        ErrorHandlingMiddleware
           ↓
        RequestLoggingMiddleware
           ↓
        UseSwagger / UseHttpsRedirection / UseAuthorization
           ↓
        MapControllers
           ↓
        ProdutosController
           ↓
        Service
           ↓
        Repository
           ↓
        Banco SQLite

====================================================================================================

    Estrutura reorganizada:

    Arquiteturalmente:
        API → Application → Domain
        Infrastructure → Application → Domain

    
    Resumo da etapa

    Nesta etapa, você aprendeu:

        1. Clean Architecture separa responsabilidades em camadas.
        2. Domain contém entidades e regras puras.
        3. Application contém DTOs, interfaces e services.
        4. Infrastructure contém banco, DbContext e repositórios concretos.
        5. API contém Controllers, Middlewares, Program.cs e configurações.
        6. A regra principal é: dependências apontam para dentro.
        7. O Domain não depende de nada externo.
        8. A Infrastructure implementa detalhes técnicos.
        9. A API expõe a aplicação para o mundo externo.

        
*/