using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace Doctor_Management.Models.ViewModel
{
    public class AppointmentViewModel
    {
        public int AppointmentId { get; set; }
        public string AppointmentDate { get; set; }
        public string Status { get; set; }

        // ✅ Doctor Details
        public int DoctorId { get; set; }
        public string DoctorName { get; set; }
        public string Specialty { get; set; }
        public int Experience { get; set; }
        public string Contact { get; set; }
        public string Location { get; set; }
        public string ProfileImage { get; set; }

        // ✅ Patient Details
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string UserEmail { get; set; }
    }


}