using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MinhaApi.Application.DTOs;
using MinhaApi.Application.Interfaces;

namespace MinhaApi.API.Controllers
{
    [ApiController] // Informa que essa classe é um Controller de API.
    [Route("api/[controller]")] // Define a rota base. Como a classe se chama "ProdutosController", o [controller] vira produtos.
    // Estão, a rota base será: /api/produtos
    public class ProdutosController : Controller
    {
        // Aqui acontece a Depedency Injection:
        private readonly IProdutoService _produtoService; // O Controller agora não depende mais diretamente da classe ProdutoService.

        public ProdutosController(IProdutoService produtoService)
        {
            _produtoService = produtoService;
        }
        // O controller não faz isso: var service = new ProdutoService();
        // Quem cria o service é o ASP.NET Core
        // Mas para isso funcionar, precisamos registrar no Program.cs: builder.Services.AddScoped<ProdutoService>();

        // Requisição HTTP Get para buscar todos os produtos disponiveis (/api/produtos)
        [HttpGet]
        public IActionResult GetAll()
        {
            var produto = _produtoService.ObterTodos();

            return Ok(produto);
        }

        // Requisição HTTP Get para buscar um item específico via ID (/api/produtos/1)
        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            var produto = _produtoService.ObterPorId(id);

            if (produto == null)
                return NotFound("Produto não encontrado.");

            return Ok(produto);
        }

        // -----------------------------------------------------------------
        // Desafio: Listar o estoque abaixo de 10
        [HttpGet("estoque-abaixo")]
        public IActionResult GetLowStock()
        {
            var produtos = _produtoService.ObterProdutosComEstoqueBaixo();

            return Ok(produtos);
        }
        // -----------------------------------------------------------------
        
        [HttpGet("buscar")]
        public IActionResult GetByName([FromQuery] string nome) // Aqui usamos [FromQuery], ou seja, o valor vem da query string: (/api/produtos/buscar?nome=mouse)
        {
            var produtos = _produtoService.BuscarPorNome(nome);

            return Ok(produtos);
        }



        // Método HTTP Post para realizar o cadastro dos itens na lista. (/api/produtos)
        [HttpPost]
        public IActionResult Create(CreateProdutoDTO dto) // Agora, recebe o CreateProdutoDTO dto
        {
            var produto = _produtoService.Criar(dto);

            return CreatedAtAction(nameof(GetById), new { id = produto.Id }, produto);
        }

        // Método HTTP Put para realizar a atualização de um item específico da lista utilizando o ID. (/api/produtos/1)
        [HttpPut("{id:int}")] // O {id:int} indica que essa rota só vai aceitar o ID como inteiro.
        public IActionResult Update(int id, UpdateProdutoDTO dto)
        {
            var produto = _produtoService.Atualizar(id, dto);

            if (produto == null)
                return NotFound("Produto não encontrado.");

            return Ok(produto);
        }

        // Método HTTP Delete para remover o item específico da lista através do ID. (/api/produtos/1)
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