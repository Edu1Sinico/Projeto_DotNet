using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MinhaPrimeiraApi.DTOs;
using MinhaPrimeiraApi.Models;

namespace MinhaPrimeiraApi.Services
{
    public class ProdutoService
    {
        // Armazenando os dados em uma lista temporária simples na memória.
        // Aqui estamos simulando um banco de dados usando uma lista
        // Agora a lista saiu do Controller e foi para o Service:
        private static List<Produto> produtos = new List<Produto>
        {
            new Produto { Id = 1, Nome = "Notebook", Preco = 3500, Estoque = 10},
            new Produto { Id = 2, Nome = "Mouse", Preco = 80, Estoque = 50 },
            new Produto { Id = 3, Nome = "Teclado", Preco = 150, Estoque = 30}
        }; // Isso significa que o Controller não precisa mais saber onde os produtos estão guardados.

        // Método de obter todos os dados
        public List<ProdutoDTO> ObterTodos()
        {
            return produtos.Select(p => MapearParaDTO(p)).ToList();
        } // Esse método retorna todos os produtos convertidos para ProdutoDTO.

        // Método de obter dados por Id
        public ProdutoDTO? ObterPorId(int id) // O ? indica que esse método pode retornar um ProdutoDTO ou null (Isso é importante porque talvez o produto não exista)
        {
            var produto = produtos.FirstOrDefault(p => p.Id == id);

            if (produto == null)
                return null;

            return MapearParaDTO(produto);
        }


        public List<ProdutoDTO> BuscarPorNome(string nome)
        {
            return produtos
                .Where(p => p.Nome.Contains(nome, StringComparison.OrdinalIgnoreCase))
                .Select(p => MapearParaDTO(p))
                .ToList();
        }

        // -----------------------------------------------------------------
        // Desafio: Listar o estoque abaixo de 10
        public List<ProdutoDTO> ObterProdutosComEstoqueBaixo()
        {
            return produtos
                .Where(p => p.Estoque < 10)
                .Select(p => MapearParaDTO(p))
                .ToList();
        }
        // -----------------------------------------------------------------


        // Método para criar produtos
        // Recebe um DTO de entrada, cria uma entidade Produto, adiciona na lista e retorna um DTO de saída.
        public ProdutoDTO Criar(CreateProdutoDTO dto)
        {
            // Antes, o cliente poderia enviar o ID. Agora, o cliente não envia mais o ID.
            var produto = new Produto
            {
                Id = produtos.Any() ? produtos.Max(p => p.Id) + 1 : 1, // Atribui automaticamente o ID (se não tiver nenhum, ele coloca 1, caso contrário, ele soma +1 a partir do último id encontrado).
                Nome = dto.Nome, // Atribui para a entidade produto via os dados recebido pela DTO validada do cliente.
                Preco = dto.Preco, // Atribui para a entidade produto via os dados recebido pela DTO validada do cliente.
                Estoque = dto.Estoque // Atribui para a entidade produto via os dados recebido pela DTO validada do cliente.
            };

            produtos.Add(produto);

            return MapearParaDTO(produto);

            // Fluxo do método: CreateProdutoDTO → Produto → ProdutoDTO
        }

        // Método de atualizar produtos
        public ProdutoDTO? Atualizar(int id, UpdateProdutoDTO dto)
        {
            // Procura por ID
            var produto = produtos.FirstOrDefault(p => p.Id == id);

            // Se não exisitr, retorna null.
            if (produto == null)
                return null;

            // Se existir, atualiza os dados e retorna o produto atualizado.
            produto.Nome = dto.Nome;
            produto.Preco = dto.Preco;
            produto.Estoque = dto.Estoque;

            return MapearParaDTO(produto);
        }

        // Método de remover produtos
        public bool Remover(int id)
        {
            var produto = produtos.FirstOrDefault(p => p.Id == id);

            // Retorna false se não removeu
            if (produto == null)
                return false;

            // Retorna true se removeu
            produtos.Remove(produto);
            return true;

            // Isso facilita o Controller decidir se deve responder 204 No Content ou 404 Not Found.
        }

        // Método para mapeamento dos dados da entidade para DTO
        private ProdutoDTO MapearParaDTO(Produto produto)
        {
            return new ProdutoDTO
            {
                Id = produto.Id,
                Nome = produto.Nome,
                Preco = produto.Preco,
                Estoque = produto.Estoque
            };
        }
    }
}

/*
    Resumo da etapa

        1. Service separa a lógica do Controller.
        2. Controller deve ser mais simples.
        3. Service contém operações da aplicação.
        4. Dependency Injection permite injetar o Service no Controller.
        5. AddScoped registra o Service no container de DI.
        6. O Controller não cria ProdutoService com new.
        7. A aplicação começa a ficar mais parecida com uma arquitetura em camadas.
*/