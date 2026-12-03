using SmartWorkSpaseADL.Entities;
using SmartWorkSpaseADL.Repositories.Classes;
using SmartWorkSpaseADL.Repositories.Interfaces;
using SmartWorkSpasePLL.Dtos.Respons;
using SmartWorkSpasePLL.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartWorkSpasePLL.Services.Classes
{
    public class HrService : IHrService
    {
        private readonly IRepository<Notification> _notificationRepository;
        private readonly IRepository<AttendanceRecord> _attendanceRecordRepository;
        private readonly IRepository<Card> _cardRepository;

        public HrService(IRepository<Notification> notificationRepository, IRepository<AttendanceRecord> attendanceRecordRepository, IRepository<Card> cardRepository)
        {
            _notificationRepository = notificationRepository;
            _attendanceRecordRepository = attendanceRecordRepository;
            _cardRepository = cardRepository;
        }

        public async Task<List<Notification>> GetAllNotification(string userId)
        {
            var AllNotifications = await _notificationRepository.GetAllAsync(n => n.ApplicationUserId == userId);
            return AllNotifications.ToList();
        }
        public async Task<Notification> GetNotificationById(int id, string userId)
        {
            var notification = await _notificationRepository.GetByIdAsync(n => n.Id == id && n.ApplicationUserId == userId);
            notification.IsRead = true;
            await _notificationRepository.SaveChangesAsync();
            return notification;
        }
        public async Task<List<ShowAttendanceRecordResponse>> ShowAllAttendanceRecord(string? username, DateTime? date, bool? isLeaveDay)
        {
            var attendanceRecords = await _attendanceRecordRepository.GetAllAsync(
                filter: a => a.IsDeleted != true,
                orderBy: q => q.OrderByDescending(a => a.Date),
                includes: [a => a.Applicationuser]);

            if (attendanceRecords == null || !attendanceRecords.Any())
            {
                return new List<ShowAttendanceRecordResponse>();
            }

            if (!string.IsNullOrWhiteSpace(username))
            {
                attendanceRecords = attendanceRecords
                    .Where(a => a.Applicationuser != null &&
                                a.Applicationuser.FullName.Contains(username, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            if (date.HasValue)
            {
                attendanceRecords = attendanceRecords
                    .Where(a => a.Date.Date == date.Value.Date)
                    .ToList();
            }

            if (isLeaveDay.HasValue)
            {
                attendanceRecords = attendanceRecords
                    .Where(a => a.IsLeaveDay == isLeaveDay.Value)
                    .ToList();
            }

            return attendanceRecords.Select(a => new ShowAttendanceRecordResponse
            {
                Id = a.Id,
                Username = a.Applicationuser?.FullName ?? string.Empty,
                Date = a.Date,
                CheckInTime = a.CheckInTime,
                CheckOutTime = a.CheckOutTime,
                Status = a.Status.ToString(),
                IsLeaveDay = a.IsLeaveDay,
                IsDeleted = a.IsDeleted
            }).ToList();
        }

        public async Task<ShowAttendanceRecordResponse?> ShowAttendanceRecordById(int id)
        {
            var attendanceRecord = await _attendanceRecordRepository.GetByIdAsync(
                a => a.Id == id && a.IsDeleted != true,
                includes: [a => a.Applicationuser, a => a.Cards]);

            if (attendanceRecord == null)
            {
                return null;
            }

            var ownerName = attendanceRecord.Applicationuser?.FullName ?? string.Empty;

            return new ShowAttendanceRecordResponse
            {
                Id = attendanceRecord.Id,
                Username = ownerName,
                Date = attendanceRecord.Date,
                CheckInTime = attendanceRecord.CheckInTime,
                CheckOutTime = attendanceRecord.CheckOutTime,
                Status = attendanceRecord.Status.ToString(),
                IsLeaveDay = attendanceRecord.IsLeaveDay,
                IsDeleted = attendanceRecord.IsDeleted,
                Cards = attendanceRecord.Cards
                    .Select(c => MapCardResponse(c, c.ApplicationUser?.FullName ?? ownerName))
                    .ToList()
            };

        }
        private static ShowCardResponse MapCardResponse(Card card, string userName)
        {
            return new ShowCardResponse
            {
                Id = card.Id,
                userName = userName,
                Color = card.Color.ToString(),
                Source = card.Source,
                Status = card.Status.ToString(),
                IssuedAt = card.IssuedAt
            };
        }
        public async Task<List<ShowCardResponse>> ShowAllCard(string? username, string? color, string? status, DateTime? date)
        {
            var cards = await _cardRepository.GetAllAsync(
                orderBy: q => q.OrderByDescending(c => c.IssuedAt),
                includes: [c => c.ApplicationUser]);

            if (cards == null || !cards.Any())
            {
                return new List<ShowCardResponse>();
            }

            if (!string.IsNullOrWhiteSpace(username))
            {
                cards = cards
                    .Where(c => c.ApplicationUser != null &&
                                c.ApplicationUser.FullName.Contains(username, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            if (!string.IsNullOrWhiteSpace(color))
            {
                if (!Enum.TryParse<CardColor>(color, true, out var parsedColor) ||
                    !Enum.IsDefined(parsedColor))
                {
                    return new List<ShowCardResponse>();
                }

                cards = cards.Where(c => c.Color == parsedColor).ToList();
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                if (!Enum.TryParse<CardStatus>(status, true, out var parsedStatus) ||
                    !Enum.IsDefined(parsedStatus))
                {
                    return new List<ShowCardResponse>();
                }

                cards = cards.Where(c => c.Status == parsedStatus).ToList();
            }

            if (date.HasValue)
            {
                cards = cards
                    .Where(c => c.IssuedAt.Date == date.Value.Date)
                    .ToList();
            }

            return cards
                .Select(c => MapCardResponse(c, c.ApplicationUser?.FullName ?? string.Empty))
                .ToList();
        }

        public async Task<ShowCardResponse?> ShowCardById(int id)
        {
            var card = await _cardRepository.GetByIdAsync(
                c => c.Id == id,
                includes: [c => c.ApplicationUser]);

            if (card == null)
            {
                return null;
            }

            return MapCardResponse(card, card.ApplicationUser?.FullName ?? string.Empty);
        }

    }
}
