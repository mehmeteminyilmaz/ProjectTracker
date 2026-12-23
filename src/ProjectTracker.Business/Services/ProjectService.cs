using AutoMapper;
using FluentValidation;
using ProjectTracker.Business.DTOs;
using ProjectTracker.Business.Interfaces;
using ProjectTracker.Core.Entities;
using ProjectTracker.Core.Enums;
using ProjectTracker.Core.Interfaces;

namespace ProjectTracker.Business.Services
{
    /// <summary>
    /// Project service implementation - handles project business logic
    /// </summary>
    public class ProjectService : IProjectService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IValidator<ProjectDto> _projectValidator;
        private readonly IAuditLogService _auditLogService;
        private readonly ICurrentUserService _currentUserService;

        public ProjectService(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            IValidator<ProjectDto> projectValidator,
            IAuditLogService auditLogService,
            ICurrentUserService currentUserService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _projectValidator = projectValidator;
            _auditLogService = auditLogService;
            _currentUserService = currentUserService;
        }

        /// <summary>
        /// Get project by ID
        /// </summary>
        public async Task<ProjectDto?> GetProjectByIdAsync(int projectId)
        {
            var project = await _unitOfWork.Projects.GetByIdAsync(projectId);
            if (project == null)
                return null;

            return _mapper.Map<ProjectDto>(project);
        }

        /// <summary>
        /// Get all projects
        /// </summary>
        public async Task<IEnumerable<ProjectDto>> GetAllAsync()
        {
            var projects = await _unitOfWork.Projects.GetAllAsync();
            return _mapper.Map<IEnumerable<ProjectDto>>(projects);
        }

        /// <summary>
        /// Get active projects
        /// </summary>
        public async Task<IEnumerable<ProjectDto>> GetActiveProjectsAsync()
        {
            var projects = await _unitOfWork.Projects.FindAsync(p => p.Status == "Active");
            return _mapper.Map<IEnumerable<ProjectDto>>(projects);
        }

        /// <summary>
        /// Get projects by user
        /// </summary>
        public async Task<IEnumerable<ProjectDto>> GetProjectsByUserAsync(int userId)
        {
            var projects = await _unitOfWork.Projects.FindAsync(p => p.CreatedByUserId == userId);
            return _mapper.Map<IEnumerable<ProjectDto>>(projects);
        }

        /// <summary>
        /// Create new project
        /// </summary>
        public async Task<ProjectDto> CreateProjectAsync(ProjectDto projectDto)
        {
            // Validate
            var validationResult = await _projectValidator.ValidateAsync(projectDto);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            // Map DTO to Entity
            var project = _mapper.Map<Project>(projectDto);
            project.CreatedAt = DateTime.Now;
            project.Status = "Planned";
            project.CompletionPercentage = 0;

            // Add to repository
            await _unitOfWork.Projects.AddAsync(project);
            await _unitOfWork.SaveChangesAsync();

            // Log activity (fire-and-forget)
            _ = System.Threading.Tasks.Task.Run(async () =>
            {
                try
                {
                    await _auditLogService.LogActivityAsync(
                        ActivityType.ProjectCreated,
                        "Projects",
                        project.ProjectId,
                        _currentUserService.CurrentUserId,
                        teamId: project.TeamId);
                }
                catch { /* Ignore */ }
            });

            // Return DTO
            return _mapper.Map<ProjectDto>(project);
        }

        /// <summary>
        /// Update project
        /// </summary>
        public async Task<ProjectDto> UpdateProjectAsync(ProjectDto projectDto)
        {
            // Validate
            var validationResult = await _projectValidator.ValidateAsync(projectDto);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var project = await _unitOfWork.Projects.GetByIdAsync(projectDto.ProjectId);
            if (project == null)
            {
                throw new InvalidOperationException("Project not found");
            }

            var oldStatus = project.Status;

            // Update properties
            project.ProjectName = projectDto.ProjectName;
            project.Description = projectDto.Description;
            project.StartDate = projectDto.StartDate;
            project.EndDate = projectDto.EndDate;
            project.Budget = projectDto.Budget;
            project.Status = projectDto.Status.ToString();
            project.UpdatedAt = DateTime.Now;

            _unitOfWork.Projects.Update(project);
            await _unitOfWork.SaveChangesAsync();

            // Log activity (fire-and-forget)
            var activityType = oldStatus != projectDto.Status.ToString()
                ? (projectDto.Status == ProjectStatus.Completed ? ActivityType.ProjectCompleted : ActivityType.ProjectStatusChanged)
                : ActivityType.ProjectUpdated;

            _ = System.Threading.Tasks.Task.Run(async () =>
            {
                try
                {
                    await _auditLogService.LogActivityAsync(
                        activityType,
                        "Projects",
                        project.ProjectId,
                        _currentUserService.CurrentUserId,
                        oldValues: oldStatus,
                        newValues: project.Status,
                        teamId: project.TeamId);
                }
                catch { /* Ignore */ }
            });

            return _mapper.Map<ProjectDto>(project);
        }

