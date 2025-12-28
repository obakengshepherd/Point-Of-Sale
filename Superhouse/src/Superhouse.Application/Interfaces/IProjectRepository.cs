using Superhouse.Domain.Entities;

namespace Superhouse.Application.Interfaces;

public interface IProjectRepository
{
    Task<IEnumerable<Project>> GetAllAsync();
    Task AddAsync(Project project);
}
