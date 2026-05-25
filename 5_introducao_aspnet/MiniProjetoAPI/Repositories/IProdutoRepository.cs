using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MiniProjetoAPI.Entities;

namespace MiniProjetoAPI.Repositories
{
    public interface IProdutoRepository
    {
        List<Produto> ObterTodos();
        Produto? ObterPorId(int id);
        List<Produto> BuscarPorNome(string nome);
        List<Produto> BuscarPorCategoria(int id);
        void Adicionar(Produto produto);
        void Atualizar(Produto produtoAtualizado);
        bool Remover(int id);
    }
}