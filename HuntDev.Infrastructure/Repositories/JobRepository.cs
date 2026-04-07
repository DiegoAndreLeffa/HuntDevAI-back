using HuntDev.Application.Repositories;
using HuntDev.Domain.Entities;
using Microsoft.Extensions.Configuration;
using MongoDB.Driver;

namespace HuntDev.Infrastructure.Repositories;

public class JobRepository : IJobRepository
{
	private readonly IMongoCollection<Job> _jobsCollection;

	public JobRepository(IConfiguration configuration)
	{
		var connectionString = configuration.GetSection("MongoDbSettings:ConnectionString").Value;
		var databaseName = configuration.GetSection("MongoDbSettings:DatabaseName").Value;

		if (string.IsNullOrEmpty(connectionString))
			throw new ArgumentNullException("A Connection String do MongoDB não foi configurada!");

		var mongoClient = new MongoClient(connectionString);
		var mongoDatabase = mongoClient.GetDatabase(databaseName);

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