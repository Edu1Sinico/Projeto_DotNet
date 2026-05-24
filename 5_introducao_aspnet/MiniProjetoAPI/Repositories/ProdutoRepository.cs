using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MiniProjetoAPI.Entities;

namespace MiniProjetoAPI.Repositories
{
    public class ProdutoRepository : IProdutoRepository
    {
        public void Adicionar(Produto produto)
        {
            throw new NotImplementedException();
        }

        public void Atualizar(Produto produtoAtualizado)
        {
            throw new NotImplementedException();
        }

        public List<Produto> BuscarPorNome(string nome)
        {
            throw new NotImplementedException();
        }

        public Produto? ObterPorId(int id)
        {
            throw new NotImplementedException();
        }

        public List<Produto> ObterTodos()
        {
            throw new NotImplementedException();
        }

        public bool Remover(int id)
        {
            throw new NotImplementedException();
        }
    }
}