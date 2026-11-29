using System;
using System.Collections.Generic;
using System.Linq;
using Ministers_Diary.Models;

namespace Ministers_Diary.Services
{
    /// <summary>
    /// Thread-safe in-memory store for Admin changeover, diary setup, appointments, audit log, and Minister screens.
    /// </summary>
    public static class WorkflowAppStore
    {
        private static readonly object SyncRoot = new object();
        private static int _nextMeetingId = 10;

        private static readonly MinisterTransitionViewModel _transition = new MinisterTransitionViewModel();

        private static readonly List<PaCandidate> _paCandidates = new List<PaCandidate>
        {
            new PaCandidate { Id = 1, FullName = "Farhan Ahmed", Initials = "FA", IsAvailable = false, CurrentAssignment = "Already assigned to Minister A" },
            new PaCandidate { Id = 2, FullName = "Hina Raza", Initials = "HR", IsAvailable = true, CurrentAssignment = "Available" },
            new PaCandidate { Id = 3, FullName = "Usman Ali", Initials = "UA", IsAvailable = true, CurrentAssignment = "Available" },
            new PaCandidate { Id = 4, FullName = "Ahmed Ali", Initials = "AA", IsAvailable = true, CurrentAssignment = "Available" }
        };

        private static readonly List<SecretariatMember> _secretariat = new List<SecretariatMember>
        {
            new SecretariatMember { Id = 1, FullName = "Imran Khan", Title = "Secretary", Initials = "IK", IsSelected = true, Permission = "View with notes" },
            new SecretariatMember { Id = 2, FullName = "Sana Malik", Title = "Deputy Secretary", Initials = "SM", IsSelected = true, Permission = "View only" },
            new SecretariatMember { Id = 3, FullName = "Bilal Shah", Title = "Assistant Secretary", Initials = "BS", IsSelected = true, Permission = "Configurable" }
        };

        private static readonly List<FutureAppointmentItem> _futureAppointments = new List<FutureAppointmentItem>
        {
            new FutureAppointmentItem { Id = 1, DayNumber = "01", MonthShort = "OCT", Status = "Pending", Title = "Cabinet Briefing on Energy Infrastructure", TimeAndVenue = "09:00–10:00 · Cabinet Room", Priority = "HIGH" },
            new FutureAppointmentItem { Id = 2, DayNumber = "01", MonthShort = "OCT", Status = "Pending", Title = "Meeting with XYZ Corporation", TimeAndVenue = "10:15–11:00 · Conference Room 3", Priority = "HIGH" },
            new FutureAppointmentItem { Id = 3, DayNumber = "02", MonthShort = "OCT", Status = "Pending", Title = "Delegation visit from Asian Development Bank", TimeAndVenue = "11:00–12:30 · Main Hall", Priority = "URGENT" },
            new FutureAppointmentItem { Id = 4, DayNumber = "02", MonthShort = "OCT", Status = "Rescheduled", Title = "Budget review with Finance Division", TimeAndVenue = "14:00–15:00 · Minister's Office", Priority = "NORMAL" },
            new FutureAppointmentItem { Id = 5, DayNumber = "02", MonthShort = "OCT", Status = "Transferred", Title = "Meeting with ABC Ltd", TimeAndVenue = "16:00–16:45 · Room 2", Priority = "LOW" }
        };

