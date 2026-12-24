using ProjectTracker.Core.Enums;
using System;
using TaskStatusEnum = ProjectTracker.Core.Enums.TaskStatus;

namespace ProjectTracker.Business.DTOs
{
    public class UpdateTaskDto
    {
        public int TaskId { get; set; }
        public int ProjectId { get; set; }
        public int? AssignedUserId { get; set; }
        public int? ParentTaskId { get; set; }
        public string TaskName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime? StartDate { get; set; }
        public DateTime? DueDate { get; set; }
        public TaskStatusEnum Status { get; set; }
        public Priority Priority { get; set; }
    }
}
