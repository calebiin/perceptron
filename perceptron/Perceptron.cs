namespace perceptron;

/// <summary>
/// Perceptrón de una neurona: suma ponderada de visitas y clics,
/// y activación por umbral.
/// </summary>
public sealed class Perceptron
{
    public const string Texto =
        "Pesos\n" +
        "  visitas: 0.6\n" +
        "  clics: 0.4\n\n" +
        "Suma ponderada\n" +
        "  resultado = (visitas * 0.6) + (clics * 0.4)\n\n" +
        "Activación\n" +
        "  si resultado >= 5 → 1\n" +
        "  si no → 0";

    public ResultadoPerceptron Evaluar(decimal visitas, decimal clics)
    {
        var pesoVisitas = 0.6m;
        var pesoClics = 0.4m;

        var resultado = (visitas * pesoVisitas) + (clics * pesoClics);

        var activacion = 0;
        if (resultado >= 5)
        {
            activacion = 1;
        }

        return new ResultadoPerceptron(activacion, resultado);
    }
}
