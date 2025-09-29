using System.Collections.Generic;

namespace SeuProjeto.Core;

public interface IProdutoRepository
{
    IEnumerable<Produto> GetProdutos();
}
