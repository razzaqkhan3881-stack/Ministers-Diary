using System.Collections.Generic;

namespace Ministers_Diary.Models
{
    public class NotificationItem
    {
        public string Title { get; set; }
        public string TimeAgo { get; set; }
        public bool IsUnread { get; set; }
    }

    public class AdminDashboardViewModel
    {
        public string AdminName { get; set; }
        public int TotalUsers { get; set; }
        public int ActiveUsers { get; set; }
        public int InactiveUsers { get; set; }
        public int DiaryCount { get; set; }
        public int UnreadNotificationsCount { get; set; }
        public List<NotificationItem> Notifications { get; set; } = new List<NotificationItem>();
    }
}

