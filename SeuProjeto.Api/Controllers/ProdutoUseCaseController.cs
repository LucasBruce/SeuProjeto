using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SeuProjeto.Core;

namespace SeuProjeto.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProdutoUseCaseController : ControllerBase
{
    private readonly IProdutoRepository _repo;
    private readonly IMapper _mapper;

    public ProdutoUseCaseController(IProdutoRepository repo, IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    [HttpGet("dto")] // Exemplo de caso de uso: retornar DTOs mapeados
    public ActionResult<IEnumerable<ProdutoDto>> GetProdutosDto()
    {
        var produtos = _repo.GetProdutos();
        var produtosDto = _mapper.Map<IEnumerable<ProdutoDto>>(produtos);
        return Ok(produtosDto);
    }
}
