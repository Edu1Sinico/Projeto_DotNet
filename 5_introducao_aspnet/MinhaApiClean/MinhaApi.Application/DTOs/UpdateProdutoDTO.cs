using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace MinhaApi.Application.DTOs
{
    // Esse DTO será usado no PUT.
    public class UpdateProdutoDTO
    {
        [Required(ErrorMessage = "O nome do produto é obrigatório.")]
        [MaxLength(100, ErrorMessage = "O nome deve ter no máximo 100 caracteres.")]
        public string Nome { get; set; } = string.Empty;

        [Range(0.01, 999999, ErrorMessage = "O preço deve ser maior que zero.")]
        public decimal Preco { get; set; }

        [Range(0, 99999, ErrorMessage = "O estoque não pode ser negativo.")]
        public int Estoque { get; set; }
    }

    //Neste caso, também não colocamos Id no corpo da requisição, porque o Id vem pela rota: PUT /api/produtos/1
}