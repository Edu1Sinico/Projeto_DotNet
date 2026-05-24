using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MinhaApi.Application.DTOs
{
    // Esse DTO será usado para responder dados ao cliente
    public class ProdutoDTO
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public decimal Preco { get; set; }
        public int Estoque { get; set; }

        // Por enquanto ele é parecido com a entidade, mas em projetos reais ele pode esconder campos internos.
    }
}

/*
        Por que DTO é importante em projetos reais?

        DTOs ajudam a evitar vários problemas:

            impedem o cliente de enviar campos indevidos;
            evitam expor dados internos;
            permitem criar modelos diferentes para entrada e saída;
            facilitam validações;
            organizam melhor a API;
            preparam o projeto para Clean Architecture.

        Exemplo real:

        Imagine uma entidade Usuario:

            public class Usuario
            {
                public int Id { get; set; }
                public string Nome { get; set; }
                public string Email { get; set; }
                public string SenhaHash { get; set; }
            }

        Você nunca deveria retornar SenhaHash para o cliente.

        Então cria um DTO:

            public class UsuarioDTO
            {
                public int Id { get; set; }
                public string Nome { get; set; }
                public string Email { get; set; }
            }
        
        Esse é um dos melhores exemplos para entender por que DTO existe.

        ------------------------------------------------------------------------------------
        Resumo da etapa:

            1. DTO significa Data Transfer Object.
            2. DTO controla os dados que entram e saem da API.
            3. CreateProdutoDTO é usado para criar produto.
            4. UpdateProdutoDTO é usado para atualizar produto.
            5. ProdutoDTO é usado para responder ao cliente.
            6. Entidade representa o modelo interno.
            7. DTO representa o contrato da API.
            8. Mapeamento transforma DTO em entidade e entidade em DTO.
            9. Data Annotations permitem validações como Required, MaxLength e Range.
*/