        /// <summary>
        /// Delete project
        /// </summary>
        public async Task<bool> DeleteProjectAsync(int projectId)
        {
            var project = await _unitOfWork.Projects.GetByIdAsync(projectId);
            if (project == null)
                return false;

            var teamId = project.TeamId;

            _unitOfWork.Projects.Remove(project);
            await _unitOfWork.SaveChangesAsync();

            // Log activity (fire-and-forget)
            _ = System.Threading.Tasks.Task.Run(async () =>
            {
                try
                {
                    await _auditLogService.LogActivityAsync(
                        ActivityType.ProjectDeleted,
                        "Projects",
                        projectId,
                        _currentUserService.CurrentUserId,
                        teamId: teamId);
                }
                catch { /* Ignore */ }
            });

            return true;
        }

        /// <summary>
        /// Calculate project risk score (Smart Algorithm - MVP version)
        /// </summary>
        public async Task<decimal> CalculateProjectRiskAsync(int projectId)
        {
            var project = await _unitOfWork.Projects.GetByIdAsync(projectId);
            if (project == null)
                return 0;

            // Gelişmiş risk skoru hesaplama (FIX-4)
            decimal riskScore = 0;

            // Faktör 1: Kalan süreye göre beklenen ilerleme farkı
            if (project.EndDate.HasValue && project.EndDate.Value > project.StartDate)
            {
                var totalDays = (project.EndDate.Value - project.StartDate).TotalDays;
                var elapsedDays = Math.Clamp((DateTime.Now - project.StartDate).TotalDays, 0, totalDays);
                var expectedCompletion = (decimal)(elapsedDays / totalDays * 100);

                if (project.CompletionPercentage < expectedCompletion)
                {
                    riskScore += (expectedCompletion - project.CompletionPercentage) * 0.6m;
                }
            }

            // Faktör 2: Görev tamamlama oranı, engellenen ve geciken görevler
            var tasks = (await _unitOfWork.Tasks.FindAsync(t => t.ProjectId == projectId)).ToList();
            var taskCount = tasks.Count;
            if (taskCount > 0)
            {
                var completedCount = tasks.Count(t => t.Status == Core.Enums.TaskStatus.Completed);
                var blockedCount = tasks.Count(t => t.Status == Core.Enums.TaskStatus.Blocked);
                var overdueCount = tasks.Count(t =>
                    t.Status != Core.Enums.TaskStatus.Completed &&
                    t.DueDate.HasValue &&
                    t.DueDate.Value.Date < DateTime.Today);

                var taskCompletionRate = (decimal)completedCount / taskCount * 100;
                if (taskCompletionRate < 50)
                    riskScore += 15;

                riskScore += Math.Min(blockedCount * 12, 30);
                riskScore += Math.Min(overdueCount * 10, 25);
            }

            // 0-100 aralığına normalize et
            riskScore = Math.Clamp(Math.Round(riskScore, 2), 0, 100);

            // Update project risk score
            project.RiskScore = riskScore;
            _unitOfWork.Projects.Update(project);
            await _unitOfWork.SaveChangesAsync();

            return riskScore;
        }

        /// <summary>
        /// Update project completion percentage
        /// </summary>
        public async System.Threading.Tasks.Task UpdateProjectCompletionAsync(int projectId)
        {
            var project = await _unitOfWork.Projects.GetByIdAsync(projectId);
            if (project == null)
                return;

            var tasks = await _unitOfWork.Tasks.FindAsync(t => t.ProjectId == projectId);
            var taskCount = tasks.Count();

            if (taskCount == 0)
            {
                project.CompletionPercentage = 0;
            }
            else
            {
                var completedCount = tasks.Count(t => t.Status == Core.Enums.TaskStatus.Completed);
                project.CompletionPercentage = (decimal)completedCount / taskCount * 100;
            }

            project.UpdatedAt = DateTime.Now;
            _unitOfWork.Projects.Update(project);
            await _unitOfWork.SaveChangesAsync();
        }

