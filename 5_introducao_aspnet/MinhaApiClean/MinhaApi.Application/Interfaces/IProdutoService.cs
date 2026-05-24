using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MinhaApi.Application.DTOs;

namespace MinhaApi.Application.Interfaces
{
    public interface IProdutoService
    {
        List<ProdutoDTO> ObterTodos();
        ProdutoDTO? ObterPorId(int id);
        ProdutoDTO Criar(CreateProdutoDTO dto);
        ProdutoDTO? Atualizar(int id, UpdateProdutoDTO dto);
        bool Remover(int id);
        List<ProdutoDTO> BuscarPorNome(string nome);
        List<ProdutoDTO> ObterProdutosComEstoqueBaixo();
    }
}

/*
    1. O que é uma interface nesse contexto?

    Uma interface define um contrato.

    Ela diz:

        "Quem implementar esta interface precisa ter estes métodos."

    Exemplo simples:

        public interface IProdutoService
        {
            List<ProdutoDTO> ObterTodos();
        }

    Isso significa que qualquer classe que implemente IProdutoService precisa ter o método ObterTodos().

    A interface não diz como o método funciona.
    Ela só diz o que precisa existir.

-----------------------------------------------------------------------------------------------------------------------

    2. Por que usar interface?

    Hoje o Controller depende diretamente da classe concreta:

        private readonly ProdutoService _produtoService;

    Ou seja, o Controller conhece exatamente a classe ProdutoService.

    Com interface, ele passa a depender de uma abstração:

        private readonly IProdutoService _produtoService;

    Isso é melhor porque o Controller não precisa saber qual classe concreta está por trás. 
    Ele só sabe que existe algo capaz de oferecer os métodos definidos em IProdutoService.

    Essa ideia é muito importante para Clean Architecture, 
    porque ajuda a separar regra de negócio de detalhes técnicos e mantém as dependências mais flexíveis. 
    A regra central do guia é que as dependências devem apontar para dentro, protegendo o núcleo da aplicação.

-----------------------------------------------------------------------------------------------------------------------

    13. Resumo da etapa

        1. Nesta etapa, você aprendeu:
        2. Interface define contrato.
        3. Classe concreta implementa esse contrato.
        4. Controller deve depender de IProdutoService, não diretamente de ProdutoService.
        5. Service deve depender de IProdutoRepository, não diretamente de ProdutoRepository.
        6. Program.cs conecta interface com implementação.
        7. Isso reduz acoplamento e aproxima o projeto da Clean Architecture.

    Novo fluxo:
        Controller → Interface do Service → Service → Interface do Repository → Repository
*/