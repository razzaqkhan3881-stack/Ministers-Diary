using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Ministers_Diary.Models
{
    public class MinisterMeeting
    {
        public int Id { get; set; }
        public string DayNumber { get; set; }
        public string MonthShort { get; set; }
        public string FullDate { get; set; }
        public string TimeRange { get; set; }
        public string Venue { get; set; }
        public string Title { get; set; }
        public string Status { get; set; } // Pending confirmation, Confirmed, Cancelled, Changed
        public string WithPerson { get; set; }
        public string AttendeeEmail { get; set; }
        public string Notes { get; set; }
        public string Priority { get; set; }
    }

    public class FreeTimeSlot
    {
        public int Id { get; set; }
        public string DayLabel { get; set; }
        public string TimeRange { get; set; }
        public string Status { get; set; } // Free, Booked
        public string MeetingTitle { get; set; }
    }

    public class MinisterDashboardViewModel
    {
        public string MinisterName { get; set; } = "Hon. M. Qureshi";
        public string TodayHeader { get; set; } = "Mon, 5 Oct 26 · Islamabad";
        public int TotalMeetings { get; set; }
        public int TodayCount { get; set; }
        public int ThisWeekCount { get; set; }
        public int FreeSlotsCount { get; set; }
        public int UnreadAlertsCount { get; set; } = 2;
        public List<MinisterMeeting> TodaysMeetings { get; set; } = new List<MinisterMeeting>();
    }

    public class AskPaMeetingViewModel
    {
        [Required]
        [Display(Name = "Who do you want to meet?")]
        public string TargetOfficial { get; set; } = "Foreign Minister · Foreign Affairs";

        [Display(Name = "Preferred day")]
        public string PreferredDay { get; set; } = "Tomorrow";

        [Required(ErrorMessage = "Please enter the meeting purpose.")]
        [Display(Name = "Purpose")]
        public string Purpose { get; set; } = "Discuss the bilateral trade agreement.";

        [Display(Name = "Priority")]
        public string Priority { get; set; } = "Normal";
    }

    public class MinisterDiaryViewModel
    {
        public string SelectedDay { get; set; } = "05";
        public string SelectedDayHeading { get; set; } = "Monday, 5 October";
        public List<MinisterMeeting> Meetings { get; set; } = new List<MinisterMeeting>();
    }

    public class MinisterFreeTimeViewModel
    {
        public string Filter { get; set; } = "All";
        public int FreeCount { get; set; }
        public int BookedCount { get; set; }
        public List<FreeTimeSlot> Slots { get; set; } = new List<FreeTimeSlot>();
    }
}

