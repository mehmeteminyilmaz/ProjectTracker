using AutoMapper;
using FluentValidation;
using Moq;
using ProjectTracker.Business.DTOs;
using ProjectTracker.Business.Interfaces;
using ProjectTracker.Business.Services;
using ProjectTracker.Core.Entities;
using ProjectTracker.Core.Interfaces;
using ProjectTracker.Core.Interfaces.Repositories;
using System.Linq.Expressions;
using CoreTask = ProjectTracker.Core.Entities.Task;
using SystemTask = System.Threading.Tasks.Task;

namespace ProjectTracker.Tests.Services
{
    public class NewFeaturesTests
    {
        [Fact]
        public async SystemTask ChangePasswordAsync_ValidCurrentPassword_UpdatesHashAndReturnsTrue()
        {
            var mockUow = new Mock<IUnitOfWork>();
            var mockUsers = new Mock<IRepository<User>>();
            var user = new User
            {
                UserId = 1,
                Username = "admin",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("oldpass123", 11)
            };

            mockUsers.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(user);
            mockUow.Setup(u => u.Users).Returns(mockUsers.Object);
            mockUow.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

            var service = new UserService(
                mockUow.Object,
                new Mock<IMapper>().Object,
                new Mock<IValidator<LoginDto>>().Object,
                new Mock<IValidator<RegisterDto>>().Object);

            var ok = await service.ChangePasswordAsync(1, "oldpass123", "newpass456");

            Assert.True(ok);
            Assert.True(BCrypt.Net.BCrypt.Verify("newpass456", user.PasswordHash));
            mockUow.Verify(u => u.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async SystemTask ChangePasswordAsync_WrongCurrentPassword_ThrowsInvalidOperationException()
        {
            var mockUow = new Mock<IUnitOfWork>();
            var mockUsers = new Mock<IRepository<User>>();
            var user = new User
            {
                UserId = 1,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("correctpass", 11)
            };

            mockUsers.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(user);
            mockUow.Setup(u => u.Users).Returns(mockUsers.Object);

            var service = new UserService(
                mockUow.Object,
                new Mock<IMapper>().Object,
                new Mock<IValidator<LoginDto>>().Object,
                new Mock<IValidator<RegisterDto>>().Object);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                service.ChangePasswordAsync(1, "wrongpass", "newpass456"));
        }

        [Fact]
        public async SystemTask AddTaskCommentAsync_ValidInput_PersistsCommentAndReturnsDto()
        {
            var mockUow = new Mock<IUnitOfWork>();
            var mockTasks = new Mock<IRepository<CoreTask>>();
            var mockComments = new Mock<IRepository<TaskComment>>();
            var mockUsers = new Mock<IRepository<User>>();

            mockTasks.Setup(r => r.GetByIdAsync(10)).ReturnsAsync(new CoreTask { TaskId = 10, TaskName = "API" });
            mockUsers.Setup(r => r.GetByIdAsync(2)).ReturnsAsync(new User { UserId = 2, FullName = "Mehmet Emin Yılmaz" });
            mockUow.Setup(u => u.Tasks).Returns(mockTasks.Object);
            mockUow.Setup(u => u.TaskComments).Returns(mockComments.Object);
            mockUow.Setup(u => u.Users).Returns(mockUsers.Object);
            mockUow.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

            var service = new TaskService(
                mockUow.Object,
                new Mock<IMapper>().Object,
                new Mock<IAuditLogService>().Object,
                new Mock<ICurrentUserService>().Object,
                new Mock<IEmailService>().Object);

            var dto = await service.AddTaskCommentAsync(10, 2, "Test yorumu eklendi");

            Assert.Equal(10, dto.TaskId);
            Assert.Equal("Mehmet Emin Yılmaz", dto.UserName);
            Assert.Equal("Test yorumu eklendi", dto.CommentText);
            mockComments.Verify(r => r.AddAsync(It.IsAny<TaskComment>()), Times.Once);
        }

        [Fact]
        public async SystemTask LogTimeAsync_ValidHours_UpdatesActualHoursAndSavesTimeEntry()
        {
            var mockUow = new Mock<IUnitOfWork>();
            var mockTasks = new Mock<IRepository<CoreTask>>();
            var mockTime = new Mock<IRepository<TimeEntry>>();
            var mockUsers = new Mock<IRepository<User>>();

            var task = new CoreTask { TaskId = 5, TaskName = "UI", ActualHours = 2 };
            mockTasks.Setup(r => r.GetByIdAsync(5)).ReturnsAsync(task);
            mockUsers.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new User { UserId = 1, FullName = "Admin" });
            mockUow.Setup(u => u.Tasks).Returns(mockTasks.Object);
            mockUow.Setup(u => u.TimeEntries).Returns(mockTime.Object);
            mockUow.Setup(u => u.Users).Returns(mockUsers.Object);
            mockUow.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

            var service = new TaskService(
                mockUow.Object,
                new Mock<IMapper>().Object,
                new Mock<IAuditLogService>().Object,
                new Mock<ICurrentUserService>().Object,
                new Mock<IEmailService>().Object);

            var entry = await service.LogTimeAsync(5, 1, 4.0m, "Ekran tasarımı");

            Assert.Equal(4.0m, entry.HoursSpent);
            Assert.Equal(6, task.ActualHours);
            mockTime.Verify(r => r.AddAsync(It.IsAny<TimeEntry>()), Times.Once);
        }

