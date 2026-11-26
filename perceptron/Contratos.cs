namespace perceptron;

public sealed record EvaluacionRequest(decimal? Visitas, decimal? Clics);

public sealed record EvaluacionResponse(
    int Activacion,
    decimal SumaPonderada,
    decimal Visitas,
    decimal Clics);

public sealed record ErrorResponse(string Mensaje);

public sealed record ResultadoPerceptron(int Activacion, decimal SumaPonderada);
