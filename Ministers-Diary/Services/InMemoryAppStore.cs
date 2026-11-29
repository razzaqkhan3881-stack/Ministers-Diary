using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Ministers_Diary.Models;

namespace Ministers_Diary.Services
{
    /// <summary>
    /// Thread-safe in-memory data store for the Minister's Diary Admin &amp; Auth screens.
    /// </summary>
    public static class InMemoryAppStore
    {
        private static readonly object SyncRoot = new object();
        private static int _nextUserId = 21;

        private static readonly List<UserAccount> _users = new List<UserAccount>
        {
            new UserAccount { Id = 1, FullName = "Faisal Ali", Email = "faisal.ali@cabinet.gov.pk", Role = "Secretary", AssignedMinister = "Minister A", IsActive = true, Password = "Gov@2026!Pa" },
            new UserAccount { Id = 2, FullName = "Sarmad Hameed", Email = "sarmad.hameed@cabinet.gov.pk", Role = "Admin", AssignedMinister = "Minister A", IsActive = true, Password = "Gov@2026!Pa" },
            new UserAccount { Id = 3, FullName = "Mubeen Ali", Email = "mubeen.ali@cabinet.gov.pk", Role = "PA", AssignedMinister = "Minister A", IsActive = true, Password = "Gov@2026!Pa" },
            new UserAccount { Id = 4, FullName = "Tariq Mahmood", Email = "tariq.mahmood@gov.pk", Role = "Minister", AssignedMinister = "Minister A", IsActive = true, Password = "Gov@2026!Pa" },
            new UserAccount { Id = 5, FullName = "Ayesha Khan", Email = "ayesha.khan@gov.pk", Role = "Deputy", AssignedMinister = "Minister B", IsActive = true, Password = "Gov@2026!Pa" },
            new UserAccount { Id = 6, FullName = "Kamran Qureshi", Email = "kamran.qureshi@gov.pk", Role = "PA", AssignedMinister = "Minister B", IsActive = true, Password = "Gov@2026!Pa" },
            new UserAccount { Id = 7, FullName = "Nadia Hussain", Email = "nadia.hussain@gov.pk", Role = "Secretary", AssignedMinister = "Minister C", IsActive = true, Password = "Gov@2026!Pa" },
            new UserAccount { Id = 8, FullName = "Bilal Ahmed", Email = "bilal.ahmed@gov.pk", Role = "Minister", AssignedMinister = "Minister B", IsActive = true, Password = "Gov@2026!Pa" },
            new UserAccount { Id = 9, FullName = "Zainab Raza", Email = "zainab.raza@gov.pk", Role = "Deputy", AssignedMinister = "Minister A", IsActive = true, Password = "Gov@2026!Pa" },
            new UserAccount { Id = 10, FullName = "Usman Farooq", Email = "usman.farooq@gov.pk", Role = "PA", AssignedMinister = "Minister C", IsActive = true, Password = "Gov@2026!Pa" },
            new UserAccount { Id = 11, FullName = "Hina Tariq", Email = "hina.tariq@gov.pk", Role = "Secretary", AssignedMinister = "Minister B", IsActive = true, Password = "Gov@2026!Pa" },
            new UserAccount { Id = 12, FullName = "Omer Siddiqui", Email = "omer.siddiqui@gov.pk", Role = "Deputy", AssignedMinister = "Minister C", IsActive = true, Password = "Gov@2026!Pa" },
            new UserAccount { Id = 13, FullName = "Sana Malik", Email = "sana.malik@gov.pk", Role = "PA", AssignedMinister = "Minister A", IsActive = true, Password = "Gov@2026!Pa" },
            new UserAccount { Id = 14, FullName = "Hamza Javed", Email = "hamza.javed@gov.pk", Role = "Minister", AssignedMinister = "Minister C", IsActive = true, Password = "Gov@2026!Pa" },
            new UserAccount { Id = 15, FullName = "Imran Sheikh", Email = "imran.sheikh@gov.pk", Role = "Deputy", AssignedMinister = "Minister B", IsActive = true, Password = "Gov@2026!Pa" },
            new UserAccount { Id = 16, FullName = "Farah Naz", Email = "farah.naz@gov.pk", Role = "Secretary", AssignedMinister = "Minister A", IsActive = true, Password = "Gov@2026!Pa" },
            new UserAccount { Id = 17, FullName = "Adnan Butt", Email = "adnan.butt@gov.pk", Role = "PA", AssignedMinister = "Minister B", IsActive = true, Password = "Gov@2026!Pa" },
            new UserAccount { Id = 18, FullName = "Rashid Minhas", Email = "rashid.minhas@gov.pk", Role = "Deputy", AssignedMinister = "Minister A", IsActive = false, Password = "Gov@2026!Pa" },
            new UserAccount { Id = 19, FullName = "Sadia Aslam", Email = "sadia.aslam@gov.pk", Role = "PA", AssignedMinister = "Minister C", IsActive = false, Password = "Gov@2026!Pa" },
            new UserAccount { Id = 20, FullName = "Waqar Younis", Email = "waqar.younis@gov.pk", Role = "Secretary", AssignedMinister = "Minister B", IsActive = false, Password = "Gov@2026!Pa" }
        };

