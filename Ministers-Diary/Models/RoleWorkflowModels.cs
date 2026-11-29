using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Ministers_Diary.Models
{
    public class ChangeMeetingViewModel
    {
        public int MeetingId { get; set; }
        public string Title { get; set; }
        public string DayNumber { get; set; }
        public string MonthShort { get; set; }
        public string CurrentTimeAndVenue { get; set; }
        public int SelectedSlotId { get; set; } = 1;
        public string Reason { get; set; } = "Clash with another commitment";
        public List<FreeTimeSlot> AvailableSlots { get; set; } = new List<FreeTimeSlot>();
    }

    public class InheritedMeetingItem
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string DateAndTime { get; set; }
        public string Venue { get; set; }
        public string Status { get; set; } // Pending, Kept, Rescheduled, Cancelled
    }

    public class InheritedMeetingsViewModel
    {
        public string FromMinister { get; set; } = "Hon. A. Abbas";
        public int TotalCount { get; set; } = 6;
        public int ReviewedCount { get; set; }
        public List<InheritedMeetingItem> Meetings { get; set; } = new List<InheritedMeetingItem>();
    }

    public class AlertItem
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }
        public string TimeLabel { get; set; }
        public string Category { get; set; } // Unread, Requests, Info
        public bool IsUnread { get; set; }
        public string TargetUrl { get; set; }
    }

    public class AlertsViewModel
    {
        public string Filter { get; set; } = "All";
        public int UnreadCount { get; set; }
        public List<AlertItem> Alerts { get; set; } = new List<AlertItem>();
    }

    public class RoleProfileViewModel
    {
        public string HeaderTitle { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public string AccountStatus { get; set; } = "Active • Verified";
        public string Initials { get; set; } = "AM";
        public string NavType { get; set; } // Minister, PA, PM
    }

    // ==================== PA MODULE ====================
    public class PaDashboardViewModel
    {
        public string PaName { get; set; } = "Ahmed Ali";
        public string DateLocation { get; set; } = "Mon, 5 Oct 26 · Islamabad";
        public int NewSlotsCount { get; set; } = 4;
        public int RescheduleCount { get; set; } = 3;
        public int CancelCount { get; set; } = 1;
        public int ScheduleCount { get; set; } = 2;
        public int FreeSlotsThisWeek { get; set; } = 4;
        public int UnreadAlerts { get; set; } = 3;
        public string IncomingRequestText { get; set; } = "Minister X wants to meet Hon. M. Qureshi";
        public string IncomingRequestTime { get; set; } = "6 Oct · 11:00–12:00";
        public string ChangedMeetingTitle { get; set; } = "Education reform briefing";
        public string ChangedMeetingSub { get; set; } = "Moved to 7 Oct · 10:00–11:00";
    }

    public class PaSharedDiaryViewModel
    {
        public string SelectedDay { get; set; } = "05";
        public string SelectedDayHeading { get; set; } = "Monday, 5 October";
        public List<FreeTimeSlot> FreeSlots { get; set; } = new List<FreeTimeSlot>();
        public List<MinisterMeeting> Meetings { get; set; } = new List<MinisterMeeting>();
    }

    public class PaAddFreeSlotsViewModel
    {
        public string SelectedDay { get; set; } = "05";
        public string StartTime { get; set; } = "11:00";
        public string EndTime { get; set; } = "12:00";
        public string RepeatMode { get; set; } = "Once";
        public List<FreeTimeSlot> DraftSlots { get; set; } = new List<FreeTimeSlot>();
    }

    public class PaScheduleMeetingViewModel
    {
        public string SelectedSlotText { get; set; } = "Mon, 5 October 2026 · 11:00–12:00 · Free slot";
        [Required]
        public string MeetingTitle { get; set; } = "Higher education consultation";
        [Required]
        public string AttendeeName { get; set; } = "Dr. Bilal Raza";
        public string Organisation { get; set; } = "HEC Pakistan";
        [Required, EmailAddress]
        public string AttendeeEmail { get; set; } = "bilal.raza@hec.gov.pk";
        public string StartTime { get; set; } = "11:00";
        public string EndTime { get; set; } = "12:00";
        public string Venue { get; set; } = "Committee Room 2, Islamabad";
        public string Notes { get; set; } = "Discuss university access and the HEC funding framework for FY 2026-27.";
    }

    public class PaMeetingRequestItem
    {
        public int Id { get; set; }
        public string Direction { get; set; } // Incoming, Sent
        public string Status { get; set; } // Pending, Confirmed, Rejected
        public string Title { get; set; }
        public string TimeText { get; set; }
        public string Purpose { get; set; }
    }

    public class PaMeetingRequestsViewModel
    {
        public string Tab { get; set; } = "Incoming";
        public List<PaMeetingRequestItem> Requests { get; set; } = new List<PaMeetingRequestItem>();
    }

    public class PaRequestMeetingViewModel
    {
        public string TargetMinister { get; set; } = "Hon. Minister X · Ministry of Energy";
        public int SelectedSlotId { get; set; } = 1;
        [Required]
        public string Purpose { get; set; } = "Budget alignment meeting";
        public List<FreeTimeSlot> TargetFreeSlots { get; set; } = new List<FreeTimeSlot>();
    }

    // ==================== PM MODULE ====================
    public class CabinetMeetingItem
    {
        public int Id { get; set; }
        public string DayNumber { get; set; }
        public string MonthShort { get; set; }
        public string Title { get; set; }
        public string FullDate { get; set; }
        public string TimeRange { get; set; }
        public string Venue { get; set; }
        public string AttendeesLabel { get; set; }
        public string Agenda { get; set; }
    }

    public class OverriddenMeetingItem
    {
        public string Title { get; set; }
        public string MinisterAndTime { get; set; }
    }

    public class PmDashboardViewModel
    {
        public int CabinetCount { get; set; } = 3;
        public int ThisWeekCount { get; set; } = 1;
        public int MinistersCount { get; set; } = 24;
        public int OverriddenCount { get; set; } = 5;
        public int UnreadAlerts { get; set; } = 2;
        public List<CabinetMeetingItem> UpcomingMeetings { get; set; } = new List<CabinetMeetingItem>();
    }

    public class PmCreateCabinetViewModel
    {
        [Required]
        public string Title { get; set; } = "Federal Cabinet meeting";
        public string Date { get; set; } = "2026-10-06";
        public string StartTime { get; set; } = "10:00";
        public string EndTime { get; set; } = "12:00";
        public string Venue { get; set; } = "Cabinet Room, Islamabad";
        public string AttendeesScope { get; set; } = "All ministers (24)";
        public string Agenda { get; set; } = "Budget approval and energy policy.";
        public int ClashMeetingsCount { get; set; } = 5;
        public int ClashMinistersCount { get; set; } = 3;
    }

    public class PmCabinetDetailsViewModel
    {
        public CabinetMeetingItem Meeting { get; set; }
        public List<OverriddenMeetingItem> OverriddenMeetings { get; set; } = new List<OverriddenMeetingItem>();
    }
}

