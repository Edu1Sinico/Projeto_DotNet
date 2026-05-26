using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MiniProjetoAPI.DTOs;
using MiniProjetoAPI.Entities;
using MiniProjetoAPI.Services;

namespace MiniProjetoAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProdutosController : ControllerBase
    {
        private readonly IProdutoService _produtoService;
        public ProdutoController(IProdutoService produtoService)
        {
            _produtoService = produtoService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var produtos = _produtoService.ObterTodos();

            return Ok(produtos);
        }

        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            var produto = _produtoService.ObterPorId(id);

            if (produto == null)
                return NotFound("Produto não encontrado.");

            return Ok(produto);
        }

        [HttpGet("buscar")]
        public IActionResult GetByName([FromQuery] string nome) // Aqui usamos [FromQuery], ou seja, o valor vem da query string: (/api/produtos/buscar?nome=mouse)
        {
            var produtos = _produtoService.BuscarPorNome(nome);

            return Ok(produtos);
        }

        [HttpGet("categoria/{id:int}")]
        public IActionResult GetByCategory(int categoriaId)
        {
            var produtos = _produtoService.BuscarPorCategoria(categoriaId);

            return Ok(produtos);
        }

        [HttpGet("estoque-baixo")]
        public IActionResult GetLowStock()
        {
            var produtos = _produtoService.ObterProdutosComEstoqueBaixo();

            return Ok(produtos);
        }

        [HttpPost]
        public IActionResult Create(CreateProdutoDTO dto)
        {
            var produto = _produtoService.Criar(dto);

            return CreatedAtAction(nameof(GetById), new { id = produto.Id }, produto); // Retorna o produto criado de acordo com o seu ID (Reutilizando o método GetById)
        }

        [HttpPut("{id:int}")]
        public IActionResult Update(int id, UpdateProdutoDTO dto)
        {
            var produto = _produtoService.Atualizar(id, dto);

            if (produto == null)
                return NotFound("Produto não encontrado");

            return Ok(produto);
        }

        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            var removido = _produtoService.Remover(id);

            if (!removido)
                return NotFound("Produto não encontrado.");

            return NoContent();
        }
    }
}