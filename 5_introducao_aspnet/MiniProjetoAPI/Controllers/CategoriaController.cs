using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MiniProjetoAPI.DTOs;
using MiniProjetoAPI.Services;

namespace MiniProjetoAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriaController : Controller
    {
        private readonly ICategoriaService _categoriaService;

        public CategoriaController(CategoriaService categoriaService)
        {
            _categoriaService = categoriaService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var categorias = _categoriaService;

            return Ok(categorias);
        }

        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            var categoria = _categoriaService.ObterPorId(id);

            if (categoria == null)
                return NotFound("Categoria não encontrada.");

            return Ok(categoria);
        }

        [HttpPost]
        public IActionResult Create(CreateCategoriaDTO dto)
        {
            var categoria = _categoriaService.Criar(dto);

            return CreatedAtAction(nameof(GetById), new { id = categoria.Id }, categoria);
        }

        [HttpPut("{id:int}")]
        public IActionResult Update(int id, UpdateCategoriaDTO dto)
        {
            var categoria = _categoriaService.Atualizar(id, dto);

            if (categoria == null)
                return NotFound("Categoria não encontrada.");

            return Ok(categoria);
        }

        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            var removido = _categoriaService.Remover(id);

            if (!removido)
                return NotFound("Categoria não encontrada.");

            return NoContent();
        }
    }
}