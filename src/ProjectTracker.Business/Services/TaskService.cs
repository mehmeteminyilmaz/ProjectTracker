using AutoMapper;
using ProjectTracker.Business.DTOs;
using ProjectTracker.Business.Interfaces;
using ProjectTracker.Core.Enums;
using ProjectTracker.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TaskEntity = ProjectTracker.Core.Entities.Task;

namespace ProjectTracker.Business.Services
{
    public class TaskService : ITaskService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IAuditLogService _auditLogService;
        private readonly ICurrentUserService _currentUserService;
        private readonly IEmailService _emailService;

        public TaskService(
            IUnitOfWork unitOfWork, 
            IMapper mapper,
            IAuditLogService auditLogService,
            ICurrentUserService currentUserService,
            IEmailService emailService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _auditLogService = auditLogService;
            _currentUserService = currentUserService;
            _emailService = emailService;
        }

        public async Task<IEnumerable<TaskDto>> GetAllTasksAsync()
        {
            var tasks = await _unitOfWork.Tasks.GetAllAsync();
            
            // Debug: Check if navigation properties are loaded
            foreach (var task in tasks)
            {
                System.Diagnostics.Debug.WriteLine($"Task: {task.TaskName}, Project: {task.Project?.ProjectName ?? "NULL"}, User: {task.AssignedToUser?.FullName ?? "NULL"}");
            }
            
            return _mapper.Map<IEnumerable<TaskDto>>(tasks);
        }

        public async Task<TaskDto> GetTaskByIdAsync(int taskId)
        {
            var task = await _unitOfWork.Tasks.GetByIdAsync(taskId);
            if (task == null) return null;
            return _mapper.Map<TaskDto>(task);
        }

        public async Task<TaskDto> CreateTaskAsync(CreateTaskDto dto)
        {
            var task = _mapper.Map<TaskEntity>(dto);
            
            await _unitOfWork.Tasks.AddAsync(task);
            await _unitOfWork.SaveChangesAsync();

            // Get project and assignee info for notifications
            var project = await _unitOfWork.Projects.GetByIdAsync(task.ProjectId);
            var currentUser = await _unitOfWork.Users.GetByIdAsync(_currentUserService.CurrentUserId);
            
            // Send email notification if task is assigned (fire-and-forget)
            if (dto.AssignedUserId.HasValue)
            {
                _ = System.Threading.Tasks.Task.Run(async () =>
                {
                    try
                    {
                        var assignee = await _unitOfWork.Users.GetByIdAsync(dto.AssignedUserId.Value);
                        if (assignee != null && !string.IsNullOrEmpty(assignee.Email))
                        {
                            await _emailService.SendTaskAssignmentEmailAsync(
                                toEmail: assignee.Email,
                                toName: assignee.FullName,
                                taskName: task.TaskName,
                                projectName: project?.ProjectName ?? "Unknown Project",
                                assignedBy: currentUser?.FullName ?? "System",
                                dueDate: task.DueDate,
                                description: task.Description
                            );
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"❌ Email notification failed: {ex.Message}");
                    }
                });
            }

            // Log activity (fire-and-forget)
            var projectId = task.ProjectId;
            var taskId = task.TaskId;
            _ = System.Threading.Tasks.Task.Run(async () =>
            {
                try
                {
                    await _auditLogService.LogActivityAsync(
                        ActivityType.TaskCreated,
                        "Tasks",
                        taskId,
                        _currentUserService.CurrentUserId,
                        teamId: project?.TeamId);
                }
                catch { /* Ignore */ }
            });

            return _mapper.Map<TaskDto>(task);
        }

