using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MiniProjetoAPI.Entities
{
    public class Produto
    {
        public int Id {get;set;}
        public string Nome {get;set;} = string.Empty;
        public decimal Preco {get;set;}
        public int Estoque {get;set;}
        public int CategoriaId {get;set;}
        public Categoria? Categoria { get; set; } // Facilitar com que o C# encontre a categoria vinculada a ela.
    }
}