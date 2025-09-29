using AutoMapper;
using SeuProjeto.Core;

namespace SeuProjeto.Api.Mappings;

public class ProdutoProfile : Profile
{
    public ProdutoProfile()
    {
        CreateMap<Produto, ProdutoDto>();
    }
}
