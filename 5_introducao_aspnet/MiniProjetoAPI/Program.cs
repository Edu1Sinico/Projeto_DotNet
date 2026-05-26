// Pacotes para criação do banco de dados
using Microsoft.EntityFrameworkCore;
using MiniProjetoAPI.Data;
using MiniProjetoAPI.Repositories;
using MiniProjetoAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// Ativa o uso dos Controllers.
builder.Services.AddControllers();

// Avisando o Program.cs que existe um novo service (ProdutoService).
builder.Services.AddScoped<IProdutoService, ProdutoService>(); // Isso registra o IProdutoService no container de Dependency Injection.
builder.Services.AddScoped<IProdutoRepository, ProdutoRepository>(); // Isso registra o IProdutoRepository no container de Dependency Injection.
builder.Services.AddScoped<ICategoriaService, CategoriaService>();
builder.Services.AddScoped<ICategoriaRepository, CategoriaRepository>();


// Registrando o AppDbContext:
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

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