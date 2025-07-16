namespace SeuProjeto.Core;

public interface IProdutoRepository
{
    IEnumerable<string> GetProdutos();
}
