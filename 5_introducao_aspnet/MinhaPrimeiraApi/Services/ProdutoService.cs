using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MinhaPrimeiraApi.DTOs;
using MinhaPrimeiraApi.Models;
using MinhaPrimeiraApi.Repositories;

namespace MinhaPrimeiraApi.Services
{
    public class ProdutoService : IProdutoService
    {

        private readonly IProdutoRepository _produtoRepository;

        public ProdutoService(IProdutoRepository produtoRepository)
        {
            _produtoRepository = produtoRepository;
        }

        // Método de obter todos os dados
        public List<ProdutoDTO> ObterTodos()
        {
            var produtos = _produtoRepository.ObterTodos();

            return produtos.Select(p => MapearParaDTO(p)).ToList();
        } // Esse método retorna todos os produtos convertidos para ProdutoDTO.

        // Método de obter dados por Id
        public ProdutoDTO? ObterPorId(int id) // O ? indica que esse método pode retornar um ProdutoDTO ou null (Isso é importante porque talvez o produto não exista)
        {
            var produto = _produtoRepository.ObterPorId(id);
            
            if (produto == null)
                return null;

            return MapearParaDTO(produto);
        }


        public List<ProdutoDTO> BuscarPorNome(string nome)
        {
            var produtos = _produtoRepository.BuscarPorNome(nome);

            return produtos.Select(p => MapearParaDTO(p)).ToList();
        }

        public List<ProdutoDTO> ObterProdutosComEstoqueBaixo()
        {
            var produtos = _produtoRepository.ObterTodos()
                .Where(p => p.Estoque < 10)
                .ToList();

            return produtos.Select(p => MapearParaDTO(p)).ToList();

        }

        // Método para criar produtos
        // Recebe um DTO de entrada, cria uma entidade Produto, adiciona na lista e retorna um DTO de saída.
        public ProdutoDTO Criar(CreateProdutoDTO dto)
        {
            // Antes, o cliente poderia enviar o ID. Agora, o cliente não envia mais o ID.
            var produto = new Produto
            {
                Id = _produtoRepository.GerarProximoId(),
                Nome = dto.Nome, // Atribui para a entidade produto via os dados recebido pela DTO validada do cliente.
                Preco = dto.Preco, // Atribui para a entidade produto via os dados recebido pela DTO validada do cliente.
                Estoque = dto.Estoque // Atribui para a entidade produto via os dados recebido pela DTO validada do cliente.
            };

            _produtoRepository.Adicionar(produto);

            return MapearParaDTO(produto);

            // Fluxo do método: CreateProdutoDTO → Produto → ProdutoDTO
        }

        // Método de atualizar produtos
        public ProdutoDTO? Atualizar(int id, UpdateProdutoDTO dto)
        {
            var produto = _produtoRepository.ObterPorId(id);

            // Se não exisitr, retorna null.
            if (produto == null)
                return null;

            // Se existir, atualiza os dados e retorna o produto atualizado.
            produto.Nome = dto.Nome;
            produto.Preco = dto.Preco;
            produto.Estoque = dto.Estoque;

            _produtoRepository.Atualizar(produto);

            return MapearParaDTO(produto);
        }

        // Método de remover produtos
        public bool Remover(int id)
        {
            return _produtoRepository.Remover(id);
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