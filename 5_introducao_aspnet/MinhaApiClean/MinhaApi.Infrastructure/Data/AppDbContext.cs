using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MinhaApi.Domain.Entities;

namespace MinhaApi.Infrastructure.Data
{
    // O AppDbContext representa o banco de dados dentro da aplicação (ponte entre o C# e o banco)
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Produto> Produtos { get; set; } // Representa a tabela de produtos
    }
}

/*
    Resumo da etapa:

    EF Core é um ORM.

        1. DbContext representa o banco dentro da aplicação.
        2. DbSet representa uma tabela.
        3. Migration registra mudanças estruturais no banco.
        4. database update aplica as migrations.
        5. Repository passou a usar AppDbContext em vez de lista em memória.
        6. O banco agora gera o Id automaticamente.
        7. Os dados ficam persistidos mesmo após reiniciar a API.

    Fluxo final da etapa:

        Controller
          ↓
        Service
          ↓
        Repository
          ↓
        AppDbContext
          ↓
        SQLite
*/