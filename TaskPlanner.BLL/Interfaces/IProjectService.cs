using TaskPlanner.BLL.DTO;

namespace TaskPlanner.BLL.Interfaces;

public interface IProjectService
{
    Task<ProjectDto> CreateProjectAsync(string name);
    Task<List<ProjectDto>> GetAllProjectsAsync();
}