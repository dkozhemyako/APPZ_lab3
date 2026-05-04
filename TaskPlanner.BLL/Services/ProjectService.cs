using TaskPlanner.BLL.DTO;
using TaskPlanner.BLL.Interfaces;
using TaskPlanner.DAL.Entities;
using TaskPlanner.DAL.UnitOfWork;

namespace TaskPlanner.BLL.Services;

public class ProjectService : IProjectService
{
    private readonly IUnitOfWork unitOfWork;

    public ProjectService(IUnitOfWork unitOfWork)
    {
        this.unitOfWork = unitOfWork;
    }

    public async Task<ProjectDto> CreateProjectAsync(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Project name cannot be empty.");

        var entity = new ProjectEntity
        {
            Name = name.Trim()
        };

        await unitOfWork.Projects.AddAsync(entity);
        await unitOfWork.SaveChangesAsync();

        return new ProjectDto
        {
            Id = entity.Id,
            Name = entity.Name
        };
    }

    public async Task<List<ProjectDto>> GetAllProjectsAsync()
    {
        List<ProjectEntity> entities = await unitOfWork.Projects.GetAllAsync();

        return entities
            .Select(p => new ProjectDto { Id = p.Id, Name = p.Name })
            .ToList();
    }
}