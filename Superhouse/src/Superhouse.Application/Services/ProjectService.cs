using Superhouse.Application.Interfaces;
using Superhouse.Domain.Entities;

namespace Superhouse.Application.Services;

public class ProjectService
{
    private readonly IProjectRepository _repository;

    public ProjectService(IProjectRepository repository)
    {
        _repository = repository;
    }

    public Task<IEnumerable<Project>> GetProjectsAsync()
        => _repository.GetAllAsync();

    public Task CreateProjectAsync(string name, string description)
        => _repository.AddAsync(new Project(name, description));
}
