using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MinhaPrimeiraApi.DTOs;
using MinhaPrimeiraApi.Models;
using MinhaPrimeiraApi.Services;

namespace MinhaPrimeiraApi.Controllers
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

// Versão da etapa de DTO
/*
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MinhaPrimeiraApi.DTOs;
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

            // Retorna vários elementos da lista (select)
            var produtosDTO = produtos.Select(p => new ProdutoDTO
            {
                Id = p.Id,
                Nome = p.Nome,
                Preco = p.Preco,
                Estoque = p.Estoque
            }).ToList();

            return Ok(produtosDTO);
        }

        // Requisição HTTP Get para buscar um item específico via ID (/api/produtos/1)
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var produto = produtos.FirstOrDefault(p => p.Id == id); // Buscando o item pelo ID

            if (produto == null)
                return NotFound("Produto não encontrado.");

            // Retorna apaenas um elemento (pois estamos buscando ele pelo ID)
            var ProdutoDTO = new ProdutoDTO
            {
                Id = produto.Id,
                Nome = produto.Nome,
                Preco = produto.Preco,
                Estoque = produto.Estoque
            };

            return Ok(ProdutoDTO);
        }

        [HttpGet("buscar")]
        public IActionResult GetByName([FromQuery] string nome) // Aqui usamos [FromQuery], ou seja, o valor vem da query string: (/api/produtos/buscar?nome=mouse)
        {
            // Ele verifica se a lista contem algum nome que o usuário havia informado
            var produto = produtos
            .Where(p => p.Nome.Contains(nome, StringComparison.OrdinalIgnoreCase))
            .Select(p => new ProdutoDTO
            {
                Id = p.Id,
                Nome = p.Nome,
                Preco = p.Preco,
                Estoque = p.Estoque
            }).ToList();

            return Ok(produto);
        }

        // ------------------------------------------------------------------------------
        // Desafio: Que retorna a lista de produtos sem o campo Estoque.
        [HttpGet("resumo")]
        public IActionResult Summary()
        {
            var produtoDTO = produtos.Select(p => new ProdutoResumoDTO
            {
                Id = p.Id,
                Nome = p.Nome,
                Preco = p.Preco
            });

            return Ok(produtoDTO);
        }
        // ------------------------------------------------------------------------------

        // Método HTTP Post para realizar o cadastro dos itens na lista. (/api/produtos)
        [HttpPost]
        public IActionResult Create(CreateProdutoDTO dto) // Agora, recebe o CreateProdutoDTO dto
        {
            // Antes, o cliente poderia enviar o ID. Agora, o cliente não envia mais o ID.
            var produto = new Produto
            {
                Id = produtos.Any() ? produtos.Max(p => p.Id) + 1 : 1, // Atribui automaticamente o ID (se não tiver nenhum, ele coloca 1, caso contrário, ele soma +1 a partir do último id encontrado).
                Nome = dto.Nome, // Atribui para a entidade produto via os dados recebido pela DTO validada do cliente.
                Preco = dto.Preco, // Atribui para a entidade produto via os dados recebido pela DTO validada do cliente.
                Estoque = dto.Estoque // Atribui para a entidade produto via os dados recebido pela DTO validada do cliente.
            }; // Esse processo é chamado de mapeamento.

            /*
                O que é mapeamento?

                Mapeamento é transformar um objeto em outro.

                Exemplo:
                
                    CreateProdutoDTO → Produto
                    Produto → ProdutoDTO

                No POST, fazemos:

                    DTO de entrada → Entidade
                
                No retorno, fazemos:

                    Entidade → DTO de saída

        

            produtos.Add(produto);

            // Adiciona os dados no nosso "espelho" para futuras requisições (sem expor dados sensíveis)
            var produtoDTO = new ProdutoDTO
            {
                Id = produto.Id,
                Nome = produto.Nome,
                Preco = produto.Preco,
                Estoque = produto.Estoque
            };

            return CreatedAtAction(nameof(GetById), new { id = produto.Id }, produtoDTO);
        }

        // Método HTTP Put para realizar a atualização de um item específico da lista utilizando o ID. (/api/produtos/1)
        [HttpPut("{id}")]
        public IActionResult Update(int id, UpdateProdutoDTO dto)
        {

            var produto = produtos.FirstOrDefault(p => p.Id == id);

            if (produto == null)
                return NotFound("Produto não encontrado.");

            // Atribui os novos dados validados pela DTO do cliente para a entidade original
            produto.Nome = dto.Nome;
            produto.Preco = dto.Preco;
            produto.Estoque = dto.Estoque;

            // Atualiza os dados para a nossa DTO de espelho
            var produtoDTO = new ProdutoDTO
            {
                Id = produto.Id,
                Nome = produto.Nome,
                Preco = produto.Preco,
                Estoque = produto.Estoque
            };

            return Ok(produtoDTO);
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
/*

// ==========================================================================================

// Versão antiga Primeiras etapas
/*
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
*/