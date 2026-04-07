using HuntDev.Domain.Entities;

namespace HuntDev.Application.Repositories;

public interface IJobRepository
{
	Task AddAsync(Job job);
	Task<bool> ExistsByUrlAsync(string url);
}