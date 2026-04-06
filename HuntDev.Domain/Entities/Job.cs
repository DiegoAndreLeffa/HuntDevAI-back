namespace HuntDev.Domain.Entities;

public class Job
{
	public Guid Id { get; set; } = Guid.NewGuid();
	public string Title { get; set; } = string.Empty;
	public string Company { get; set; } = string.Empty;
	public string Description { get; set; } = string.Empty;
	public string Url { get; set; } = string.Empty;
	public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

	public string? Level { get; set; } // Junior, Pleno, Senior
	public string? WorkModel { get; set; } // Remote, Hybrid, On-site
	public List<string> TechStack { get; set; } = new();
}