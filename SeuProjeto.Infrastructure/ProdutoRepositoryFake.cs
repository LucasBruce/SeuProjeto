using SeuProjeto.Core;

namespace SeuProjeto.Infrastructure;

public class ProdutoRepositoryFake : IProdutoRepository
{
    public IEnumerable<string> GetProdutos()
    {
        return new[] { "Produto A", "Produto B", "Produto C" };
    }
}
