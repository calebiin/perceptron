using System.Text.Json.Serialization;

namespace perceptron;

[JsonSerializable(typeof(EvaluacionRequest))]
[JsonSerializable(typeof(EvaluacionResponse))]
[JsonSerializable(typeof(ErrorResponse))]
internal partial class AppJsonSerializerContext : JsonSerializerContext
{
}
