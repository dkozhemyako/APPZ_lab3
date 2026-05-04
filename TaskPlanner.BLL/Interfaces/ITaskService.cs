using System.Collections.Generic;
using System.Threading.Tasks;
using TaskPlanner.BLL.DTO;
using TaskPlanner.BLL.Enums;

namespace TaskPlanner.BLL.Interfaces;

public interface ITaskService
{
    Task<TaskDto> AddTaskAsync(int projectId, string title, string? description, TaskPriority priority);

    Task<List<TaskDto>> GetTasksByProjectAsync(int projectId);

    Task<TaskDto?> FindTaskByIdAsync(int taskId);

    Task<bool> UpdateTaskAsync(int taskId, string title, string? description, TaskPriority priority);

    Task<bool> ChangeStatusAsync(int taskId, TaskState newStatus);
}