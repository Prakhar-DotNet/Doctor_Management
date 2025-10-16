using Doctor_Management.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Web;
using System.Web.Mvc;
using Doctor_Management.Models.ViewModel;

namespace Doctor_Management.Controllers
{
    public class PatientController : Controller
    {
        ApplicationDbContext db = new ApplicationDbContext();
        SqlConnection con = new SqlConnection("Data Source=SANATANI\\SQLEXPRESS;Initial Catalog=DoctorDB;Integrated Security=True;");
        // GET: Patient
        public ActionResult Dashboard()
        {
            if (Session["UserId"] == null)
                return RedirectToAction("Login", "Account");

            int userId = Convert.ToInt32(Session["UserId"]);
            var appointments = new List<AppointmentViewModel>();

            using (SqlConnection con = new SqlConnection(connStr))
            {
                string query = @"
            SELECT 
                A.AppointmentId, 
                A.AppointmentDate, 
                A.Status,
                D.DoctorId, 
                D.Name AS Name, 
                D.Specialty, 
                D.Experience, 
                D.Contact, 
                D.Location, 
                D.ProfileImage
            FROM Appointments A
            INNER JOIN Doctors D ON A.DoctorId = D.DoctorId
            WHERE A.Id = @UserId";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            appointments.Add(new AppointmentViewModel
                            {
                                AppointmentId = Convert.ToInt32(reader["AppointmentId"]),
                                AppointmentDate = reader["AppointmentDate"] != DBNull.Value
                                    ? Convert.ToDateTime(reader["AppointmentDate"]).ToString("yyyy-MM-dd")
                                    : DateTime.Now.ToString("yyyy-MM-dd"),
                                Status = reader["Status"].ToString(),
                                DoctorId = Convert.ToInt32(reader["DoctorId"]),
                                DoctorName = reader["Name"].ToString(),
                                Specialty = reader["Specialty"].ToString(),
                                Experience = Convert.ToInt32(reader["Experience"]),
                                Contact = reader["Contact"].ToString(),
                                Location = reader["Location"].ToString(),
                                ProfileImage = reader["ProfileImage"].ToString()
                            });
                        }
                    }
                }
            }

            // 👉 Count logic
            ViewBag.TotalAppointments = appointments.Count;
            ViewBag.CompletedAppointments = appointments.Count(a => a.Status == "Completed");
            ViewBag.CancelledAppointments = appointments.Count(a => a.Status == "Cancelled");

            return View(appointments);
        }


        public ActionResult TopDoctors()
        {
            var doctors = db.Doctors.ToList();

            // View me bhejna
            return View(doctors);
        }

        public ActionResult MyProfile()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            int userId = Convert.ToInt32(Session["UserId"]);
            string query = "SELECT * FROM Users WHERE Id=@UserId";  // ✅ Filter by logged-in user
            SqlDataAdapter adapter = new SqlDataAdapter(query, con);
            adapter.SelectCommand.Parameters.AddWithValue("@UserId", userId);
            DataTable dt = new DataTable();
            adapter.Fill(dt);

            ViewBag.user = dt;
            return View();
        }
        // BookAppointment GET
        string connStr = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

        // GET: TopDoctors
        //public ActionResult TopDoctors()
        //{
        //    var doctors = new List<dynamic>();
        //    using (SqlConnection con = new SqlConnection(connStr))
        //    {
        //        string query = "SELECT * FROM Doctors";
        //        using (SqlCommand cmd = new SqlCommand(query, con))
        //        {
        //            con.Open();
        //            using (SqlDataReader reader = cmd.ExecuteReader())
        //            {
        //                while (reader.Read())
        //                {
        //                    doctors.Add(new
        //                    {
        //                        DoctorId = Convert.ToInt32(reader["DoctorId"]),
        //                        Name = reader["Name"].ToString(),
        //                        Specialty = reader["Specialty"].ToString()
        //                    });
        //                }
        //            }
        //        }
        //    }
        //    return View(doctors);
        //}

        // GET: BookAppointment
        [HttpGet]
        public ActionResult BookAppointment(int? doctorId)
        {
            if (doctorId == null)
                return RedirectToAction("TopDoctors");

            AppointmentViewModel model = null;

            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString))
            {
                string query = "SELECT * FROM Doctors WHERE DoctorId = @DoctorId";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@DoctorId", doctorId);
                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            model = new AppointmentViewModel
                            {
                                DoctorId = Convert.ToInt32(reader["DoctorId"]),
                                DoctorName = reader["Name"].ToString(),  // DB column = Name
                                Specialty = reader["Specialty"].ToString(),
                                Experience = Convert.ToInt32(reader["Experience"]),
                                Contact = reader["Contact"].ToString(),
                                Location = reader["Location"].ToString(),
                                ProfileImage = reader["ProfileImage"].ToString()
                            };
                        }
                    }
                }
            }

            if (model == null)
                return RedirectToAction("TopDoctors"); // fallback if DoctorId invalid

            return View(model); // ✅ pass non-null model
        }


        // POST: BookAppointment
        [HttpPost]
        public ActionResult BookAppointment(int doctorId, string appointmentDate)
        {
            if (Session["UserId"] == null)
                return RedirectToAction("Login", "Account");

            int userId = Convert.ToInt32(Session["UserId"]);

            using (SqlConnection con = new SqlConnection(connStr))
            {
                string query = "INSERT INTO Appointments(Id, DoctorId, AppointmentDate, Status) VALUES(@Id, @DoctorId, @Date, 'Pending')";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Id", userId);
                cmd.Parameters.AddWithValue("@DoctorId", doctorId);
                cmd.Parameters.AddWithValue("@Date", appointmentDate);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            TempData["Message"] = "Appointment booked!";
            return RedirectToAction("MyAppointments");
        }

        // GET: MyAppointments
        public ActionResult MyAppointments()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            int userId = Convert.ToInt32(Session["UserId"]);
            List<AppointmentViewModel> appointments = new List<AppointmentViewModel>();

            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString))
            {
                string query = @"SELECT A.AppointmentId, A.AppointmentDate, A.Status, 
                                D.Name AS DoctorName, D.Specialty
                         FROM Appointments A
                         INNER JOIN Doctors D ON A.DoctorId = D.DoctorId
                         WHERE A.Id = @UserId";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@UserId", userId);
                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    appointments.Add(new AppointmentViewModel
                    {
                        AppointmentId = Convert.ToInt32(dr["AppointmentId"]),
                        AppointmentDate = Convert.ToDateTime(dr["AppointmentDate"]).ToString("yyyy-MM-dd"),
                        Status = dr["Status"].ToString(),
                        DoctorName = dr["DoctorName"].ToString(),
                        Specialty = dr["Specialty"].ToString()
                    });
                }
            }

            return View(appointments);
        }

        [HttpPost]
        public ActionResult CancelAppointment(int appointmentId)
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                string query = "UPDATE Appointments SET Status = 'Cancelled' WHERE AppointmentId = @AppointmentId";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@AppointmentId", appointmentId);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            // Cancel ke baad wapas dashboard par bhejo
            return RedirectToAction("Dashboard");
        }

    }
}





    // ✅ Simple ViewModel for showing data
    //public class AppointmentViewModel
    //{
    //    public int AppointmentId { get; set; }
    //    public string AppointmentDate { get; set; }
    //    public string Status { get; set; }
    //    public string DoctorName { get; set; }
    //    public string Specialty { get; set; }
    //    public int Experience { get; internal set; }
    //    public string Contact { get; internal set; }
    //    public string Location { get; internal set; }
    //    public string ProfileImage { get; internal set; }
    //    public int DoctorId { get; internal set; }
    //}





    