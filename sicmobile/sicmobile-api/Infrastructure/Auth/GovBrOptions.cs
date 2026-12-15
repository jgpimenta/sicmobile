using System.ComponentModel.DataAnnotations;

namespace SicMobile.Api.Infrastructure.Auth;

public sealed class GovBrOptions
{
    public const string SectionName = "GovBr";

    [Required]
    public string ClientId { get; init; } = string.Empty;

    /// Secret do cliente confidencial. Fica só em user-secrets ou variável de ambiente.
    [Required]
    public string ClientSecret { get; init; } = string.Empty;

    [Required, Url]
    public string MetadataAddress { get; init; } = string.Empty;

    [Required, Url]
    public string GovBrServiceBaseUrl { get; init; } = string.Empty;

    [Required, RegularExpression("^(bronze|prata|ouro)$")]
    public string SeloMinimo { get; init; } = "prata";
}