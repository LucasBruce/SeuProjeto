using SeuProjeto.Core;
using SeuProjeto.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddControllers();
builder.Services.AddCoreServices();
builder.Services.AddInfrastructureServices();

var app = builder.Build();

app.MapControllers();

app.MapGet("/produtos", (IProdutoRepository repo) => repo.GetProdutos())
    .WithName("GetProdutos")
    .WithOpenApi();

app.Run();
