using MiniProjetoAPI.DTOs;
using MiniProjetoAPI.Entities;
using MiniProjetoAPI.Repositories;

namespace MiniProjetoAPI.Services
{
    public class CategoriaService : ICategoriaService
    {

        private readonly ICategoriaRepository _categoriaRepository;

        public CategoriaService(ICategoriaRepository categoriaRepository)
        {
            _categoriaRepository = categoriaRepository;
        }

        public List<CategoriaDTO> ObterTodos()
        {
            var categorias = _categoriaRepository.ObterTodos();

            return categorias.Select(c => MapearParaDTO(c)).ToList();
        }

        public CategoriaDTO? ObterPorId(int id)
        {
            var categoria = _categoriaRepository.ObterPorId(id);

            if (categoria == null)
                return null;

            return MapearParaDTO(categoria);
        }

        public CategoriaDTO Criar(CreateCategoriaDTO dto)
        {
            var categoria = new Categoria
            {
                Nome = dto.Nome.Trim()
            };

            _categoriaRepository.Adicionar(categoria);

            return MapearParaDTO(categoria);
        }

        public CategoriaDTO? Atualizar(int id, UpdateCategoriaDTO dto)
        {
            var categoria = _categoriaRepository.ObterPorId(id);

            if (categoria == null)
                return null;

            categoria.Nome = dto.Nome.Trim();

            _categoriaRepository.Atualizar(categoria);

            return MapearParaDTO(categoria);
        }

        public bool Remover(int id)
        {
            var categoria = _categoriaRepository.ObterPorId(id);

            if (categoria == null)
                return false;

            if (categoria.Produtos.Any())
                throw new InvalidOperationException("Não é possível remover uma categoria com produtos vinculados.");

            return _categoriaRepository.Remover(id);
        }

        private CategoriaDTO MapearParaDTO(Categoria categoria)
        {
            return new CategoriaDTO
            {
                Id = categoria.Id,
                Nome = categoria.Nome
            };
        }
    }
}