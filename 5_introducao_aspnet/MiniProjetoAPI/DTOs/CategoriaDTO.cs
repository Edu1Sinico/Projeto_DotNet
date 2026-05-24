using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MiniProjetoAPI.DTOs
{
    public class CategoriaDTO
    {
        public int Id { get; set; }
        public string NomeCategoria { get; set; } = string.Empty;
    }
}