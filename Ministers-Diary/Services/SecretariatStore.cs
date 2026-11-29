using System;
using System.Collections.Generic;
using System.Linq;
using Ministers_Diary.Models;

namespace Ministers_Diary.Services
{
    public static class SecretariatStore
    {
        private static readonly List<SecretariatMeetingItem> _meetings = new List<SecretariatMeetingItem>
        {
            new SecretariatMeetingItem
            {
                Id = 1, DayNumber = "05", MonthShort = "OCT", Status = "Accepted",
                Title = "Education reform briefing", TimeAndVenue = "10:00–11:00 · Committee Room 2",
                FullDate = "Monday, 5 October 2026", TimeRange = "10:00–11:00 · 1 hour",
                Venue = "Committee Room 2, Islamabad", WithPerson = "Dr. Sara Ahmed",
                ScheduledBy = "Ayesha Khan · Personal Assistant",
                Notes = "Review the national education reform roadmap and provincial implementation."
            },
            new SecretariatMeetingItem
            {
                Id = 2, DayNumber = "07", MonthShort = "OCT", Status = "Rescheduled",
                Title = "Energy sector update", TimeAndVenue = "13:00–14:00 · Committee Room 1",
                FullDate = "Wednesday, 7 October 2026", TimeRange = "13:00–14:00 · 1 hour",
                Venue = "Committee Room 1, Islamabad", WithPerson = "Secretary Energy",
                ScheduledBy = "Ayesha Khan · Personal Assistant",
                Notes = "Grid modernization and tariff review briefing."
            },
            new SecretariatMeetingItem
            {
                Id = 3, DayNumber = "05", MonthShort = "OCT", Status = "Cancelled",
                Title = "District health review", TimeAndVenue = "16:00–17:00 · Committee Room 1",
                FullDate = "Monday, 5 October 2026", TimeRange = "16:00–17:00 · 1 hour",
                Venue = "Committee Room 1, Islamabad", WithPerson = "DG Health",
                ScheduledBy = "Ayesha Khan · Personal Assistant",
                Notes = "Cancelled; PA notified all attendees."
            },
            new SecretariatMeetingItem
            {
                Id = 4, DayNumber = "06", MonthShort = "OCT", Status = "Scheduled",
                Title = "FY 2026–27 budget review", TimeAndVenue = "09:00–10:30 · Finance Division",
                FullDate = "Tuesday, 6 October 2026", TimeRange = "09:00–10:30 · 90 mins",
                Venue = "Finance Division, Islamabad", WithPerson = "Finance Secretary",
                ScheduledBy = "Ayesha Khan · Personal Assistant",
                Notes = "Quarterly fiscal allocation review."
            },
            new SecretariatMeetingItem
            {
                Id = 5, DayNumber = "08", MonthShort = "OCT", Status = "Cancelled",
                Title = "District health review", TimeAndVenue = "16:00–17:00 · Committee Room 1",
                FullDate = "Thursday, 8 October 2026", TimeRange = "16:00–17:00 · 1 hour",
                Venue = "Committee Room 1, Islamabad", WithPerson = "DG Health",
                ScheduledBy = "Ayesha Khan · Personal Assistant",
                Notes = "Rescheduled to next week."
            }
        };

        private static readonly List<AlertItem> _alerts = new List<AlertItem>
        {
            new AlertItem { Id = 1, Title = "Cabinet meeting scheduled", Message = "6 Oct, 10:00, Cabinet Room. Ministers' meetings at this time are overridden.", TimeLabel = "Today · 09:05", Category = "Unread", IsUnread = true },
            new AlertItem { Id = 2, Title = "Meeting changed", Message = "Education reform briefing moved to 7 Oct, 10:00–11:00.", TimeLabel = "Today · 08:50", Category = "Unread", IsUnread = true },
            new AlertItem { Id = 3, Title = "Meeting cancelled", Message = "District health review · 5 Oct, 16:00. The attendee is informed by the PA.", TimeLabel = "Today · 08:35", Category = "Unread", IsUnread = true },
            new AlertItem { Id = 4, Title = "Meeting confirmed", Message = "Hon. M. Qureshi confirmed Higher education consultation, 5 Oct 11:00.", TimeLabel = "Yesterday · 16:20", Category = "Requests", IsUnread = false }
        };

        public static SecretariatDashboardViewModel GetDashboard()
        {
            return new SecretariatDashboardViewModel
            {
                Meetings = _meetings.Take(4).ToList()
            };
        }

        public static SecretariatScheduleViewModel GetSchedule(string status)
        {
            var f = string.IsNullOrWhiteSpace(status) ? "All" : status;
            IEnumerable<SecretariatMeetingItem> list = _meetings;
            if (!string.Equals(f, "All", StringComparison.OrdinalIgnoreCase))
            {
                list = list.Where(m => string.Equals(m.Status, f, StringComparison.OrdinalIgnoreCase));
            }

            return new SecretariatScheduleViewModel
            {
                StatusFilter = f,
                Meetings = list.ToList()
            };
        }

        public static SecretariatMeetingItem GetMeetingById(int id)
        {
            return _meetings.FirstOrDefault(m => m.Id == id) ?? _meetings.First();
        }

        public static AlertsViewModel GetAlerts(string filter)
        {
            var f = string.IsNullOrWhiteSpace(filter) ? "All" : filter;
            IEnumerable<AlertItem> list = _alerts;
            if (string.Equals(f, "Unread", StringComparison.OrdinalIgnoreCase))
            {
                list = list.Where(a => a.IsUnread);
            }
            else if (string.Equals(f, "Requests", StringComparison.OrdinalIgnoreCase))
            {
                list = list.Where(a => string.Equals(a.Category, "Requests", StringComparison.OrdinalIgnoreCase));
            }

            return new AlertsViewModel
            {
                Filter = f,
                UnreadCount = _alerts.Count(a => a.IsUnread),
                Alerts = list.ToList()
            };
        }
    }
}

