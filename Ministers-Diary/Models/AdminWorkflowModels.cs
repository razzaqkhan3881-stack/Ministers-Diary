using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Ministers_Diary.Models
{
    public class MinisterTransitionViewModel
    {
        public int Step { get; set; } = 1;

        // Outgoing minister
        public string OutgoingName { get; set; } = "Minister A";
        public string OutgoingPortfolio { get; set; } = "Ministry of Planning";
        public bool OutgoingIsActive { get; set; } = true;
        public int HeldAppointmentsCount { get; set; } = 20;

        [Display(Name = "End date")]
        public string EndDate { get; set; } = "2026-09-30";

        [Display(Name = "Reason")]
        public string Reason { get; set; } = "Reshuffle";

        // Incoming minister
        [Display(Name = "Name")]
        public string IncomingName { get; set; } = "Minister B";

        [Display(Name = "Portfolio")]
        public string IncomingPortfolio { get; set; } = "Ministry of Finance";

        [Display(Name = "Email")]
        public string IncomingEmail { get; set; } = "minister.b@gov.pk";

        [Display(Name = "Start date")]
        public string StartDate { get; set; } = "2026-10-01";
    }

    public class PaCandidate
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Initials { get; set; }
        public bool IsAvailable { get; set; }
        public string CurrentAssignment { get; set; }
    }

    public class SecretariatMember
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Title { get; set; }
        public string Initials { get; set; }
        public bool IsSelected { get; set; }
        public string Permission { get; set; }
    }

    public class SetupDiaryViewModel
    {
        public int Step { get; set; } = 1;
        public string MinisterName { get; set; } = "Minister B";
        public string Portfolio { get; set; } = "Ministry of Finance";
        public string StartDate { get; set; } = "01 Oct 2026";
        public string SearchQuery { get; set; }
        public int SelectedPaId { get; set; } = 2;
        public string SelectedPaName { get; set; } = "Hina Raza";
        public List<PaCandidate> PaCandidates { get; set; } = new List<PaCandidate>();
        public List<SecretariatMember> SecretariatStaff { get; set; } = new List<SecretariatMember>();
    }

    public class FutureAppointmentItem
    {
        public int Id { get; set; }
        public string DayNumber { get; set; }
        public string MonthShort { get; set; }
        public string Status { get; set; } // Pending, Cancelled, Rescheduled, Transferred
        public string Title { get; set; }
        public string TimeAndVenue { get; set; }
        public string Priority { get; set; } // HIGH, URGENT, NORMAL, LOW
    }

    public class FutureAppointmentsViewModel
    {
        public string MinisterName { get; set; } = "Minister A";
        public int TotalCount { get; set; }
        public int DecidedCount { get; set; }
        public int PendingCount { get; set; }
        public int CancelledCount { get; set; }
        public int RescheduledCount { get; set; }
        public int TransferredCount { get; set; }
        public string StatusFilter { get; set; } = "All";
        public List<FutureAppointmentItem> Appointments { get; set; } = new List<FutureAppointmentItem>();
    }

    public class AuditLogEntry
    {
        public int Id { get; set; }
        public string Action { get; set; }
        public string Summary { get; set; }
        public string Category { get; set; } // User, Meetings, Changeover
        public string RoleBadge { get; set; }
        public string UserName { get; set; }
        public string UserRole { get; set; }
        public string DateAndTime { get; set; }
        public string AffectedRecord { get; set; }
        public string OldValue { get; set; }
        public string NewValue { get; set; }
        public string Device { get; set; }
        public string IpAddress { get; set; }
    }

    public class AuditLogViewModel
    {
        public string SearchQuery { get; set; }
        public string CategoryFilter { get; set; } = "All";
        public List<AuditLogEntry> Entries { get; set; } = new List<AuditLogEntry>();
    }
}

