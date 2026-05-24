using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MinhaApi.Domain.Entities
{
    // Cria a classe que representa o recurso do Produto.
    public class Produto
    {
        // Identificador único do produto.
        public int Id { get; set; }

        // Nome do produto. O string.Empty evita que a propriedade comece como null.
        public string Nome { get; set; } = string.Empty;

        // Preço do produto. Usamos decimal porque é mais adequado para valores monetários.
        public decimal Preco { get; set; }

        // Quantidade disponível em estoque.
        public int Estoque { get; set; }
    }
}