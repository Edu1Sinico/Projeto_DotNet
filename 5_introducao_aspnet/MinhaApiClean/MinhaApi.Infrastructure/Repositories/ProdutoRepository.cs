using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MinhaApi.Application.Interfaces;
using MinhaApi.Domain.Entities;
using MinhaApi.Infrastructure.Data;

namespace MinhaApi.Infrastructure.Repositories
{
    public class ProdutoRepository : IProdutoRepository
    {

        private readonly AppDbContext _context;

        public ProdutoRepository(AppDbContext context)
        {
            _context = context;
        }

        // Retorna todos os produtos
        public List<Produto> ObterTodos()
        {
            return _context.Produtos.ToList(); // Usei ToList() para retornar uma cópia da lista, em vez de expor diretamente a lista original.
        }

        // Busca um produto pelo Id
        public Produto? ObterPorId(int id)
        {
            return _context.Produtos.FirstOrDefault(p => p.Id == id);
        }

        // Busca produtos cujo nome contenha o texto informado
        public List<Produto> BuscarPorNome(string nome)
        {
            return _context.Produtos
                .Where(p => p.Nome.Contains(nome))
                .ToList();
        }

        // Adiciona um produto na lista
        public void Adicionar(Produto produto)
        {
            _context.Produtos.Add(produto);
            _context.SaveChanges();
        }

        // Atualiza os dados de um produto já existente
        public void Atualizar(Produto produtoAtualizado)
        {
            _context.Produtos.Update(produtoAtualizado);
            _context.SaveChanges();
        }

        // Remove o produto e retorna: true -> removeu | false -> não encontrou
        public bool Remover(int id)
        {
            var produto = ObterPorId(id);

            if (produto == null)
                return false;

            _context.Produtos.Remove(produto);
            _context.SaveChanges();

            return true;
        }

        /* 
            Atenção ao método GerarProximoId!

            Agora temos uma mudança importante.

            Antes, como usávamos lista em memória, nós mesmos gerávamos o Id:

                produto.Id = _produtoRepository.GerarProximoId();
            
            Com banco de dados, o ideal é o próprio banco gerar o Id.

            Então o método GerarProximoId() não será mais necessário.

            Mas como ele ainda existe na interface, deixei temporariamente assim:

                public int GerarProximoId()
                {
                    return 0;
                }

        */
    }
}

/*
    Fluxo da aplicação:

        Cliente
           ↓
        ProdutosController
           ↓
        ProdutoService
           ↓
        ProdutoRepository
           ↓
        Lista em memória
    
    Resumo da etapa:

        1. Repository é responsável pelo acesso aos dados.
        2. Service não deve armazenar diretamente os dados.
        3. Controller não deve saber detalhes de armazenamento.
        4. O fluxo ideal começa a ficar:   
            Controller → Service → Repository.
        5. Repository prepara o projeto para usar banco de dados futuramente.
        6. Dependency Injection também pode ser usada para injetar Repository no Service.
*/