using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Doctor_Management.Models.ViewModel
{
    public class UserViewModel
    {
        public int Id { get; set; }          // User Id
        public string Name { get; set; }     // User Name
        public string Email { get; set; }    // User Email
        public string Password { get; set; } // (Optional - usually not shown)
    }
}