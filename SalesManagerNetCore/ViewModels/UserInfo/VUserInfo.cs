using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SalesManagerNetCore.ViewModels.UserInfo
{
    public class VUserInfo
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Cmnd { get; set; }
        public string Phone { get; set; }
        public DateTime? Dob { get; set; }
        public string Address { get; set; }
        public bool IsAdmin { get; set; }
        public bool IsManager { get; set; }
    }
}
