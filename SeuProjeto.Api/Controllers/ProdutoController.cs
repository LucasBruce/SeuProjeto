using Microsoft.AspNetCore.Mvc;
using SeuProjeto.Core;

namespace SeuProjeto.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProdutoController : ControllerBase
{
    private readonly IProdutoRepository _repo;

    public ProdutoController(IProdutoRepository repo)
    {
        _repo = repo;
    }

    [HttpGet]
    public IActionResult GetProdutos()
    {
        var produtos = _repo.GetProdutos();
        return Ok(produtos);
    }
}
