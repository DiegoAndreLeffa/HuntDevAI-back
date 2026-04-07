using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace HuntDev.Domain.Entities;

public class Job
{
	[BsonId]
	[BsonRepresentation(BsonType.ObjectId)]
	public string? Id { get; set; }

	public string Title { get; set; } = string.Empty;
	public string Company { get; set; } = string.Empty;
	public string Description { get; set; } = string.Empty;
	public string Url { get; set; } = string.Empty;
	public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

	public string? Level { get; set; }
	public string? WorkModel { get; set; }
	public List<string> TechStack { get; set; } = new();
}