using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MiniProjetoAPI.Data;
using MiniProjetoAPI.Entities;

namespace MiniProjetoAPI.Repositories
{
    public class CategoriaRepository : ICategoriaRepository
    {
        private readonly AppDbContext _context;

        public CategoriaRepository(AppDbContext context)
        {
            _context = context;
        }

        public List<Categoria> ObterTodos()
        {
            return _context.Categorias.ToList();
        }

        public Categoria? ObterPorId(int id)
        {
            return _context.Categorias.FirstOrDefault(p => p.Id == id);
        }

        public void Adicionar(Categoria categoria)
        {
            _context.Categorias.Add(categoria);
            _context.SaveChanges();
        }

        public void Atualizar(Categoria categoriaAtualizada)
        {
            _context.Categorias.Update(categoriaAtualizada);
            _context.SaveChanges();
        }

        public bool Remover(int id)
        {
            var categoria = ObterPorId(id);

            if (categoria == null)
                return false;

            _context.Categorias.Remove(categoria);
            _context.SaveChanges();

            return true;
        }
    }
}