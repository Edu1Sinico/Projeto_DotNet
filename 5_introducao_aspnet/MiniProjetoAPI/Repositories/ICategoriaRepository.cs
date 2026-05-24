using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MiniProjetoAPI.Entities;

namespace MiniProjetoAPI.Repositories
{
    public interface ICategoriaRepository
    {
        List<Categoria> ObterTodos();
        Categoria? ObterPorId(int id);
        void Adicionar(Categoria categoria);
        void Atualizar(Categoria categoriaAtualizada);
        bool Remover(int id);
    }
}