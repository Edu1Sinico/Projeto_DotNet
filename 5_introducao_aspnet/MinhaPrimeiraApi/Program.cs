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
using MinhaPrimeiraApi.Data;

// Criar o construtor da aplicação. É onde começamos a configurar a API.
using MinhaPrimeiraApi.Repositories;
using MinhaPrimeiraApi.Services;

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


if (app.Environment.IsDevelopment())
{
    // Ativa a documentação visual da API no navegador.
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Redireciona requisições HTTP para HTTPS
app.UseHttpsRedirection();

// Ativa o middleware de autorização
app.UseAuthorization();

// Mapeia os Controllers, ou seja, permite que as rotas dos controllers funcionem.
app.MapControllers();

// Inicia a aplicação.
app.Run();
