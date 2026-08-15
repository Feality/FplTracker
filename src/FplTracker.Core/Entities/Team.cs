namespace FplTracker.Core.Entities;

public class Team
{
    // Id z FPL API (np. 1 = Arsenal, itd.) - nie generujemy własnego,
    // używamy tego co daje bootstrap-static, żeby łatwo mapować dane
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;
    public string ShortName { get; set; } = string.Empty;

    // Siła drużyny wg FPL (używana do fixture difficulty)
    public int Strength { get; set; }
    public int StrengthOverallHome { get; set; }
    public int StrengthOverallAway { get; set; }
    public int StrengthAttackHome { get; set; }
    public int StrengthAttackAway { get; set; }
    public int StrengthDefenceHome { get; set; }
    public int StrengthDefenceAway { get; set; }

    public ICollection<Player> Players { get; set; } = new List<Player>();
}