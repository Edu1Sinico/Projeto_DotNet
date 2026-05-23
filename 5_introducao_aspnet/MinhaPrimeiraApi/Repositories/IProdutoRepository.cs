using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MinhaPrimeiraApi.Models;

namespace MinhaPrimeiraApi.Repositories
{
    public interface IProdutoRepository
    {
        List<Produto> ObterTodos();
        Produto? ObterPorId(int id);
        List<Produto> BuscarPorNome(string nome);
        void Adicionar(Produto produto);
        void Atualizar(Produto produtoAtualizado);
        bool Remover(int id);
        int GerarProximoId();
    }
}