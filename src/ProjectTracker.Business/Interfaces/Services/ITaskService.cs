using ProjectTracker.Business.DTOs;
using ProjectTracker.Core.Enums;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ProjectTracker.Business.Interfaces
{
    public interface ITaskService
    {
        Task<IEnumerable<TaskDto>> GetAllTasksAsync();
        Task<TaskDto> GetTaskByIdAsync(int taskId);
        Task<TaskDto> CreateTaskAsync(CreateTaskDto dto);
        Task<TaskDto> UpdateTaskAsync(int taskId, UpdateTaskDto dto);
        Task DeleteTaskAsync(int taskId);
        Task<Dictionary<ProjectTracker.Core.Enums.TaskStatus, int>> GetTaskCountByStatusAsync();

        /// <summary>
        /// Get tasks for specific projects
        /// </summary>
        Task<IEnumerable<TaskDto>> GetTasksByProjectsAsync(IEnumerable<int> projectIds);

        /// <summary>
        /// Get tasks for current user based on team membership
        /// </summary>
        Task<IEnumerable<TaskDto>> GetUserTasksAsync(int userId);

        /// <summary>
        /// Get comments for a task
        /// </summary>
        Task<IEnumerable<TaskCommentDto>> GetTaskCommentsAsync(int taskId);

        /// <summary>
        /// Add a comment to a task
        /// </summary>
        Task<TaskCommentDto> AddTaskCommentAsync(int taskId, int userId, string commentText);

        /// <summary>
        /// Get logged time entries for a task
        /// </summary>
        Task<IEnumerable<TimeEntryDto>> GetTaskTimeEntriesAsync(int taskId);

        /// <summary>
        /// Log work hours on a task and update ActualHours
        /// </summary>
        Task<TimeEntryDto> LogTimeAsync(int taskId, int userId, decimal hoursSpent, string? description = null, bool isBillable = true);
    }
}