        public async Task<TaskDto> UpdateTaskAsync(int taskId, UpdateTaskDto dto)
        {
            var task = await _unitOfWork.Tasks.GetByIdAsync(taskId);
            if (task == null)
            {
                throw new Exception($"Task with ID {taskId} not found.");
            }

            var oldStatus = task.Status;
            var oldAssignee = task.AssignedToUserId;

            // Mapper ile güncelleme veya manuel atama
            task.ProjectId = dto.ProjectId;
            task.AssignedToUserId = dto.AssignedUserId;
            task.ParentTaskId = dto.ParentTaskId;
            task.TaskName = dto.TaskName;
            task.Description = dto.Description;
            task.StartDate = dto.StartDate;
            task.DueDate = dto.DueDate;
            task.Status = dto.Status;
            task.Priority = dto.Priority;

            _unitOfWork.Tasks.Update(task);
            await _unitOfWork.SaveChangesAsync();

            // Get project info
            var project = await _unitOfWork.Projects.GetByIdAsync(task.ProjectId);
            var currentUser = await _unitOfWork.Users.GetByIdAsync(_currentUserService.CurrentUserId);

            // Send email notifications (fire-and-forget)
            _ = System.Threading.Tasks.Task.Run(async () =>
            {
                try
                {
                    // If assignee changed, send email to new assignee
                    if (oldAssignee != dto.AssignedUserId && dto.AssignedUserId.HasValue)
                    {
                        var newAssignee = await _unitOfWork.Users.GetByIdAsync(dto.AssignedUserId.Value);
                        if (newAssignee != null && !string.IsNullOrEmpty(newAssignee.Email))
                        {
                            await _emailService.SendTaskAssignmentEmailAsync(
                                toEmail: newAssignee.Email,
                                toName: newAssignee.FullName,
                                taskName: task.TaskName,
                                projectName: project?.ProjectName ?? "Unknown Project",
                                assignedBy: currentUser?.FullName ?? "System",
                                dueDate: task.DueDate,
                                description: task.Description
                            );
                        }
                    }
                    
                    // If status changed, notify assignee
                    if (oldStatus != dto.Status && task.AssignedToUserId.HasValue)
                    {
                        var assignee = await _unitOfWork.Users.GetByIdAsync(task.AssignedToUserId.Value);
                        if (assignee != null && !string.IsNullOrEmpty(assignee.Email))
                        {
                            await _emailService.SendTaskStatusUpdateEmailAsync(
                                toEmail: assignee.Email,
                                toName: assignee.FullName,
                                taskName: task.TaskName,
                                projectName: project?.ProjectName ?? "Unknown Project",
                                oldStatus: oldStatus.ToString(),
                                newStatus: dto.Status.ToString()
                            );
                        }
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"❌ Email notification failed: {ex.Message}");
                }
            });

            // Log appropriate activity (fire-and-forget)
            var projectIdForLog = task.ProjectId;
            _ = System.Threading.Tasks.Task.Run(async () =>
            {
                try
                {
                    var proj = await _unitOfWork.Projects.GetByIdAsync(projectIdForLog);
                    
                    if (oldStatus != dto.Status)
                    {
                        var activityType = dto.Status == Core.Enums.TaskStatus.Completed 
                            ? ActivityType.TaskCompleted 
                            : ActivityType.TaskStatusChanged;
                            
                        await _auditLogService.LogActivityAsync(
                            activityType, "Tasks", taskId,
                            _currentUserService.CurrentUserId,
                            oldValues: oldStatus.ToString(),
                            newValues: dto.Status.ToString(),
                            teamId: proj?.TeamId);
                    }
                    else if (oldAssignee != dto.AssignedUserId)
                    {
                        await _auditLogService.LogActivityAsync(
                            dto.AssignedUserId.HasValue ? ActivityType.TaskAssigned : ActivityType.TaskUnassigned,
                            "Tasks", taskId,
                            _currentUserService.CurrentUserId,
                            teamId: proj?.TeamId);
                    }
                    else
                    {
                        await _auditLogService.LogActivityAsync(
                            ActivityType.TaskUpdated,
                            "Tasks", taskId,
                            _currentUserService.CurrentUserId,
                            teamId: project?.TeamId);
                    }
                }
                catch { /* Ignore */ }
            });

            return _mapper.Map<TaskDto>(task);
        }

        public async System.Threading.Tasks.Task DeleteTaskAsync(int taskId)
        {
            var task = await _unitOfWork.Tasks.GetByIdAsync(taskId);
            if (task != null)
            {
                var projectId = task.ProjectId;
                
                _unitOfWork.Tasks.Remove(task);
                await _unitOfWork.SaveChangesAsync();

                // Log activity (fire-and-forget)
                _ = System.Threading.Tasks.Task.Run(async () =>
                {
                    try
                    {
                        var project = await _unitOfWork.Projects.GetByIdAsync(projectId);
                        await _auditLogService.LogActivityAsync(
                            ActivityType.TaskDeleted,
                            "Tasks",
                            taskId,
                            _currentUserService.CurrentUserId,
                            teamId: project?.TeamId);
                    }
                    catch { /* Ignore */ }
                });
            }
        }

        public async Task<Dictionary<ProjectTracker.Core.Enums.TaskStatus, int>> GetTaskCountByStatusAsync()
        {
            var tasks = await _unitOfWork.Tasks.GetAllAsync();
            
            return tasks
                .GroupBy(t => t.Status)
                .ToDictionary(g => g.Key, g => g.Count());
        }

        /// <summary>
        /// Get tasks for specific projects
        /// </summary>
        public async Task<IEnumerable<TaskDto>> GetTasksByProjectsAsync(IEnumerable<int> projectIds)
        {
            var projectIdList = projectIds.ToList();
            var tasks = await _unitOfWork.Tasks.FindAsync(t => projectIdList.Contains(t.ProjectId));
            return _mapper.Map<IEnumerable<TaskDto>>(tasks);
        }

