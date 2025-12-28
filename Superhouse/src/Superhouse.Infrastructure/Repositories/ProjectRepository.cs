using Microsoft.EntityFrameworkCore;
using Superhouse.Application.Interfaces;
using Superhouse.Domain.Entities;
using Superhouse.Infrastructure.Data;

namespace Superhouse.Infrastructure.Repositories;

public class ProjectRepository : IProjectRepository
{
    private readonly SuperhouseDbContext _db;

    public ProjectRepository(SuperhouseDbContext db)
    {
        _db = db;
    }

    public async Task<IEnumerable<Project>> GetAllAsync()
        => await _db.Projects.AsNoTracking().ToListAsync();

    public async Task AddAsync(Project project)
    {
        _db.Projects.Add(project);
        await _db.SaveChangesAsync();
    }
}
