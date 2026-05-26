using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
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

            return categorias.Select(p => MapearParaDTO(p)).ToList();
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
                Nome = dto.Nome,
            };

            _categoriaRepository.Adicionar(categoria);

            return MapearParaDTO(categoria);
        }

        public CategoriaDTO? Atualizar(int id, UpdateCategoriaDTO dto)
        {
            var categoria = _categoriaRepository.ObterPorId(id);

            if (categoria == null)
                return null;

            categoria.Nome = dto.Nome;

            _categoriaRepository.Atualizar(categoria);

            return MapearParaDTO(categoria);
        }

        public bool Remover(int id)
        {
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