using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace Doctor_Management.Models
{
    
        [Table("Doctors")]
        public class Doctor
        {
            [Key]
            [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
            public int DoctorId { get; set; }

            [StringLength(100)]
            public string Name { get; set; }

            [StringLength(50)]
            public string Specialty { get; set; }

            public int? Experience { get; set; }   // null allow if DB me null ho sake

            [StringLength(50)]
            public string Contact { get; set; }

            [StringLength(100)]
            public string Location { get; set; }

            [StringLength(200)]
            public string ProfileImage { get; set; }
        }
    }

