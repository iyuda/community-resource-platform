using System.Net.Http.Json;
using System.Text.Json.Serialization;
using CommunityResource.Application.Features.Benefits.DTOs;
using CommunityResource.Application.Features.Benefits.Interfaces;

namespace CommunityResource.Infrastructure.ExternalData.Benefits;

public class NycOpenDataBenefitProvider(HttpClient httpClient)
    : IBenefitDataProvider
{
    public async Task<IReadOnlyList<BenefitDto>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        var records = await httpClient.GetFromJsonAsync<List<NycBenefitRecord>>(
            "resource/kvhd-5fmu.json?$limit=5000",
            cancellationToken);

        return records?.Select(MapToDto).ToList()
            ?? [];
    }

    private static BenefitDto MapToDto(NycBenefitRecord record)
    {
        return new BenefitDto
        {
            Id = record.Id ?? string.Empty,
            ProgramCode = record.ProgramCode ?? string.Empty,
            ProgramName = record.ProgramName ?? string.Empty,
            PageType = record.PageType ?? string.Empty,
            Category = record.Category ?? string.Empty,
            GovernmentAgency = record.GovernmentAgency,
            PopulationServed = record.PopulationServed,
            AgeGroup = record.AgeGroup,
            Description = record.Description,
            BriefExcerpt = record.BriefExcerpt,
            HeadsUp = record.HeadsUp,
            Eligibility = record.Eligibility,
            HowToApplySummary = record.HowToApplySummary,
            HowToApplyOnline = record.HowToApplyOnline,
            OnlineApplicationUrl = record.OnlineApplicationUrl,
            HowToApplyInPerson = record.HowToApplyInPerson,
            OfficeLocationsUrl = record.OfficeLocationsUrl,
            HowToApplyByPhone = record.HowToApplyByPhone,
            RequiredDocuments = record.RequiredDocuments,
            GetHelpOnline = record.GetHelpOnline,
            GetHelpByPhone = record.GetHelpByPhone,
            UpdatedAt = record.UpdatedAt
        };
    }

    private sealed class NycBenefitRecord
    {
        [JsonPropertyName("unique_id_number")]
        public string? Id { get; set; }

        [JsonPropertyName("program_code")]
        public string? ProgramCode { get; set; }

        [JsonPropertyName("program_name")]
        public string? ProgramName { get; set; }

        [JsonPropertyName("page_type")]
        public string? PageType { get; set; }

        [JsonPropertyName("program_category")]
        public string? Category { get; set; }

        [JsonPropertyName("government_agency")]
        public string? GovernmentAgency { get; set; }

        [JsonPropertyName("population_served")]
        public string? PopulationServed { get; set; }

        [JsonPropertyName("age_group")]
        public string? AgeGroup { get; set; }

        [JsonPropertyName("program_description")]
        public string? Description { get; set; }

        [JsonPropertyName("brief_excerpt")]
        public string? BriefExcerpt { get; set; }

        [JsonPropertyName("heads_up")]
        public string? HeadsUp { get; set; }

        [JsonPropertyName("plain_language_eligibility")]
        public string? Eligibility { get; set; }

        [JsonPropertyName("how_to_apply_summary")]
        public string? HowToApplySummary { get; set; }

        [JsonPropertyName("how_to_apply_or_enroll_online")]
        public string? HowToApplyOnline { get; set; }

        [JsonPropertyName("url_of_online_application")]
        public string? OnlineApplicationUrl { get; set; }

        [JsonPropertyName("how_to_apply_or_enroll_in_person")]
        public string? HowToApplyInPerson { get; set; }

        [JsonPropertyName("office_locations_url")]
        public string? OfficeLocationsUrl { get; set; }

        [JsonPropertyName("how_to_apply_or_enroll_by_phone")]
        public string? HowToApplyByPhone { get; set; }

        [JsonPropertyName("required_documents_summary")]
        public string? RequiredDocuments { get; set; }

        [JsonPropertyName("get_help_online")]
        public string? GetHelpOnline { get; set; }

        [JsonPropertyName("get_help_by_calling_311")]
        public string? GetHelpByPhone { get; set; }

        [JsonPropertyName("updated_at")]
        public DateTime? UpdatedAt { get; set; }
    }
}