        [Fact]
        public async SystemTask NotificationService_CreateAndMarkAllAsRead_WorksCorrectly()
        {
            var store = new List<Notification>();
            var mockUow = new Mock<IUnitOfWork>();
            var mockRepo = new Mock<IRepository<Notification>>();

            mockRepo.Setup(r => r.AddAsync(It.IsAny<Notification>()))
                .Callback<Notification>(n => { n.NotificationId = store.Count + 1; store.Add(n); })
                .ReturnsAsync((Notification n) => n);
            mockRepo.Setup(r => r.FindAsync(It.IsAny<Expression<Func<Notification, bool>>>()))
                .ReturnsAsync((Expression<Func<Notification, bool>> pred) => store.Where(pred.Compile()).ToList());

            mockUow.Setup(u => u.Notifications).Returns(mockRepo.Object);
            mockUow.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

            var service = new NotificationService(mockUow.Object);
            await service.CreateNotificationAsync(1, "Yeni Görev", "Size görev atandı", "Info");

            Assert.Equal(1, await service.GetUnreadCountAsync(1));
            var marked = await service.MarkAllAsReadAsync(1);
            Assert.Equal(1, marked);
            Assert.Equal(0, await service.GetUnreadCountAsync(1));
        }

        [Fact]
        public async SystemTask CalculateCriticalPathAsync_ComputesCriticalChainAndSlackCorrectly()
        {
            var mockUow = new Mock<IUnitOfWork>();
            var mockProjects = new Mock<IRepository<Project>>();
            var mockTasks = new Mock<IRepository<CoreTask>>();

            mockProjects.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new Project { ProjectId = 1, ProjectName = "Demo" });
            var tasks = new List<CoreTask>
            {
                new CoreTask { TaskId = 1, ProjectId = 1, TaskName = "Analiz", EstimatedHours = 10 },
                new CoreTask { TaskId = 2, ProjectId = 1, TaskName = "Geliştirme", ParentTaskId = 1, EstimatedHours = 20 },
                new CoreTask { TaskId = 3, ProjectId = 1, TaskName = "Dokümantasyon", EstimatedHours = 5 }
            };
            mockTasks.Setup(r => r.FindAsync(It.IsAny<Expression<Func<CoreTask, bool>>>()))
                .ReturnsAsync(tasks);

            mockUow.Setup(u => u.Projects).Returns(mockProjects.Object);
            mockUow.Setup(u => u.Tasks).Returns(mockTasks.Object);

            var service = new AdvancedReportService(mockUow.Object);
            var cpm = await service.CalculateCriticalPathAsync(1);

            Assert.Equal(30m, cpm.TotalDurationHours);
            Assert.Equal(2, cpm.CriticalTasks.Count);
            Assert.Contains(cpm.CriticalTasks, t => t.TaskId == 1);
            Assert.Contains(cpm.CriticalTasks, t => t.TaskId == 2);
            var docTask = cpm.AllTasks.Single(t => t.TaskId == 3);
            Assert.False(docTask.IsCritical);
            Assert.Equal(25m, docTask.SlackHours);
        }
    }
}
