using SeuProjeto.Core;
using SeuProjeto.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(_ => { });
builder.Services.AddControllers();
builder.Services.AddCoreServices();
builder.Services.AddInfrastructureServices();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "SeuProjeto.Api v1");
    });
}

app.MapControllers();

app.MapGet("/produtos", (IProdutoRepository repo) => repo.GetProdutos())
    .WithName("GetProdutos")
    .WithOpenApi();

app.Run();