        private static readonly List<AuditLogEntry> _auditLogs = new List<AuditLogEntry>
        {
            new AuditLogEntry
            {
                Id = 1, Action = "Account created", Summary = "Hina Raza · PA account created",
                Category = "User", RoleBadge = "PA", UserName = "Hina Raza", UserRole = "PA",
                DateAndTime = "30 Sep 2026, 10:00 AM", AffectedRecord = "User account · hina.raza@gov.pk",
                OldValue = "None", NewValue = "Active PA", Device = "Chrome 129 · Windows 11", IpAddress = "10.12.4.28"
            },
            new AuditLogEntry
            {
                Id = 2, Action = "Role changed", Summary = "Bilal Shah · Assistant Secretary → Secretary",
                Category = "User", RoleBadge = "SECRETARIAT", UserName = "Bilal Shah", UserRole = "Secretary",
                DateAndTime = "30 Sep 2026, 9:40 AM", AffectedRecord = "User account · bilal.shah@gov.pk",
                OldValue = "Assistant Secretary", NewValue = "Secretary", Device = "Chrome 129 · Windows 11", IpAddress = "10.12.4.28"
            },
            new AuditLogEntry
            {
                Id = 3, Action = "User deactivated", Summary = "Sana Malik · Active → Inactive",
                Category = "Changeover", RoleBadge = "SECRETARIAT", UserName = "Sana Malik", UserRole = "Deputy Secretary",
                DateAndTime = "30 Sep 2026, 9:15 AM", AffectedRecord = "User account · sana.malik@gov.pk",
                OldValue = "Active", NewValue = "Inactive", Device = "Chrome 129 · Windows 11", IpAddress = "10.12.4.28"
            },
            new AuditLogEntry
            {
                Id = 4, Action = "Password reset", Summary = "Farhan Ahmed · Temporary password issued",
                Category = "Meetings", RoleBadge = "PA", UserName = "Farhan Ahmed", UserRole = "PA",
                DateAndTime = "30 Sep 2026, 9:00 AM", AffectedRecord = "User account · farhan.ahmed@gov.pk",
                OldValue = "Expired", NewValue = "Temporary Password", Device = "Chrome 129 · Windows 11", IpAddress = "10.12.4.28"
            }
        };

        private static readonly List<MinisterMeeting> _ministerMeetings = new List<MinisterMeeting>
        {
            new MinisterMeeting
            {
                Id = 1, DayNumber = "05", MonthShort = "OCT", FullDate = "Monday, 5 October 2026",
                TimeRange = "10:00–11:00 · 1 hour", Venue = "Committee Room 2, Islamabad",
                Title = "Education reform briefing", Status = "Pending confirmation",
                WithPerson = "Dr. Sara Ahmed", AttendeeEmail = "sara.ahmed@moent.gov.pk",
                Notes = "Review the national education reform roadmap and provincial implementation.", Priority = "Normal"
            },
            new MinisterMeeting
            {
                Id = 2, DayNumber = "05", MonthShort = "OCT", FullDate = "Monday, 5 October 2026",
                TimeRange = "14:00–15:00", Venue = "Minister's Office",
                Title = "Transport policy discussion", Status = "Confirmed",
                WithPerson = "Secretary Transport", AttendeeEmail = "sec.transport@gov.pk",
                Notes = "Inter-provincial corridor alignment and metro expansion.", Priority = "High"
            },
            new MinisterMeeting
            {
                Id = 3, DayNumber = "05", MonthShort = "OCT", FullDate = "Monday, 5 October 2026",
                TimeRange = "16:00–17:00", Venue = "Committee Room 1",
                Title = "District health review", Status = "Cancelled",
                WithPerson = "DG Health", AttendeeEmail = "dg.health@gov.pk",
                Notes = "Slot is free again.", Priority = "Normal"
            }
        };

        private static readonly List<FreeTimeSlot> _freeSlots = new List<FreeTimeSlot>
        {
            new FreeTimeSlot { Id = 1, DayLabel = "MON 5 OCT", TimeRange = "09:00–10:00", Status = "Free" },
            new FreeTimeSlot { Id = 2, DayLabel = "MON 5 OCT", TimeRange = "10:00–11:00", Status = "Booked", MeetingTitle = "Education reform briefing" },
            new FreeTimeSlot { Id = 3, DayLabel = "MON 5 OCT", TimeRange = "11:00–12:00", Status = "Free" },
            new FreeTimeSlot { Id = 4, DayLabel = "TUE 6 OCT", TimeRange = "11:00–12:00", Status = "Free" },
            new FreeTimeSlot { Id = 5, DayLabel = "TUE 6 OCT", TimeRange = "14:00–15:00", Status = "Booked", MeetingTitle = "Transport policy discussion" },
            new FreeTimeSlot { Id = 6, DayLabel = "WED 7 OCT", TimeRange = "10:00–11:00", Status = "Free" }
        };

