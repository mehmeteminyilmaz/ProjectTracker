using ProjectTracker.Business.DTOs;
using ProjectTracker.Business.Interfaces;
using ProjectTracker.Core.Entities;
using ProjectTracker.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProjectTracker.Business.Services
{
    public class NotificationService : INotificationService
    {
        private readonly IUnitOfWork _unitOfWork;

        public NotificationService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<NotificationDto>> GetUserNotificationsAsync(int userId, bool unreadOnly = false)
        {
            var items = await _unitOfWork.Notifications.FindAsync(n => n.UserId == userId && (!unreadOnly || !n.IsRead));
            return items
                .OrderByDescending(n => n.CreatedAt)
                .Select(n => new NotificationDto
                {
                    NotificationId = n.NotificationId,
                    UserId = n.UserId,
                    Title = n.Title,
                    Message = n.Message,
                    Type = n.Type,
                    IsRead = n.IsRead,
                    CreatedAt = n.CreatedAt
                })
                .ToList();
        }

        public async Task<int> GetUnreadCountAsync(int userId)
        {
            var items = await _unitOfWork.Notifications.FindAsync(n => n.UserId == userId && !n.IsRead);
            return items.Count();
        }

        public async Task<NotificationDto> CreateNotificationAsync(int userId, string title, string message, string type = "Info")
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Bildirim başlığı boş olamaz.", nameof(title));

            var entity = new Notification
            {
                UserId = userId,
                Title = title.Trim(),
                Message = (message ?? string.Empty).Trim(),
                Type = string.IsNullOrWhiteSpace(type) ? "Info" : type.Trim(),
                IsRead = false,
                CreatedAt = DateTime.Now
            };

            await _unitOfWork.Notifications.AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();

            return new NotificationDto
            {
                NotificationId = entity.NotificationId,
                UserId = entity.UserId,
                Title = entity.Title,
                Message = entity.Message,
                Type = entity.Type,
                IsRead = entity.IsRead,
                CreatedAt = entity.CreatedAt
            };
        }

        public async Task<bool> MarkAsReadAsync(int notificationId)
        {
            var entity = await _unitOfWork.Notifications.GetByIdAsync(notificationId);
            if (entity == null) return false;

            if (!entity.IsRead)
            {
                entity.IsRead = true;
                _unitOfWork.Notifications.Update(entity);
                await _unitOfWork.SaveChangesAsync();
            }
            return true;
        }

        public async Task<int> MarkAllAsReadAsync(int userId)
        {
            var unread = (await _unitOfWork.Notifications.FindAsync(n => n.UserId == userId && !n.IsRead)).ToList();
            foreach (var item in unread)
            {
                item.IsRead = true;
                _unitOfWork.Notifications.Update(item);
            }
            if (unread.Count > 0)
            {
                await _unitOfWork.SaveChangesAsync();
            }
            return unread.Count;
        }
    }
}
