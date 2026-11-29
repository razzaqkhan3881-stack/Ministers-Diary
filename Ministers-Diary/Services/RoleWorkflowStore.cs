using System;
using System.Collections.Generic;
using System.Linq;
using Ministers_Diary.Models;

namespace Ministers_Diary.Services
{
    /// <summary>
    /// Thread-safe in-memory store for Minister extensions, Personal Assistant (PA), and Prime Minister (PM) workflows.
    /// </summary>
    public static class RoleWorkflowStore
    {
        private static readonly object SyncRoot = new object();

        // --- Minister Extensions ---
        private static readonly List<FreeTimeSlot> _ministerChangeSlots = new List<FreeTimeSlot>
        {
            new FreeTimeSlot { Id = 1, DayLabel = "Tuesday, 6 October 2026", TimeRange = "11:00–12:00 · Free", Status = "Free" },
            new FreeTimeSlot { Id = 2, DayLabel = "Wednesday, 7 October 2026", TimeRange = "10:00–11:00 · Free", Status = "Free" },
            new FreeTimeSlot { Id = 3, DayLabel = "Thursday, 8 October 2026", TimeRange = "14:00–15:00 · Free", Status = "Free" }
        };

        private static readonly List<InheritedMeetingItem> _inheritedMeetings = new List<InheritedMeetingItem>
        {
            new InheritedMeetingItem { Id = 1, Title = "Education reform briefing", DateAndTime = "05 Oct 2026 · 10:00–11:00", Venue = "Committee Room 2", Status = "Kept" },
            new InheritedMeetingItem { Id = 2, Title = "FY 2026–27 budget review", DateAndTime = "06 Oct 2026 · 09:00–10:30", Venue = "Finance Division", Status = "Kept" },
            new InheritedMeetingItem { Id = 3, Title = "Energy sector update", DateAndTime = "07 Oct 2026 · 12:00–14:00", Venue = "Committee Room 1", Status = "Pending" },
            new InheritedMeetingItem { Id = 4, Title = "Public works progress review", DateAndTime = "08 Oct 2026 · 11:00–12:00", Venue = "Ministry Conference Hall", Status = "Pending" }
        };

        private static readonly List<AlertItem> _ministerAlerts = new List<AlertItem>
        {
            new AlertItem { Id = 1, Title = "Meeting cancelled by Minister X", Message = "Your meeting on 7 Oct, 13:00 was cancelled by Minister X. The slot is free again.", TimeLabel = "Today · 09:10", Category = "Unread", IsUnread = true },
            new AlertItem { Id = 2, Title = "Meeting added by PA", Message = "Higher education consultation · 5 Oct, 11:00. Please confirm or change it.", TimeLabel = "Today · 09:05", Category = "Requests", IsUnread = true },
            new AlertItem { Id = 3, Title = "Meeting overridden", Message = "Cabinet meeting on 6 Oct, 10:00 replaced Energy sector update.", TimeLabel = "Today · 08:30", Category = "Unread", IsUnread = true, TargetUrl = "/Minister/MeetingOverridden" },
            new AlertItem { Id = 4, Title = "Meeting request accepted", Message = "Minister X's PA accepted your meeting on 7 Oct, 13:00.", TimeLabel = "Yesterday · 17:10", Category = "Requests", IsUnread = false },
            new AlertItem { Id = 5, Title = "Meeting cancelled", Message = "District health review · 5 Oct, 16:00. The PA will inform the attendee.", TimeLabel = "Yesterday · 16:20", Category = "Info", IsUnread = false }
        };

        // --- PA Module ---
        private static readonly List<FreeTimeSlot> _paDraftSlots = new List<FreeTimeSlot>
        {
            new FreeTimeSlot { Id = 1, DayLabel = "Mon, 5 Oct", TimeRange = "11:00–12:00", Status = "Free" },
            new FreeTimeSlot { Id = 2, DayLabel = "Tue, 6 Oct", TimeRange = "11:00–12:00", Status = "Free" },
            new FreeTimeSlot { Id = 3, DayLabel = "Wed, 7 Oct", TimeRange = "10:00–11:00", Status = "Free" }
        };

        private static readonly List<PaMeetingRequestItem> _paRequests = new List<PaMeetingRequestItem>
        {
            new PaMeetingRequestItem { Id = 1, Direction = "Incoming", Status = "Pending", Title = "Minister Y's PA wants a meeting", TimeText = "Hon. M. Qureshi · Thu, 8 Oct, 14:00–15:00", Purpose = "Purpose: Budget alignment" },
            new PaMeetingRequestItem { Id = 2, Direction = "Incoming", Status = "Pending", Title = "Minister Z's PA wants a meeting", TimeText = "Hon. M. Qureshi · Fri, 9 Oct, 09:00–10:00", Purpose = "Purpose: Policy briefing" },
            new PaMeetingRequestItem { Id = 3, Direction = "Sent", Status = "Confirmed", Title = "Minister X's PA", TimeText = "Hon. M. Qureshi · Wed, 7 Oct, 10:00–11:00", Purpose = "Purpose: Energy review" }
        };

