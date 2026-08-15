using System.Text.Json.Serialization;

namespace FplTracker.Infrastructure.ExternalServices.Fpl.Dtos;

public class BootstrapStaticDto
{
    [JsonPropertyName("events")]
    public List<EventDto> Events { get; set; } = new();

    [JsonPropertyName("teams")]
    public List<TeamDto> Teams { get; set; } = new();

    [JsonPropertyName("elements")]
    public List<ElementDto> Elements { get; set; } = new();
}
