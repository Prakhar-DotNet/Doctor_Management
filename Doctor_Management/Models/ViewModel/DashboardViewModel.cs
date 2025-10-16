using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Doctor_Management.Models.ViewModel
{
    public class DashboardViewModel
    {
        public List<AppointmentViewModel> Appointments { get; set; }
        public List<UserViewModel> Users { get; set; }
    }
}