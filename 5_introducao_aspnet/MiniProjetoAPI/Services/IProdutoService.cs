using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MiniProjetoAPI.DTOs;

namespace MiniProjetoAPI.Services
{
    public interface IProdutoService
    {
        List<ProdutoDTO> ObterTodos();
        ProdutoDTO? ObterPorId(int id);
        List<ProdutoDTO> BuscarPorNome(string nome);
        List<ProdutoDTO> BuscarPorCategoria(int id);
        List<ProdutoDTO> ObterProdutosComEstoqueBaixo();
        ProdutoDTO Criar(CreateProdutoDTO dto);
        ProdutoDTO? Atualizar(int id, UpdateProdutoDTO dto);
        bool Remover(int id);
    }
}