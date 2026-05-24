using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace MinhaApi.Infrastructure.Data
{
    // caso ocorrer o erro para criar às migrations via, podemos criar a seguinte classe e depois rodamos os seguintes comandos novamente:
    // dotnet ef migrations add InitialCreate -> Ele criar o pacote chamada "Migrations" que contém os arquivos que dizem ao EF Core como criar uma tabela Produtos.
    // dotnet ef database update // Esse comando aplica a migration e cria o banco.
    public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();

            optionsBuilder.UseSqlite("Data Source=produtos.db");

            return new AppDbContext(optionsBuilder.Options);
        }
    }
}

/*
    O que é migration?

    Migration é um histórico de alterações do banco.

    Pense assim:

        Classe Produto mudou
                ↓
        Migration registra essa mudança
                ↓
        database update aplica no banco

    Exemplo:

    Se amanhã você adicionar uma propriedade:

        public string Categoria { get; set; } = string.Empty;

    Você criaria outra migration:

        dotnet ef migrations add AddCategoriaProduto
        dotnet ef database update

    O EF Core criaria a nova coluna no banco.
*/