        private static readonly List<AlertItem> _paAlerts = new List<AlertItem>
        {
            new AlertItem { Id = 1, Title = "Minister asks you to arrange a meeting", Message = "Hon. M. Qureshi wants to meet the Foreign Minister tomorrow.", TimeLabel = "Today · 09:15", Category = "Requests", IsUnread = true },
            new AlertItem { Id = 2, Title = "Meeting cancelled by Minister X", Message = "Your meeting with Minister X on 7 Oct, 13:00 was cancelled. The slot is free again.", TimeLabel = "Today · 09:05", Category = "Unread", IsUnread = true },
            new AlertItem { Id = 3, Title = "Meeting request received", Message = "Minister Y's PA wants to meet Hon. M. Qureshi on 8 Oct, 14:00.", TimeLabel = "Today · 08:50", Category = "Requests", IsUnread = true },
            new AlertItem { Id = 4, Title = "Meeting changed by minister", Message = "Education reform briefing moved to 7 Oct, 10:00. Inform the attendee.", TimeLabel = "Yesterday · 17:10", Category = "Info", IsUnread = false },
            new AlertItem { Id = 5, Title = "Cabinet override", Message = "Cabinet meeting on 6 Oct, 10:00 replaced Energy sector update.", TimeLabel = "Yesterday · 16:20", Category = "Info", IsUnread = false }
        };

        // --- PM Module ---
        private static readonly List<CabinetMeetingItem> _cabinetMeetings = new List<CabinetMeetingItem>
        {
            new CabinetMeetingItem
            {
                Id = 1, DayNumber = "06", MonthShort = "OCT", Title = "Federal Cabinet meeting",
                FullDate = "Tuesday, 6 October 2026", TimeRange = "10:00–12:00 · 2 hours",
                Venue = "Cabinet Room, Islamabad", AttendeesLabel = "All ministers (24)",
                Agenda = "Budget approval and energy policy."
            },
            new CabinetMeetingItem
            {
                Id = 2, DayNumber = "13", MonthShort = "OCT", Title = "Budget approval session",
                FullDate = "Tuesday, 13 October 2026", TimeRange = "11:00–13:00 · 2 hours",
                Venue = "Cabinet Room, Islamabad", AttendeesLabel = "All ministers (24)",
                Agenda = "FY 2026–27 supplementary budget review."
            }
        };

        private static readonly List<OverriddenMeetingItem> _overriddenMeetings = new List<OverriddenMeetingItem>
        {
            new OverriddenMeetingItem { Title = "Energy sector update", MinisterAndTime = "Minister of Energy · 10:00–11:00" },
            new OverriddenMeetingItem { Title = "Health policy review", MinisterAndTime = "Minister of Health · 10:30–11:30" },
            new OverriddenMeetingItem { Title = "Finance division briefing", MinisterAndTime = "Minister of Finance · 11:00–12:00" }
        };

        // ==================== MINISTER METHODS ====================
        public static ChangeMeetingViewModel GetChangeMeeting(int id)
        {
            var m = WorkflowAppStore.GetMeetingById(id);
            return new ChangeMeetingViewModel
            {
                MeetingId = m.Id,
                Title = m.Title,
                DayNumber = m.DayNumber,
                MonthShort = m.MonthShort,
                CurrentTimeAndVenue = m.TimeRange + " · " + m.Venue,
                AvailableSlots = _ministerChangeSlots.ToList()
            };
        }

        public static InheritedMeetingsViewModel GetInheritedMeetings()
        {
            lock (SyncRoot)
            {
                return new InheritedMeetingsViewModel
                {
                    TotalCount = 6,
                    ReviewedCount = _inheritedMeetings.Count(m => m.Status != "Pending"),
                    Meetings = _inheritedMeetings.ToList()
                };
            }
        }

        public static void UpdateInheritedMeeting(int id, string status)
        {
            lock (SyncRoot)
            {
                var item = _inheritedMeetings.FirstOrDefault(m => m.Id == id);
                if (item != null) item.Status = status;
            }
        }

        public static AlertsViewModel GetMinisterAlerts(string filter)
        {
            lock (SyncRoot)
            {
                return BuildAlerts(_ministerAlerts, filter);
            }
        }

        // ==================== PA METHODS ====================
        public static PaDashboardViewModel GetPaDashboard()
        {
            return new PaDashboardViewModel();
        }

