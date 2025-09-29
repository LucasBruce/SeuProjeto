using SeuProjeto.Core;
using SeuProjeto.Infrastructure;
using AutoMapper;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddControllers();
builder.Services.AddCoreServices();
builder.Services.AddInfrastructureServices();

// Configuração do AutoMapper
builder.Services.AddAutoMapper(typeof(Program).Assembly);

var app = builder.Build();

app.MapControllers();

app.MapGet("/produtos", (IProdutoRepository repo) => repo.GetProdutos())
    .WithName("GetProdutos")
    .WithOpenApi();

app.Run();
