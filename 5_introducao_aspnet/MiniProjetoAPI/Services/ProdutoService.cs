using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MiniProjetoAPI.DTOs;
using MiniProjetoAPI.Entities;
using MiniProjetoAPI.Repositories;

namespace MiniProjetoAPI.Services
{
    public class ProdutoService : IProdutoService
    {

        private readonly IProdutoRepository _produtoRepository;

        public ProdutoService(IProdutoRepository produtoRepository)
        {
            _produtoRepository = produtoRepository;
        }

        public List<ProdutoDTO> ObterTodos()
        {
            var produtos = _produtoRepository.ObterTodos();

            return produtos.Select(p => MapearParaDTO(p)).ToList();
        }

        public ProdutoDTO? ObterPorId(int id)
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

        public List<ProdutoDTO> BuscarPorCategoria(int id)
        {
            var produtos = _produtoRepository.BuscarPorCategoria(id);

            return produtos.Select(p => MapearParaDTO(p)).ToList();
        }

        public List<ProdutoDTO> ObterProdutosComEstoqueBaixo()
        {
            var produtos = _produtoRepository.ObterTodos()
                .Where(p => p.Estoque < 10)
                .ToList();

            return produtos.Select(p => MapearParaDTO(p)).ToList();
        }

        public ProdutoDTO Criar(CreateProdutoDTO dto)
        {
            var produto = new Produto
            {
                Nome = dto.Nome,
                Preco = dto.Preco,
                Estoque = dto.Estoque,
                CategoriaId = dto.CategoriaId
            };

            _produtoRepository.Adicionar(produto);

            return MapearParaDTO(produto);
        }

        public ProdutoDTO? Atualizar(int id, UpdateProdutoDTO dto)
        {
            var produto = _produtoRepository.ObterPorId(id);

            if (produto == null)
                return null;

            produto.Nome = dto.Nome;
            produto.Preco = dto.Preco;
            produto.Estoque = dto.Estoque;
            produto.CategoriaId = dto.CategoriaId;

            _produtoRepository.Atualizar(produto);

            return MapearParaDTO(produto);
        }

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
                Estoque = produto.Estoque,
                CategoriaId = produto.CategoriaId
            };
        }
    }
}