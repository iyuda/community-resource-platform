using CommunityResource.Application.Features.Benefits.DTOs;
using CommunityResource.Application.Features.Benefits.Interfaces;

namespace CommunityResource.Application.Features.Benefits.Services;

public class BenefitService(IBenefitDataProvider benefitDataProvider)
{
    public Task<IReadOnlyList<BenefitDto>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return benefitDataProvider.GetAllAsync(cancellationToken);
    }
}
