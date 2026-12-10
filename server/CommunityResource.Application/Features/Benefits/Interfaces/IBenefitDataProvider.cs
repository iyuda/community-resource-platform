using CommunityResource.Application.Features.Benefits.DTOs;

namespace CommunityResource.Application.Features.Benefits.Interfaces;

public interface IBenefitDataProvider
{
    Task<IReadOnlyList<BenefitDto>> GetAllAsync(
        CancellationToken cancellationToken = default);
}
