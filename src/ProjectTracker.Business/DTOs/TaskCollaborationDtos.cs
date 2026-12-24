using System;
using System.Collections.Generic;

namespace ProjectTracker.Business.DTOs
{
    public class TaskCommentDto
    {
        public int CommentId { get; set; }
        public int TaskId { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string CommentText { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }

    public class TimeEntryDto
    {
        public int TimeEntryId { get; set; }
        public int TaskId { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public DateTime WorkDate { get; set; }
        public decimal HoursSpent { get; set; }
        public bool IsBillable { get; set; } = true;
        public string Description { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }

    public class NotificationDto
    {
        public int NotificationId { get; set; }
        public int UserId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string Type { get; set; } = "Info";
        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CriticalPathTaskDto
    {
        public int TaskId { get; set; }
        public string TaskName { get; set; } = string.Empty;
        public int? ParentTaskId { get; set; }
        public decimal EstimatedHours { get; set; }
        public decimal EarliestStart { get; set; }
        public decimal EarliestFinish { get; set; }
        public decimal LatestStart { get; set; }
        public decimal LatestFinish { get; set; }
        public decimal SlackHours { get; set; }
        public bool IsCritical { get; set; }
        public DateTime? DueDate { get; set; }
    }

    public class CriticalPathResultDto
    {
        public int ProjectId { get; set; }
        public string ProjectName { get; set; } = string.Empty;
        public decimal TotalDurationHours { get; set; }
        public List<CriticalPathTaskDto> CriticalTasks { get; set; } = new();
        public List<CriticalPathTaskDto> AllTasks { get; set; } = new();
    }
}
