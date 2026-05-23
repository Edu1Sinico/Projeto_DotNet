using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MinhaPrimeiraApi.Models;

namespace MinhaPrimeiraApi.Repositories
{
    public class ProdutoRepository : IProdutoRepository
    {
        // Armazenando os dados em uma lista temporária simples na memória.
        // Aqui estamos simulando um banco de dados usando uma lista
        private static List<Produto> produtos = new List<Produto>
        {
            new Produto { Id = 1, Nome = "Notebook", Preco = 3500, Estoque = 10},
            new Produto { Id = 2, Nome = "Mouse", Preco = 80, Estoque = 50 },
            new Produto { Id = 3, Nome = "Teclado", Preco = 150, Estoque = 30}
        };

        // Retorna todos os produtos
        public List<Produto> ObterTodos()
        {
            return produtos.ToList(); // Usei ToList() para retornar uma cópia da lista, em vez de expor diretamente a lista original.
        }

        // Busca um produto pelo Id
        public Produto? ObterPorId(int id)
        {
            return produtos.FirstOrDefault(p => p.Id == id);
        }

        // Busca produtos cujo nome contenha o texto informado
        public List<Produto> BuscarPorNome(string nome)
        {
            return produtos
                .Where(p => p.Nome.Contains(nome, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        // Adiciona um produto na lista
        public void Adicionar(Produto produto)
        {
            produtos.Add(produto);
        }

        // Atualiza os dados de um produto já existente
        public void Atualizar(Produto produtoAtualizado)
        {
            var produto = ObterPorId(produtoAtualizado.Id);

            if (produto == null)
                return;

            produto.Nome = produtoAtualizado.Nome;
            produto.Preco = produtoAtualizado.Preco;
            produto.Estoque = produtoAtualizado.Estoque;
        }

        // Remove o produto e retorna: true -> removeu | false -> não encontrou
        public bool Remover(int id)
        {
            var produto = ObterPorId(id);

            if (produto == null)
                return false;

            produtos.Remove(produto);
            return true;
        }

        // Gera o próximo ID com base no maior ID já existente.        
        public int GerarProximoId()
        {
            return produtos.Any() ? produtos.Max(p => p.Id) + 1 : 1;
        }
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