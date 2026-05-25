using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MiniProjetoAPI.Data;
using MiniProjetoAPI.Entities;

namespace MiniProjetoAPI.Repositories
{
    public class ProdutoRepository : IProdutoRepository
    {
        private readonly AppDbContext _context;

        public ProdutoRepository(AppDbContext context)
        {
            _context = context;
        }

        public List<Produto> ObterTodos()
        {
            return _context.Produtos.ToList();
        }

        public Produto? ObterPorId(int id)
        {
            return _context.Produtos.FirstOrDefault(p => p.Id == id);
        }

        public List<Produto> BuscarPorNome(string nome)
        {
            return _context.Produtos
                    .Where(p => p.Nome.Contains(nome))
                    .ToList();
        }

        public List<Produto> BuscarPorCategoria(int id)
        {
            return _context.Produtos
                    .Where(p => p.IdCategoria == id)
                    .ToList();
        }

        public void Adicionar(Produto produto)
        {
            _context.Produtos.Add(produto);
            _context.SaveChanges();
        }

        public void Atualizar(Produto produtoAtualizado)
        {
            _context.Produtos.Update(produtoAtualizado);
            _context.SaveChanges();
        }

        public bool Remover(int id)
        {
            var produto = ObterPorId(id);

            if (produto == null)
                return false;

            _context.Produtos.Remove(produto);
            _context.SaveChanges();

            return true;
        }
    }
}