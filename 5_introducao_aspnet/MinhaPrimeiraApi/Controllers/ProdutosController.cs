using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MinhaPrimeiraApi.Models;

namespace MinhaPrimeiraApi.Controllers
{
    [ApiController] // Informa que essa classe é um Controller de API.
    [Route("api/[controller]")] // Define a rota base. Como a classe se chama "ProdutosController", o [controller] vira produtos.
    // Estão, a rota base será: /api/produtos
    public class ProdutosController : Controller
    {
        // Armazenando os dados em uma lista temporária simples na memória.
        // Aqui estamos simulando um banco de dados usando uma lista
        private static List<Produto> produtos = new List<Produto>
        {
            new Produto { Id = 1, Nome = "Notebook", Preco = 3500, Estoque = 10},
            new Produto { Id = 2, Nome = "Mouse", Preco = 80, Estoque = 50 },
            new Produto { Id = 3, Nome = "Teclado", Preco = 150, Estoque = 30}
        };

        // Requisição HTTP Get para buscar todos os produtos disponiveis (/api/produtos)
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(produtos);
        }

        // Requisição HTTP Get para buscar um item específico via ID (/api/produtos/1)
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var produto = produtos.FirstOrDefault(p => p.Id == id);

            if (produto == null)
                return NotFound("Produto não encontrado.");

            return Ok(produto);
        }

        // ------------------------------------------------------------------------------
        // Desafio: Ele deve buscar produtos que contenham o nome informado.
        [HttpGet("buscar")] // Aqui usamos [FromQuery], ou seja, o valor vem da query string: (/api/produtos/buscar?nome=mouse)
        public IActionResult GetByName(string nome)
        {
            // Ele verifica se a lista contem algum nome que o usuário havia informado
            var produto = produtos.Where(p => p.Nome.Contains(nome, StringComparison.OrdinalIgnoreCase)).ToList();

            return Ok(produto);
        }

        // ------------------------------------------------------------------------------

        // Método HTTP Post para realizar o cadastro dos itens na lista. (/api/produtos)
        [HttpPost]
        public IActionResult Create(Produto produto)
        {
            if (string.IsNullOrWhiteSpace(produto.Nome))
                return BadRequest("O nome do produto é obrigatório.");

            if (produto.Preco <= 0)
                return UnprocessableEntity("O preço deve ser maior que zero.");

            if (produto.Estoque < 0)
                return UnprocessableEntity("O estoque não pode ser negativo.");

            // Se já houver produtos, pega o maior ID e soma 1.
            produto.Id = produtos.Any() ? produtos.Max(p => p.Id) + 1 : 1; // Atribui +1 para o Id do produto

            produtos.Add(produto); // Adiciona na lista

            return CreatedAtAction(nameof(GetById), new { id = produto.Id }, produto);
        }

        // Método HTTP Put para realizar a atualização de um item específico da lista utilizando o ID. (/api/produtos/1)
        [HttpPut("{id}")]
        public IActionResult Update(int id, Produto produtoAtualizado)
        {

            var produto = produtos.FirstOrDefault(p => p.Id == id);

            if (string.IsNullOrWhiteSpace(produtoAtualizado.Nome))
                return BadRequest("O nome do produto é obrigatório.");

            if (produtoAtualizado.Preco <= 0)
                return UnprocessableEntity("O preço deve ser maior que zero.");

            if (produtoAtualizado.Estoque < 0)
                return UnprocessableEntity("O estoque não pode ser negativo.");


            produto.Nome = produtoAtualizado.Nome;
            produto.Preco = produtoAtualizado.Preco;
            produto.Estoque = produtoAtualizado.Estoque;

            return Ok(produto);
        }

        // Método HTTP Delete para remover o item específico da lista através do ID. (/api/produtos/1)
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var produto = produtos.FirstOrDefault(p => p.Id == id);

            if (produto == null)
                return NotFound("Produto não encontrado.");

            produtos.Remove(produto);

            return NoContent();
        }
    }
}