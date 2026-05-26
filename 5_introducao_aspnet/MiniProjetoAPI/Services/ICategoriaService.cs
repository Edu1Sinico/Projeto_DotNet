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