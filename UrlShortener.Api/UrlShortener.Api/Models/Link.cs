namespace UrlShortener.Api.Models;

public class Link
{
    public int Id { get; set; }
    public string Slug { get; set; } = default!;
    public string TargetUrl { get; set; } = default!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
