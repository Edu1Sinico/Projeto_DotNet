using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MiniProjetoAPI.DTOs;

namespace MiniProjetoAPI.Services
{
    public interface ICategoriaService
    {
        List<CategoriaDTO> ObterTodos();
        CategoriaDTO? ObterPorId(int id);
        CategoriaDTO Criar(CreateCategoriaDTO dto);
        CategoriaDTO? Atualizar(int id, UpdateCategoriaDTO dto);
        bool Remover(int id);
    }
}