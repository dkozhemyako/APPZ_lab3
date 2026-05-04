using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TaskPlanner.BLL.DTO;
using TaskPlanner.BLL.Enums;
using TaskPlanner.BLL.Interfaces;
using TaskPlanner.DAL.UnitOfWork;

namespace TaskPlanner.BLL.Services;

public class TaskService : ITaskService
{
    private readonly IUnitOfWork unitOfWork;

    public TaskService(IUnitOfWork unitOfWork)
    {
        this.unitOfWork = unitOfWork;
    }

    public async Task<TaskDto> AddTaskAsync(int projectId, string title, string? description, TaskPriority priority)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Task title cannot be empty.");

        var project = await unitOfWork.Projects.GetByIdAsync(projectId);
        if (project == null)
            throw new ArgumentException($"Project with id {projectId} not found.");

        var entity = new TaskPlanner.DAL.Entities.TaskEntity
        {
            ProjectId = projectId,
            Title = title.Trim(),
            Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim(),

            Priority = (TaskPlanner.DAL.Entities.TaskPriority)priority,
            Status = TaskPlanner.DAL.Entities.TaskState.NotStarted
        };

        await unitOfWork.Tasks.AddAsync(entity);
        await unitOfWork.SaveChangesAsync();

        return MapToDto(entity);
    }

    public async Task<List<TaskDto>> GetTasksByProjectAsync(int projectId)
    {
        List<TaskPlanner.DAL.Entities.TaskEntity> all = await unitOfWork.Tasks.GetAllAsync();

        return all
            .Where(t => t.ProjectId == projectId)
            .Select(MapToDto)
            .ToList();
    }

    public async Task<TaskDto?> FindTaskByIdAsync(int taskId)
    {
        TaskPlanner.DAL.Entities.TaskEntity? entity = await unitOfWork.Tasks.GetByIdAsync(taskId);
        return entity == null ? null : MapToDto(entity);
    }

    public async Task<bool> UpdateTaskAsync(int taskId, string title, string? description, TaskPriority priority)
    {
        if (string.IsNullOrWhiteSpace(title))
            return false;

        TaskPlanner.DAL.Entities.TaskEntity? entity = await unitOfWork.Tasks.GetByIdAsync(taskId);
        if (entity == null)
            return false;

        entity.Title = title.Trim();
        entity.Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
        entity.Priority = (TaskPlanner.DAL.Entities.TaskPriority)priority;

        unitOfWork.Tasks.Update(entity);
        await unitOfWork.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ChangeStatusAsync(int taskId, TaskState newStatus)
    {
        TaskPlanner.DAL.Entities.TaskEntity? entity = await unitOfWork.Tasks.GetByIdAsync(taskId);
        if (entity == null)
            return false;

        entity.Status = (TaskPlanner.DAL.Entities.TaskState)newStatus;

        unitOfWork.Tasks.Update(entity);
        await unitOfWork.SaveChangesAsync();
        return true;
    }

    private static TaskDto MapToDto(TaskPlanner.DAL.Entities.TaskEntity entity)
    {
        return new TaskDto
        {
            Id = entity.Id,
            ProjectId = entity.ProjectId,
            Title = entity.Title,
            Description = entity.Description,

            Priority = (TaskPriority)entity.Priority,
            Status = (TaskState)entity.Status
        };
    }
}