namespace Superhouse.Domain.Entities;

public class Project
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

    private Project() { }

    public Project(string name, string description)
    {
        Name = name;
        Description = description;
    }
}