        /// <summary>
        /// Create new project using CreateProjectDto
        /// </summary>
        public async Task<ProjectDto> CreateProjectAsync(CreateProjectDto dto)
        {
            var project = new Project
            {
                ProjectName = dto.ProjectName,
                Description = dto.Description,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                Status = dto.Status.ToString(),
                Priority = dto.Priority,
                Budget = dto.Budget,
                CreatedByUserId = dto.CreatedByUserId,
                TeamId = dto.TeamId,
                CreatedAt = DateTime.Now,
                CompletionPercentage = 0
            };

            await _unitOfWork.Projects.AddAsync(project);
            await _unitOfWork.SaveChangesAsync();

            // Log activity (fire-and-forget to avoid DbContext concurrency issues)
            _ = System.Threading.Tasks.Task.Run(async () =>
            {
                try
                {
                    await _auditLogService.LogActivityAsync(
                        ActivityType.ProjectCreated,
                        "Projects",
                        project.ProjectId,
                        _currentUserService.CurrentUserId,
                        teamId: project.TeamId);
                }
                catch { /* Ignore audit log errors */ }
            });

            return _mapper.Map<ProjectDto>(project);
        }

        /// <summary>
        /// Update project using UpdateProjectDto
        /// </summary>
        public async Task<ProjectDto> UpdateProjectAsync(int projectId, UpdateProjectDto dto)
        {
            var project = await _unitOfWork.Projects.GetByIdAsync(projectId);
            if (project == null)
            {
                throw new InvalidOperationException($"Project with ID {projectId} not found.");
            }

            var oldStatus = project.Status;

            // Update properties
            project.ProjectName = dto.ProjectName;
            project.Description = dto.Description;
            project.StartDate = dto.StartDate;
            project.EndDate = dto.EndDate;
            project.Status = dto.Status.ToString();
            project.Priority = dto.Priority;
            project.Budget = dto.Budget;
            project.TeamId = dto.TeamId;
            project.UpdatedAt = DateTime.Now;

            _unitOfWork.Projects.Update(project);
            await _unitOfWork.SaveChangesAsync();

            // Log activity (fire-and-forget to avoid DbContext concurrency issues)
            var activityType = oldStatus != dto.Status.ToString()
                ? (dto.Status == ProjectStatus.Completed ? ActivityType.ProjectCompleted : ActivityType.ProjectStatusChanged)
                : ActivityType.ProjectUpdated;

            _ = System.Threading.Tasks.Task.Run(async () =>
            {
                try
                {
                    await _auditLogService.LogActivityAsync(
                        activityType,
                        "Projects",
                        project.ProjectId,
                        _currentUserService.CurrentUserId,
                        oldValues: oldStatus,
                        newValues: project.Status,
                        teamId: project.TeamId);
                }
                catch { /* Ignore audit log errors */ }
            });

            return _mapper.Map<ProjectDto>(project);
        }

        /// <summary>
        /// Get projects count by status
        /// </summary>
        public async Task<Dictionary<ProjectStatus, int>> GetProjectCountByStatusAsync()
        {
            var projects = await _unitOfWork.Projects.GetAllAsync();

            var result = new Dictionary<ProjectStatus, int>();
            
            foreach (ProjectStatus status in Enum.GetValues(typeof(ProjectStatus)))
            {
                result[status] = projects.Count(p => p.Status == status.ToString());
            }

            return result;
        }

        /// <summary>
        /// Get projects for specific teams
        /// </summary>
        public async Task<IEnumerable<ProjectDto>> GetProjectsByTeamsAsync(IEnumerable<int> teamIds)
        {
            var teamIdList = teamIds.ToList();
            var projects = await _unitOfWork.Projects.FindAsync(p => teamIdList.Contains(p.TeamId));
            return _mapper.Map<IEnumerable<ProjectDto>>(projects);
        }

        /// <summary>
        /// Get projects for current user based on team membership
        /// </summary>
        public async Task<IEnumerable<ProjectDto>> GetUserProjectsAsync(int userId)
        {
            // 1. Get user's team memberships
            var userTeams = await _unitOfWork.TeamMembers
                .FindAsync(tm => tm.UserId == userId && tm.IsActive);
            var teamIds = userTeams.Select(tm => tm.TeamId).ToList();

            // 2. Get projects belonging to those teams
            var projects = await _unitOfWork.Projects.FindAsync(p => teamIds.Contains(p.TeamId));
            return _mapper.Map<IEnumerable<ProjectDto>>(projects);
        }
    }
}