        /// <summary>
        /// Get tasks for current user based on team membership
        /// </summary>
        public async Task<IEnumerable<TaskDto>> GetUserTasksAsync(int userId)
        {
            // 1. Get user's team memberships
            var userTeams = await _unitOfWork.TeamMembers
                .FindAsync(tm => tm.UserId == userId && tm.IsActive);
            var teamIds = userTeams.Select(tm => tm.TeamId).ToList();

            // 2. Get projects belonging to those teams
            var projects = await _unitOfWork.Projects.FindAsync(p => teamIds.Contains(p.TeamId));
            var projectIds = projects.Select(p => p.ProjectId).ToList();

            // 3. Get tasks belonging to those projects
            var tasks = await _unitOfWork.Tasks.FindAsync(t => projectIds.Contains(t.ProjectId));
            return _mapper.Map<IEnumerable<TaskDto>>(tasks);
        }

        public async Task<IEnumerable<TaskCommentDto>> GetTaskCommentsAsync(int taskId)
        {
            var comments = (await _unitOfWork.TaskComments.FindAsync(c => c.TaskId == taskId))
                .OrderByDescending(c => c.CreatedAt)
                .ToList();

            var result = new List<TaskCommentDto>();
            foreach (var c in comments)
            {
                var user = await _unitOfWork.Users.GetByIdAsync(c.UserId);
                result.Add(new TaskCommentDto
                {
                    CommentId = c.CommentId,
                    TaskId = c.TaskId,
                    UserId = c.UserId,
                    UserName = user?.FullName ?? "Kullanıcı",
                    CommentText = c.CommentText,
                    CreatedAt = c.CreatedAt
                });
            }
            return result;
        }

        public async Task<TaskCommentDto> AddTaskCommentAsync(int taskId, int userId, string commentText)
        {
            if (string.IsNullOrWhiteSpace(commentText))
                throw new ArgumentException("Yorum metni boş olamaz.", nameof(commentText));

            var task = await _unitOfWork.Tasks.GetByIdAsync(taskId);
            if (task == null)
                throw new InvalidOperationException("Görev bulunamadı.");

            var comment = new Core.Entities.TaskComment
            {
                TaskId = taskId,
                UserId = userId,
                CommentText = commentText.Trim(),
                CreatedAt = DateTime.Now
            };

            await _unitOfWork.TaskComments.AddAsync(comment);
            await _unitOfWork.SaveChangesAsync();

            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            return new TaskCommentDto
            {
                CommentId = comment.CommentId,
                TaskId = comment.TaskId,
                UserId = comment.UserId,
                UserName = user?.FullName ?? "Kullanıcı",
                CommentText = comment.CommentText,
                CreatedAt = comment.CreatedAt
            };
        }

        public async Task<IEnumerable<TimeEntryDto>> GetTaskTimeEntriesAsync(int taskId)
        {
            var entries = (await _unitOfWork.TimeEntries.FindAsync(e => e.TaskId == taskId))
                .OrderByDescending(e => e.WorkDate)
                .ThenByDescending(e => e.CreatedAt)
                .ToList();

            var result = new List<TimeEntryDto>();
            foreach (var e in entries)
            {
                var user = await _unitOfWork.Users.GetByIdAsync(e.UserId);
                result.Add(new TimeEntryDto
                {
                    TimeEntryId = e.TimeEntryId,
                    TaskId = e.TaskId,
                    UserId = e.UserId,
                    UserName = user?.FullName ?? "Kullanıcı",
                    WorkDate = e.WorkDate,
                    HoursSpent = e.HoursSpent,
                    IsBillable = e.IsBillable,
                    Description = e.Description ?? string.Empty,
                    CreatedAt = e.CreatedAt
                });
            }
            return result;
        }

        public async Task<TimeEntryDto> LogTimeAsync(int taskId, int userId, decimal hoursSpent, string? description = null, bool isBillable = true)
        {
            if (hoursSpent <= 0 || hoursSpent > 240)
                throw new ArgumentOutOfRangeException(nameof(hoursSpent), "Harcanan süre 0 ile 240 saat arasında olmalıdır.");

            var task = await _unitOfWork.Tasks.GetByIdAsync(taskId);
            if (task == null)
                throw new InvalidOperationException("Görev bulunamadı.");

            var entry = new Core.Entities.TimeEntry
            {
                TaskId = taskId,
                UserId = userId,
                WorkDate = DateTime.Today,
                HoursSpent = hoursSpent,
                IsBillable = isBillable,
                Description = description?.Trim(),
                CreatedAt = DateTime.Now
            };

            await _unitOfWork.TimeEntries.AddAsync(entry);
            task.ActualHours = (task.ActualHours ?? 0) + (int)Math.Round(hoursSpent, MidpointRounding.AwayFromZero);
            _unitOfWork.Tasks.Update(task);
            await _unitOfWork.SaveChangesAsync();

            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            return new TimeEntryDto
            {
                TimeEntryId = entry.TimeEntryId,
                TaskId = entry.TaskId,
                UserId = entry.UserId,
                UserName = user?.FullName ?? "Kullanıcı",
                WorkDate = entry.WorkDate,
                HoursSpent = entry.HoursSpent,
                IsBillable = entry.IsBillable,
                Description = entry.Description ?? string.Empty,
                CreatedAt = entry.CreatedAt
            };
        }
    }
}
