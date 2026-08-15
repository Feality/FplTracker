namespace FplTracker.Core.Entities;

public class Fixture
{
    // Id z FPL API
    public int Id { get; set; }

    public int GameweekId { get; set; }
    public Gameweek Gameweek { get; set; } = null!;

    public int HomeTeamId { get; set; }
    public Team HomeTeam { get; set; } = null!;

    public int AwayTeamId { get; set; }
    public Team AwayTeam { get; set; } = null!;

    // Fixture Difficulty Rating z FPL (1=łatwy, 5=trudny), osobno dla obu drużyn
    public int HomeTeamDifficulty { get; set; }
    public int AwayTeamDifficulty { get; set; }

    public int? HomeTeamScore { get; set; }
    public int? AwayTeamScore { get; set; }

    public DateTime? KickoffTime { get; set; }
    public bool IsFinished { get; set; }
}