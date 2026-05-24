using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace MiniProjetoAPI.DTOs
{
    public class CreateCategoriaDTO
    {
        [Required(ErrorMessage = "O nome da categoria é obrigatório.")]
        [MaxLength(100, ErrorMessage = "O nome da categoria deve ter no máximo 100 caracteres.")]
        public string NomeCategoria { get; set; } = string.Empty;
    }
}