        public static PaSharedDiaryViewModel GetPaSharedDiary(string day)
        {
            var diary = WorkflowAppStore.GetMinisterDiary(day);
            var free = WorkflowAppStore.GetMinisterFreeTime("Free");
            return new PaSharedDiaryViewModel
            {
                SelectedDay = diary.SelectedDay,
                SelectedDayHeading = diary.SelectedDayHeading,
                Meetings = diary.Meetings,
                FreeSlots = free.Slots
            };
        }

        public static PaAddFreeSlotsViewModel GetPaAddFreeSlots(string day)
        {
            lock (SyncRoot)
            {
                return new PaAddFreeSlotsViewModel
                {
                    SelectedDay = day,
                    DraftSlots = _paDraftSlots.ToList()
                };
            }
        }

        public static void AddPaDraftSlot(string day, string start, string end)
        {
            lock (SyncRoot)
            {
                var dayName = day == "06" ? "Tue, 6 Oct" : (day == "07" ? "Wed, 7 Oct" : "Mon, 5 Oct");
                _paDraftSlots.Add(new FreeTimeSlot
                {
                    Id = _paDraftSlots.Count + 1,
                    DayLabel = dayName,
                    TimeRange = start + "–" + end,
                    Status = "Free"
                });
            }
        }

        public static PaRequestMeetingViewModel GetPaRequestMeeting()
        {
            return new PaRequestMeetingViewModel
            {
                TargetFreeSlots = _ministerChangeSlots.ToList()
            };
        }

        public static void SendPaMeetingRequest(PaRequestMeetingViewModel model)
        {
            lock (SyncRoot)
            {
                _paRequests.Insert(0, new PaMeetingRequestItem
                {
                    Id = _paRequests.Count + 1,
                    Direction = "Sent",
                    Status = "Pending",
                    Title = model.TargetMinister,
                    TimeText = "Hon. M. Qureshi · Tue, 6 Oct, 11:00–12:00",
                    Purpose = "Purpose: " + model.Purpose
                });
            }
        }

        public static PaMeetingRequestsViewModel GetPaMeetingRequests(string tab)
        {
            lock (SyncRoot)
            {
                var currentTab = string.IsNullOrWhiteSpace(tab) ? "Incoming" : tab;
                return new PaMeetingRequestsViewModel
                {
                    Tab = currentTab,
                    Requests = _paRequests.Where(r => string.Equals(r.Direction, currentTab, StringComparison.OrdinalIgnoreCase)).ToList()
                };
            }
        }

        public static void UpdatePaRequestStatus(int id, string status)
        {
            lock (SyncRoot)
            {
                var req = _paRequests.FirstOrDefault(r => r.Id == id);
                if (req != null) req.Status = status;
            }
        }

        public static AlertsViewModel GetPaAlerts(string filter)
        {
            lock (SyncRoot)
            {
                return BuildAlerts(_paAlerts, filter);
            }
        }

        // ==================== PM METHODS ====================
        public static PmDashboardViewModel GetPmDashboard()
        {
            lock (SyncRoot)
            {
                return new PmDashboardViewModel
                {
                    CabinetCount = _cabinetMeetings.Count + 1,
                    UpcomingMeetings = _cabinetMeetings.ToList()
                };
            }
        }

        public static int CreateCabinetMeeting(PmCreateCabinetViewModel model)
        {
            lock (SyncRoot)
            {
                var newId = _cabinetMeetings.Count + 1;
                _cabinetMeetings.Insert(0, new CabinetMeetingItem
                {
                    Id = newId,
                    DayNumber = "06",
                    MonthShort = "OCT",
                    Title = model.Title,
                    FullDate = "Tuesday, 6 October 2026",
                    TimeRange = model.StartTime + "–" + model.EndTime + " · 2 hours",
                    Venue = model.Venue,
                    AttendeesLabel = model.AttendeesScope,
                    Agenda = model.Agenda
                });
                return newId;
            }
        }

        public static PmCabinetDetailsViewModel GetCabinetDetails(int id)
        {
            lock (SyncRoot)
            {
                var m = _cabinetMeetings.FirstOrDefault(c => c.Id == id) ?? _cabinetMeetings.First();
                return new PmCabinetDetailsViewModel
                {
                    Meeting = m,
                    OverriddenMeetings = _overriddenMeetings.ToList()
                };
            }
        }

        private static AlertsViewModel BuildAlerts(List<AlertItem> source, string filter)
        {
            var f = string.IsNullOrWhiteSpace(filter) ? "All" : filter;
            IEnumerable<AlertItem> query = source;
            if (string.Equals(f, "Unread", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(a => a.IsUnread);
            }
            else if (string.Equals(f, "Requests", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(a => string.Equals(a.Category, "Requests", StringComparison.OrdinalIgnoreCase));
            }

            return new AlertsViewModel
            {
                Filter = f,
                UnreadCount = source.Count(a => a.IsUnread),
                Alerts = query.ToList()
            };
        }
    }
}

