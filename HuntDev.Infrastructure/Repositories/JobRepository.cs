using HuntDev.Application.Repositories;
using HuntDev.Domain.Entities;
using MongoDB.Driver;

namespace HuntDev.Infrastructure.Repositories;

public class JobRepository : IJobRepository
{
	private readonly IMongoCollection<Job> _jobsCollection;

	public JobRepository()
	{
		var mongoClient = new MongoClient("mongodb://localhost:27017");

		var mongoDatabase = mongoClient.GetDatabase("HuntDevDb");

		_jobsCollection = mongoDatabase.GetCollection<Job>("Jobs");
	}

	public async Task AddAsync(Job job)
	{
		await _jobsCollection.InsertOneAsync(job);
	}

	public async Task<bool> ExistsByUrlAsync(string url)
	{
		var filter = Builders<Job>.Filter.Eq(j => j.Url, url);
		var count = await _jobsCollection.CountDocumentsAsync(filter);
		return count > 0;
	}
}