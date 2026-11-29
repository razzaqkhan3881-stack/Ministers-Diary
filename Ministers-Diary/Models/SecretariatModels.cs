using System.Collections.Generic;

namespace Ministers_Diary.Models
{
    public class SecretariatMeetingItem
    {
        public int Id { get; set; }
        public string DayNumber { get; set; }
        public string MonthShort { get; set; }
        public string Status { get; set; } // Accepted, Scheduled, Rescheduled, Cancelled
        public string Title { get; set; }
        public string TimeAndVenue { get; set; }
        public string FullDate { get; set; }
        public string TimeRange { get; set; }
        public string Venue { get; set; }
        public string WithPerson { get; set; }
        public string ScheduledBy { get; set; }
        public string Notes { get; set; }
    }

    public class SecretariatDashboardViewModel
    {
        public int MeetingsCount { get; set; } = 7;
        public int RescheduleCount { get; set; } = 3;
        public int CancelCount { get; set; } = 1;
        public int ScheduleCount { get; set; } = 2;
        public int UnreadAlerts { get; set; } = 3;
        public List<SecretariatMeetingItem> Meetings { get; set; } = new List<SecretariatMeetingItem>();
    }

    public class SecretariatScheduleViewModel
    {
        public string StatusFilter { get; set; } = "All";
        public List<SecretariatMeetingItem> Meetings { get; set; } = new List<SecretariatMeetingItem>();
    }
}

