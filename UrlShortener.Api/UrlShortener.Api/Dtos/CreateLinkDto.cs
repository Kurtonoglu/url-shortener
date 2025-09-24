namespace UrlShortener.Api.Dtos;

public class CreateLinkDto
{
    public string TargetUrl { get; set; } = default!;
    public string? CustomSlug { get; set; }
}
