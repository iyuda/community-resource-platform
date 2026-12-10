namespace CommunityResource.Application.Features.Benefits.DTOs;

public class BenefitDto
{
    public string Id { get; set; } = string.Empty;
    public string ProgramCode { get; set; } = string.Empty;
    public string ProgramName { get; set; } = string.Empty;
    public string PageType { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string? GovernmentAgency { get; set; }
    public string? PopulationServed { get; set; }
    public string? AgeGroup { get; set; }
    public string? Description { get; set; }
    public string? BriefExcerpt { get; set; }
    public string? HeadsUp { get; set; }
    public string? Eligibility { get; set; }
    public string? HowToApplySummary { get; set; }
    public string? HowToApplyOnline { get; set; }
    public string? OnlineApplicationUrl { get; set; }
    public string? HowToApplyInPerson { get; set; }
    public string? OfficeLocationsUrl { get; set; }
    public string? HowToApplyByPhone { get; set; }
    public string? RequiredDocuments { get; set; }
    public string? GetHelpOnline { get; set; }
    public string? GetHelpByPhone { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
