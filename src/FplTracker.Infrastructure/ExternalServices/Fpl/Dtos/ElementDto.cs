using System.Text.Json.Serialization;

namespace FplTracker.Infrastructure.ExternalServices.Fpl.Dtos;

public class ElementDto
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("first_name")]
    public string FirstName { get; set; } = string.Empty;

    [JsonPropertyName("second_name")]
    public string SecondName { get; set; } = string.Empty;

    [JsonPropertyName("web_name")]
    public string WebName { get; set; } = string.Empty;

    [JsonPropertyName("element_type")]
    public int ElementType { get; set; }

    [JsonPropertyName("now_cost")]
    public int NowCost { get; set; }

    [JsonPropertyName("total_points")]
    public int TotalPoints { get; set; }

    [JsonPropertyName("form")]
    public string Form { get; set; } = string.Empty;

    [JsonPropertyName("selected_by_percent")]
    public string SelectedByPercent { get; set; } = string.Empty;

    [JsonPropertyName("minutes")]
    public int Minutes { get; set; }

    [JsonPropertyName("goals_scored")]
    public int GoalsScored { get; set; }

    [JsonPropertyName("assists")]
    public int Assists { get; set; }

    [JsonPropertyName("clean_sheets")]
    public int CleanSheets { get; set; }

    [JsonPropertyName("goals_conceded")]
    public int GoalsConceded { get; set; }

    [JsonPropertyName("yellow_cards")]
    public int YellowCards { get; set; }

    [JsonPropertyName("red_cards")]
    public int RedCards { get; set; }

    [JsonPropertyName("saves")]
    public int Saves { get; set; }

    [JsonPropertyName("bonus")]
    public int Bonus { get; set; }

    [JsonPropertyName("expected_goals")]
    public string ExpectedGoals { get; set; } = string.Empty;

    [JsonPropertyName("expected_assists")]
    public string ExpectedAssists { get; set; } = string.Empty;

    [JsonPropertyName("status")]
    public string Status { get; set; } = string.Empty;

    [JsonPropertyName("news")]
    public string? News { get; set; }

    [JsonPropertyName("chance_of_playing_next_round")]
    public int? ChanceOfPlayingNextRound { get; set; }

    [JsonPropertyName("team")]
    public int Team { get; set; }
}
