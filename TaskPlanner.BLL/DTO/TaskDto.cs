using TaskPlanner.BLL.Enums;

namespace TaskPlanner.BLL.DTO;

public class TaskDto
{
    public int Id { get; set; }
    public int ProjectId { get; set; }

    public string Title { get; set; } = "";
    public string? Description { get; set; }

    public TaskPriority Priority { get; set; }
    public TaskState Status { get; set; }
}