using System.Text;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.OpenApi.Models;
using perceptron;

var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.TypeInfoResolver = AppJsonSerializerContext.Default;
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(opciones =>
{
    opciones.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Perceptrón",
        Version = "v1",
        Description = "Una neurona: suma ponderada de visitas y clics, activación si el resultado llega a 5."
    });
});

var app = builder.Build();

var neurona = new Perceptron();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(opciones =>
    {
        opciones.SwaggerEndpoint("/swagger/v1/swagger.json", "Perceptron v1");
        opciones.DocumentTitle = "Perceptrón";
    });
}

app.MapGet("/", () => Results.Redirect("/swagger/index.html"))
    .ExcludeFromDescription();

app.MapGet("/perceptron", () => Results.Text(Perceptron.Texto, "text/plain", Encoding.UTF8))
    .WithName("ObtenerPerceptron")
    .WithTags("Perceptron")
    .WithSummary("Muestra pesos, suma y umbral.")
    .WithDescription("Texto plano con la misma fórmula de Perceptron.Evaluar.")
    .Produces(StatusCodes.Status200OK, contentType: "text/plain");

app.MapPost("/evaluar", Results<Ok<EvaluacionResponse>, BadRequest<ErrorResponse>> (EvaluacionRequest solicitud) =>
    {
        if (!TryLeerEntradas(solicitud, out var visitas, out var clics, out var error))
        {
            return TypedResults.BadRequest(new ErrorResponse(error));
        }

        var resultado = neurona.Evaluar(visitas, clics);
        return TypedResults.Ok(new EvaluacionResponse(
            resultado.Activacion,
            resultado.SumaPonderada,
            visitas,
            clics));
    })
    .WithName("EvaluarPerceptron")
    .WithTags("Perceptron")
    .WithSummary("Evalúa visitas y clics.")
    .WithDescription("Devuelve 1 si (visitas * 0.6) + (clics * 0.4) es mayor o igual a 5. Si no, devuelve 0.");

app.Run();

static bool TryLeerEntradas(EvaluacionRequest solicitud, out decimal visitas, out decimal clics, out string error)
{
    visitas = 0;
    clics = 0;

    if (solicitud.Visitas is null)
    {
        error = "Visitas es obligatoria.";
        return false;
    }

    if (solicitud.Clics is null)
    {
        error = "Clics es obligatorio.";
        return false;
    }

    if (solicitud.Visitas < 0)
    {
        error = "Visitas debe ser un número mayor o igual a 0.";
        return false;
    }

    if (solicitud.Clics < 0)
    {
        error = "Clics debe ser un número mayor o igual a 0.";
        return false;
    }

    error = "";
    visitas = solicitud.Visitas.Value;
    clics = solicitud.Clics.Value;
    return true;
}
