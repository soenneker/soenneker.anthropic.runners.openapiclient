using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace Soenneker.Anthropic.Runners.OpenApiClient.Utils;

[JsonSourceGenerationOptions(WriteIndented = true)]
[JsonSerializable(typeof(JsonObject))]
internal partial class SpecificationJsonContext : JsonSerializerContext
{
}
