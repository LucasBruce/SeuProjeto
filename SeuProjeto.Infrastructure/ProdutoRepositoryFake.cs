using SeuProjeto.Core;

namespace SeuProjeto.Infrastructure;

public class ProdutoRepositoryFake : IProdutoRepository
{
    public IEnumerable<Produto> GetProdutos()
    {
        return new[]
        {
            new Produto { Id = 1, Nome = "Produto A", Descricao = "Descrição do Produto A" },
            new Produto { Id = 2, Nome = "Produto B", Descricao = "Descrição do Produto B" },
            new Produto { Id = 3, Nome = "Produto C", Descricao = "Descrição do Produto C" }
        };
    }
}
