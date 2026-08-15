namespace FplTracker.Core.Entities;

public class Gameweek
{
    // Id z FPL API (1-38, "event" id w bootstrap-static)
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty; // "Gameweek 1"
    public DateTime DeadlineTime { get; set; }

    public bool IsCurrent { get; set; }
    public bool IsNext { get; set; }
    public bool IsFinished { get; set; }

    public ICollection<Fixture> Fixtures { get; set; } = new List<Fixture>();
}