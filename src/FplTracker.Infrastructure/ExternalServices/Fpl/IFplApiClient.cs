using FplTracker.Infrastructure.ExternalServices.Fpl.Dtos;

namespace FplTracker.Infrastructure.ExternalServices.Fpl;

public interface IFplApiClient
{
    Task<BootstrapStaticDto> GetBootstrapStaticAsync(CancellationToken ct = default);

    Task<List<FixtureDto>> GetFixturesAsync(CancellationToken ct = default);
}
