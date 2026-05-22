using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MinhaPrimeiraApi.DTOs
{
    // Esse DTO será usado para responder dados ao cliente
    public class ProdutoDTO
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public decimal Preco { get; set; }
        public int Estoque { get; set; }
    }
    // Por enquanto ele é parecido com a entidade, mas em projetos reais ele pode esconder campos internos.
}