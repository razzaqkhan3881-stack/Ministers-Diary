using System.Collections.Generic;

namespace Ministers_Diary.Models
{
    public class UserListViewModel
    {
        public string SearchQuery { get; set; }
        public string StatusFilter { get; set; } = "All";
        public string RoleFilter { get; set; } = "All roles";
        public List<UserAccount> Users { get; set; } = new List<UserAccount>();
    }
}

