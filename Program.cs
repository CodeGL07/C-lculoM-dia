var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy => policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

var app = builder.Build();

// >>> ADICIONE ESTA LINHA AQUI EMBAIXO <<<
app.UseDefaultFiles();
app.UseStaticFiles(); 

app.UseCors();

app.MapPost("/api/calcular", (List<double> notas) =>
{
    if (notas == null || notas.Count == 0) return Results.BadRequest();
    
    double soma = 0;
    foreach (var nota in notas) soma += nota;
    double media = soma / notas.Count;

    string status = media >= 7.0 ? "Aprovado" : (media >= 5.0 ? "Recuperação" : "Reprovado");
    string cor = media >= 7.0 ? "#28a745" : (media >= 5.0 ? "#ffc107" : "#dc3545");

    return Results.Ok(new { MediaFinal = media.ToString("F1"), Situacao = status, CorStatus = cor });
});

app.Run();