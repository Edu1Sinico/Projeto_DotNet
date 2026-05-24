using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace MinhaApi.Application.DTOs
{
    // Esse DTO será usado no POST
    public class CreateProdutoDTO
    {
        [Required(ErrorMessage = "O nome do produto é obrigatório.")]
        [MaxLength(100, ErrorMessage = "O nome deve ter no máximo 100 caracteres.")]
        public string Nome { get; set; } = string.Empty;

        [Range(0.01, 999999, ErrorMessage = "O preço deve ser maior que zero.")]
        public decimal Preco { get; set; }

        [Range(0, 99999, ErrorMessage = "O estoque não pode ser negativo.")]
        public int Estoque { get; set; }
    }
    // Repare que ele não tem Id.
    // Isso é proposital, porque quem define o Id é a API.
}

/*
    E as validações?

    As validações agora estão nos DTOs com Data Annotations:

        [Required]
        [MaxLength(100)]
        [Range(0.01, 999999)]

    Com [ApiController], o ASP.NET Core valida automaticamente o ModelState.

    Ou seja, se você enviar:

        {
            "nome": "",
            "preco": -10,
            "estoque": -5
        }

    A API tende a retornar erro de validação automaticamente, normalmente como 400 Bad Request.

    No guia, 400 Bad Request é indicado para requisição inválida ou dados malformados, enquanto 422 Unprocessable Entity costuma ser usado para validações de regra de negócio.

    Para estudo inicial, usar 400 com Data Annotations está ótimo.

    Mais para frente, quando separarmos regras de negócio no Service ou Domain, podemos decidir quando usar 422.
*/