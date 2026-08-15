namespace FplTracker.Core.Entities;

public enum PlayerPosition
{
    Goalkeeper = 1,
    Defender = 2,
    Midfielder = 3,
    Forward = 4
}

public class Player
{
    // Id z FPL API ("element" id w bootstrap-static)
    public int Id { get; set; }

    public string FirstName { get; set; } = string.Empty;
    public string SecondName { get; set; } = string.Empty;
    public string WebName { get; set; } = string.Empty; // nazwa wyświetlana na FPL (np. "Salah")

    // Pozycja zawodnika: GKP/DEF/MID/FWD
    public PlayerPosition Position { get; set; }

    public int CostTimesTen { get; set; } // Cost * 10 (np. 125 = £12.5m)
    public int TotalPoints { get; set; }
    public decimal Form { get; set; } // Średnia punktów w ostatnich 30 dniach
    public decimal SelectedByPercent { get; set; } // Procent graczy, którzy mają tego zawodnika w składzie

    public int Minutes { get; set; }
    public int Goals { get; set; }
    public int Assists { get; set; }
    public int CleanSheets { get; set; }
    public int GoalsConceded { get; set; }
    public int YellowCards { get; set; }
    public int RedCards { get; set; }
    public int Saves { get; set; }
    public int Bonus { get; set; }

    public decimal ExpectedGoals { get; set; } // xG
    public decimal ExpectedAssists { get; set; } // xA

    // Status z FPL API: "a" = available, "i" = injured, "d" = doubtful, "u" = unavailable
    public string Status { get; set; } = "a";
    public string? News { get; set; } // np. "Groin injury - Unknown return date"
    public int? ChanceOfPlayingNextRound { get; set; } // 0-100, null jeśli brak wątpliwości

    public int TeamId { get; set; }
    public Team Team { get; set; } = null!;
}