        // --- Minister Changeover ---
        public static MinisterTransitionViewModel GetTransition(int step)
        {
            lock (SyncRoot)
            {
                return new MinisterTransitionViewModel
                {
                    Step = step,
                    OutgoingName = _transition.OutgoingName,
                    OutgoingPortfolio = _transition.OutgoingPortfolio,
                    OutgoingIsActive = _transition.OutgoingIsActive,
                    HeldAppointmentsCount = _transition.HeldAppointmentsCount,
                    EndDate = _transition.EndDate,
                    Reason = _transition.Reason,
                    IncomingName = _transition.IncomingName,
                    IncomingPortfolio = _transition.IncomingPortfolio,
                    IncomingEmail = _transition.IncomingEmail,
                    StartDate = _transition.StartDate
                };
            }
        }

        public static void DeactivateOutgoingMinister(string endDate, string reason)
        {
            lock (SyncRoot)
            {
                _transition.OutgoingIsActive = false;
                if (!string.IsNullOrWhiteSpace(endDate)) _transition.EndDate = endDate;
                if (!string.IsNullOrWhiteSpace(reason)) _transition.Reason = reason;
            }
        }

        public static void SaveIncomingMinister(MinisterTransitionViewModel model)
        {
            lock (SyncRoot)
            {
                _transition.IncomingName = model.IncomingName;
                _transition.IncomingPortfolio = model.IncomingPortfolio;
                _transition.IncomingEmail = model.IncomingEmail;
                _transition.StartDate = model.StartDate;
            }
        }

        // --- Setup Diary ---
        public static SetupDiaryViewModel GetSetupDiary(int step, string search = "")
        {
            lock (SyncRoot)
            {
                var pas = _paCandidates.AsEnumerable();
                if (!string.IsNullOrWhiteSpace(search))
                {
                    pas = pas.Where(p => p.FullName.IndexOf(search.Trim(), StringComparison.OrdinalIgnoreCase) >= 0);
                }

                var selectedPa = _paCandidates.FirstOrDefault(p => p.Id == _transition.Step) ?? _paCandidates[1];
                return new SetupDiaryViewModel
                {
                    Step = step,
                    MinisterName = _transition.IncomingName,
                    Portfolio = _transition.IncomingPortfolio,
                    StartDate = "01 Oct 2026",
                    SearchQuery = search,
                    SelectedPaId = selectedPa.Id,
                    SelectedPaName = selectedPa.FullName,
                    PaCandidates = pas.ToList(),
                    SecretariatStaff = _secretariat.ToList()
                };
            }
        }

        public static void SelectPa(int paId)
        {
            lock (SyncRoot)
            {
                _transition.Step = paId;
            }
        }

        public static void UpdateSecretariatPermissions(int[] selectedIds, Dictionary<int, string> permissions)
        {
            lock (SyncRoot)
            {
                var selectedSet = new HashSet<int>(selectedIds ?? new int[0]);
                foreach (var member in _secretariat)
                {
                    member.IsSelected = selectedSet.Contains(member.Id);
                    if (permissions != null && permissions.ContainsKey(member.Id))
                    {
                        member.Permission = permissions[member.Id];
                    }
                }
            }
        }

        // --- Future Appointments ---
        public static FutureAppointmentsViewModel GetFutureAppointments(string status = "All")
        {
            lock (SyncRoot)
            {
                IEnumerable<FutureAppointmentItem> list = _futureAppointments;
                if (!string.IsNullOrWhiteSpace(status) && !string.Equals(status, "All", StringComparison.OrdinalIgnoreCase))
                {
                    list = list.Where(a => string.Equals(a.Status, status, StringComparison.OrdinalIgnoreCase));
                }

                return new FutureAppointmentsViewModel
                {
                    MinisterName = _transition.OutgoingName,
                    TotalCount = 20,
                    DecidedCount = _futureAppointments.Count(a => a.Status != "Pending") + 6,
                    PendingCount = _futureAppointments.Count(a => a.Status == "Pending") + 9,
                    CancelledCount = _futureAppointments.Count(a => a.Status == "Cancelled") + 3,
                    RescheduledCount = _futureAppointments.Count(a => a.Status == "Rescheduled") + 2,
                    TransferredCount = _futureAppointments.Count(a => a.Status == "Transferred") + 1,
                    StatusFilter = string.IsNullOrWhiteSpace(status) ? "All" : status,
                    Appointments = list.ToList()
                };
            }
        }

