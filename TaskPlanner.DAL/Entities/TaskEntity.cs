namespace TaskPlanner.DAL.Entities;

public class TaskEntity : BaseEntity
{
    public int ProjectId { get; set; }
    public ProjectEntity? Project { get; set; }

    public string Title { get; set; } = "";
    public string? Description { get; set; }

    public TaskPriority Priority { get; set; }
    public TaskState Status { get; set; }
}