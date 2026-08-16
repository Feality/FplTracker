using System.Text.Json.Serialization;

namespace FplTracker.Infrastructure.ExternalServices.Fpl.Dtos;

public class TeamDto
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("short_name")]
    public string ShortName { get; set; } = string.Empty;

    [JsonPropertyName("strength")]
    public int? Strength { get; set; }

    [JsonPropertyName("strength_overall_home")]
    public int? StrengthOverallHome { get; set; }

    [JsonPropertyName("strength_overall_away")]
    public int? StrengthOverallAway { get; set; }

    [JsonPropertyName("strength_attack_home")]
    public int? StrengthAttackHome { get; set; }

    [JsonPropertyName("strength_attack_away")]
    public int? StrengthAttackAway { get; set; }

    [JsonPropertyName("strength_defence_home")]
    public int? StrengthDefenceHome { get; set; }

    [JsonPropertyName("strength_defence_away")]
    public int? StrengthDefenceAway { get; set; }
}
