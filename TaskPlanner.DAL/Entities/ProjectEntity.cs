namespace TaskPlanner.DAL.Entities;

public class ProjectEntity : BaseEntity
{
    public string Name { get; set; } = "";
    public List<TaskEntity> Tasks { get; set; } = new List<TaskEntity>();
}