using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MiniProjetoAPI.Entities
{
    public class Categoria
    {
        public int Id{get;set;}
        public string Nome{get;set;} = string.Empty;
        public List<Produto> Produtos { get; set; } = new(); // Armazena todos os produtos de acordo com a categoria.
    }
}