        public static void UpdateFutureAppointmentsStatus(int[] ids, string newStatus)
        {
            lock (SyncRoot)
            {
                if (ids == null) return;
                var set = new HashSet<int>(ids);
                foreach (var item in _futureAppointments.Where(a => set.Contains(a.Id)))
                {
                    item.Status = newStatus;
                }
            }
        }

        // --- Audit Log ---
        public static AuditLogViewModel GetAuditLog(string search = "", string category = "All")
        {
            lock (SyncRoot)
            {
                IEnumerable<AuditLogEntry> list = _auditLogs;
                if (!string.IsNullOrWhiteSpace(search))
                {
                    var term = search.Trim();
                    list = list.Where(e =>
                        e.Action.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        e.Summary.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0);
                }

                if (!string.IsNullOrWhiteSpace(category) && !string.Equals(category, "All", StringComparison.OrdinalIgnoreCase))
                {
                    list = list.Where(e => string.Equals(e.Category, category, StringComparison.OrdinalIgnoreCase));
                }

                return new AuditLogViewModel
                {
                    SearchQuery = search,
                    CategoryFilter = string.IsNullOrWhiteSpace(category) ? "All" : category,
                    Entries = list.ToList()
                };
            }
        }

        // --- Minister Screens ---
        public static MinisterDashboardViewModel GetMinisterDashboard()
        {
            lock (SyncRoot)
            {
                return new MinisterDashboardViewModel
                {
                    TotalMeetings = _ministerMeetings.Count + 5,
                    TodayCount = _ministerMeetings.Count,
                    ThisWeekCount = 4,
                    FreeSlotsCount = _freeSlots.Count(s => s.Status == "Free") + 1,
                    TodaysMeetings = _ministerMeetings.ToList()
                };
            }
        }

        public static MinisterMeeting GetMeetingById(int id)
        {
            lock (SyncRoot)
            {
                return _ministerMeetings.FirstOrDefault(m => m.Id == id) ?? _ministerMeetings.First();
            }
        }

        public static void UpdateMeetingStatus(int id, string status)
        {
            lock (SyncRoot)
            {
                var meeting = _ministerMeetings.FirstOrDefault(m => m.Id == id);
                if (meeting != null)
                {
                    meeting.Status = status;
                }
            }
        }

        public static void AddMeetingRequest(AskPaMeetingViewModel model)
        {
            lock (SyncRoot)
            {
                _ministerMeetings.Insert(0, new MinisterMeeting
                {
                    Id = _nextMeetingId++,
                    DayNumber = "06",
                    MonthShort = "OCT",
                    FullDate = model.PreferredDay == "Today" ? "Monday, 5 October 2026" : "Tuesday, 6 October 2026",
                    TimeRange = "11:30–12:30",
                    Venue = "To be scheduled by PA",
                    Title = model.Purpose,
                    Status = "Pending confirmation",
                    WithPerson = model.TargetOfficial,
                    AttendeeEmail = "pa.office@gov.pk",
                    Notes = "Requested by Minister (" + model.Priority + " priority).",
                    Priority = model.Priority
                });
            }
        }

        public static MinisterDiaryViewModel GetMinisterDiary(string day = "05")
        {
            lock (SyncRoot)
            {
                return new MinisterDiaryViewModel
                {
                    SelectedDay = day,
                    SelectedDayHeading = day == "06" ? "Tuesday, 6 October" : "Monday, 5 October",
                    Meetings = _ministerMeetings.ToList()
                };
            }
        }

        public static MinisterFreeTimeViewModel GetMinisterFreeTime(string filter = "All")
        {
            lock (SyncRoot)
            {
                IEnumerable<FreeTimeSlot> list = _freeSlots;
                if (string.Equals(filter, "Free", StringComparison.OrdinalIgnoreCase))
                {
                    list = list.Where(s => s.Status == "Free");
                }
                else if (string.Equals(filter, "Booked", StringComparison.OrdinalIgnoreCase))
                {
                    list = list.Where(s => s.Status == "Booked");
                }

                return new MinisterFreeTimeViewModel
                {
                    Filter = string.IsNullOrWhiteSpace(filter) ? "All" : filter,
                    FreeCount = _freeSlots.Count(s => s.Status == "Free"),
                    BookedCount = _freeSlots.Count(s => s.Status == "Booked"),
                    Slots = list.ToList()
                };
            }
        }
    }
}

