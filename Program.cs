var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.UseStaticFiles();

app.MapGet("/frete", (double valor) =>
{
    if (valor < 0)
    {
        return Results.BadRequest(new { erro = "O valor do pedido não pode ser negativo." });
    }

    double frete = valor >= 150 ? 0 : 15;
    return Results.Ok(new
    {
        valorPedido = valor,
        valorFrete = frete,
        freteGratis = frete == 0
    });
});

app.MapGet("/desconto", (double valor, double percentual) =>
{
    if (valor < 0 || percentual < 0 || percentual > 100)
    {
        return Results.BadRequest(new { erro = " Informe um valor positivo e um percentual entre 0 e 100."});

    }

    double valorDesconto = valor * (percentual / 100.0);
    double valorFinal = valor - valorDesconto;
    
    return Results.Ok(new
    {
        
        valorOriginal = valor,
        percentualAplicado = percentual,
        valorDesconto = valorDesconto,
        valorFinal = valorFinal

    });
});

app.Run();