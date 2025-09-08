using System.Text.Json.Serialization;

namespace StarWarsPlanetStats.DTOs;

public record Root(
    [property: JsonPropertyName("count")] int Count,
    [property: JsonPropertyName("next")] string Next,
    [property: JsonPropertyName("previous")] string Previous,
    [property: JsonPropertyName("results")] List<Result> Results
);