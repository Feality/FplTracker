using System.Globalization;
using FplTracker.Core.Entities;
using FplTracker.Infrastructure.Data;
using FplTracker.Infrastructure.ExternalServices.Fpl;
using FplTracker.Infrastructure.ExternalServices.Fpl.Dtos;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace FplTracker.Infrastructure.Services;

public class FplSyncService
{
    private readonly IFplApiClient _fplApiClient;
    private readonly FplTrackerDbContext _dbContext;

    public FplSyncService(IFplApiClient fplApiClient, FplTrackerDbContext dbContext)
    {
        _fplApiClient = fplApiClient;
        _dbContext = dbContext;
    }

public async Task SyncAllAsync(CancellationToken ct = default)
{
    var bootstrap = await _fplApiClient.GetBootstrapStaticAsync(ct);

    await SyncTeamsAsync(bootstrap.Teams, ct);
    await SyncGameweeksAsync(bootstrap.Events, ct);
    await SyncPlayersAsync(bootstrap.Elements, ct);

    await _dbContext.SaveChangesAsync(ct);
}
    private async Task SyncTeamsAsync(List<TeamDto> teamDtos, CancellationToken ct)
    {
        var existingTeams = await _dbContext.Teams.ToDictionaryAsync(t => t.Id, ct);

        foreach (var dto in teamDtos)
        {
            if (existingTeams.TryGetValue(dto.Id, out var team))
            {
           team.Strength = dto.Strength ?? 0;
            team.StrengthOverallHome = dto.StrengthOverallHome ?? 0;
            team.StrengthOverallAway = dto.StrengthOverallAway ?? 0;
            team.StrengthAttackHome = dto.StrengthAttackHome ?? 0;
            team.StrengthAttackAway = dto.StrengthAttackAway ?? 0;
            team.StrengthDefenceHome = dto.StrengthDefenceHome ?? 0;
            team.StrengthDefenceAway = dto.StrengthDefenceAway ?? 0;
            }
  else
        {
            // Nowy Team -> stwórz encję i dodaj do kontekstu
           var newTeam = new Team
{
            Id = dto.Id,
            Name = dto.Name,
            ShortName = dto.ShortName,
            Strength = dto.Strength ?? 0,
            StrengthOverallHome = dto.StrengthOverallHome ?? 0,
            StrengthOverallAway = dto.StrengthOverallAway ?? 0,
            StrengthAttackHome = dto.StrengthAttackHome ?? 0,
            StrengthAttackAway = dto.StrengthAttackAway ?? 0,
            StrengthDefenceHome = dto.StrengthDefenceHome ?? 0,
            StrengthDefenceAway = dto.StrengthDefenceAway ?? 0
        };
            _dbContext.Teams.Add(newTeam);
        }
    }
    }
    
    private async Task SyncGameweeksAsync(List<EventDto> eventDtos, CancellationToken ct)
{
    var existingGameweeks = await _dbContext.Gameweeks
        .ToDictionaryAsync(g => g.Id, ct);

    foreach (var dto in eventDtos)
    {
        if (existingGameweeks.TryGetValue(dto.Id, out var gw))
        {
            gw.Name = dto.Name;
            gw.DeadlineTime = dto.DeadlineTime;
            gw.IsCurrent = dto.IsCurrent;
            gw.IsNext = dto.IsNext;
            gw.IsFinished = dto.Finished;
        }
        else
        {
            var newGw = new Gameweek
            {
                Id = dto.Id,
                Name = dto.Name,
                DeadlineTime = dto.DeadlineTime,
                IsCurrent = dto.IsCurrent,
                IsNext = dto.IsNext,
                IsFinished = dto.Finished
            };
            _dbContext.Gameweeks.Add(newGw);
        }
    }
}


private async Task SyncPlayersAsync(List<ElementDto> elementDtos, CancellationToken ct)
{
    var existingPlayers = await _dbContext.Players
        .ToDictionaryAsync(p => p.Id, ct);

    foreach (var dto in elementDtos)
    {
        // Bezpieczne parsowanie stringów na decimal - TryParse nie rzuca wyjątku
        // jeśli string jest pusty/null/dziwny, po prostu zwraca false i result=0
 

// ...

decimal.TryParse(dto.Form, NumberStyles.Any, CultureInfo.InvariantCulture, out var form);
decimal.TryParse(dto.SelectedByPercent, NumberStyles.Any, CultureInfo.InvariantCulture, out var selectedByPercent);
decimal.TryParse(dto.ExpectedGoals, NumberStyles.Any, CultureInfo.InvariantCulture, out var expectedGoals);
decimal.TryParse(dto.ExpectedAssists, NumberStyles.Any, CultureInfo.InvariantCulture, out var expectedAssists);

        // element_type z API to int 1-4, nasz enum PlayerPosition ma te same wartości
        var position = (PlayerPosition)dto.ElementType;

        if (existingPlayers.TryGetValue(dto.Id, out var player))
        {
            UpdatePlayerFromDto(player, dto, position, form, selectedByPercent, expectedGoals, expectedAssists);
        }
        else
        {
            var newPlayer = new Player { Id = dto.Id };
            UpdatePlayerFromDto(newPlayer, dto, position, form, selectedByPercent, expectedGoals, expectedAssists);
            _dbContext.Players.Add(newPlayer);
        }
    }
}

// Pomocnicza metoda - wydzielona, żeby nie duplikować przypisań w dwóch miejscach wyżej
private static void UpdatePlayerFromDto(
    Player player,
    ElementDto dto,
    PlayerPosition position,
    decimal form,
    decimal selectedByPercent,
    decimal expectedGoals,
    decimal expectedAssists)
{
    player.FirstName = dto.FirstName;
    player.SecondName = dto.SecondName;
    player.WebName = dto.WebName;
    player.Position = position;
    player.CostTimesTen = dto.NowCost;
    player.TotalPoints = dto.TotalPoints;
    player.Form = form;
    player.SelectedByPercent = selectedByPercent;
    player.Minutes = dto.Minutes;
    player.Goals = dto.GoalsScored;
    player.Assists = dto.Assists;
    player.CleanSheets = dto.CleanSheets;
    player.GoalsConceded = dto.GoalsConceded;
    player.YellowCards = dto.YellowCards;
    player.RedCards = dto.RedCards;
    player.Saves = dto.Saves;
    player.Bonus = dto.Bonus;
    player.ExpectedGoals = expectedGoals;
    player.ExpectedAssists = expectedAssists;
    player.Status = dto.Status;
    player.News = dto.News;
    player.ChanceOfPlayingNextRound = dto.ChanceOfPlayingNextRound;
    player.TeamId = dto.Team;
}

    }