        private static readonly AdminProfileViewModel _adminProfile = new AdminProfileViewModel
        {
            FullName = "Admin User",
            Email = "admin@gov.pk",
            Role = "Super Admin",
            AccountStatus = "Active • Verified",
            IsActive = true
        };

        private static readonly List<NotificationItem> _notifications = new List<NotificationItem>
        {
            new NotificationItem
            {
                Title = "Not Able to Attend — Minister A cannot attend Delegation visit.",
                TimeAgo = "10m ago",
                IsUnread = true
            },
            new NotificationItem
            {
                Title = "Hon. Minister of Energy accepted meeting: 'Cabinet Briefing on Energy'.",
                TimeAgo = "1h ago",
                IsUnread = true
            }
        };

        public static AdminDashboardViewModel GetDashboardSummary()
        {
            lock (SyncRoot)
            {
                return new AdminDashboardViewModel
                {
                    AdminName = "Admin",
                    TotalUsers = _users.Count,
                    ActiveUsers = _users.Count(u => u.IsActive),
                    InactiveUsers = _users.Count(u => !u.IsActive),
                    DiaryCount = 1,
                    UnreadNotificationsCount = _notifications.Count(n => n.IsUnread),
                    Notifications = _notifications.ToList()
                };
            }
        }

        public static List<UserAccount> GetUsers(string search, string status, string role)
        {
            lock (SyncRoot)
            {
                IEnumerable<UserAccount> query = _users;

                if (!string.IsNullOrWhiteSpace(search))
                {
                    var term = search.Trim();
                    query = query.Where(u =>
                        (u.FullName != null && u.FullName.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0) ||
                        (u.Email != null && u.Email.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0));
                }

                if (string.Equals(status, "Active", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.Where(u => u.IsActive);
                }
                else if (string.Equals(status, "Inactive", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.Where(u => !u.IsActive);
                }

                if (!string.IsNullOrWhiteSpace(role) && !string.Equals(role, "All roles", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.Where(u => string.Equals(u.Role, role, StringComparison.OrdinalIgnoreCase));
                }

                return query.ToList();
            }
        }

        public static UserAccount GetUserById(int id)
        {
            lock (SyncRoot)
            {
                return _users.FirstOrDefault(u => u.Id == id);
            }
        }

        public static void AddUser(UserFormViewModel model)
        {
            lock (SyncRoot)
            {
                _users.Insert(0, new UserAccount
                {
                    Id = _nextUserId++,
                    FullName = model.FullName,
                    Email = model.Email,
                    Role = model.Role,
                    AssignedMinister = model.AssignedMinister,
                    IsActive = model.IsActive,
                    Password = model.Password
                });
            }
        }

        public static bool UpdateUser(UserFormViewModel model)
        {
            lock (SyncRoot)
            {
                var existing = _users.FirstOrDefault(u => u.Id == model.Id);
                if (existing == null)
                {
                    return false;
                }

                existing.FullName = model.FullName;
                existing.Email = model.Email;
                existing.Role = model.Role;
                existing.AssignedMinister = model.AssignedMinister;
                existing.IsActive = model.IsActive;
                if (!string.IsNullOrWhiteSpace(model.Password))
                {
                    existing.Password = model.Password;
                }

                return true;
            }
        }

        public static void ToggleUserStatus(int id)
        {
            lock (SyncRoot)
            {
                var existing = _users.FirstOrDefault(u => u.Id == id);
                if (existing != null)
                {
                    existing.IsActive = !existing.IsActive;
                }
            }
        }

        public static AdminProfileViewModel GetAdminProfile()
        {
            lock (SyncRoot)
            {
                return new AdminProfileViewModel
                {
                    FullName = _adminProfile.FullName,
                    Email = _adminProfile.Email,
                    Role = _adminProfile.Role,
                    AccountStatus = _adminProfile.AccountStatus,
                    IsActive = _adminProfile.IsActive
                };
            }
        }

        public static void UpdateAdminProfile(string fullName, string email)
        {
            lock (SyncRoot)
            {
                if (!string.IsNullOrWhiteSpace(fullName))
                {
                    _adminProfile.FullName = fullName.Trim();
                }

                if (!string.IsNullOrWhiteSpace(email))
                {
                    _adminProfile.Email = email.Trim();
                }
            }
        }

        public static IEnumerable<SelectListItem> GetRoleSelectList()
        {
            return new[]
            {
                new SelectListItem { Text = "PA", Value = "PA" },
                new SelectListItem { Text = "Minister", Value = "Minister" },
                new SelectListItem { Text = "Secretary", Value = "Secretary" },
                new SelectListItem { Text = "Deputy", Value = "Deputy" },
                new SelectListItem { Text = "Admin", Value = "Admin" }
            };
        }

        public static IEnumerable<SelectListItem> GetMinisterSelectList()
        {
            return new[]
            {
                new SelectListItem { Text = "Minister A", Value = "Minister A" },
                new SelectListItem { Text = "Minister B", Value = "Minister B" },
                new SelectListItem { Text = "Minister C", Value = "Minister C" },
                new SelectListItem { Text = "Hon. Minister of Energy", Value = "Hon. Minister of Energy" }
            };
        }
    }
}

