using Doctor_Management.Models;
using Doctor_Management.Models.ViewModel;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

public class AdminController : Controller
{
    public ApplicationDbContext db = new ApplicationDbContext();
    private string conStr = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

    public ActionResult Dashboard()
    {
        if (Session["IsAdmin"] == null) return RedirectToAction("Login", "AdminAccount");

        // ✅ Users fetch
        List<UserViewModel> users = new List<UserViewModel>();
        using (SqlConnection con = new SqlConnection(
            ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString))
        {
            string query = "SELECT Id, Name, Email FROM Users";
            SqlCommand cmd = new SqlCommand(query, con);
            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                users.Add(new UserViewModel
                {
                    Id = Convert.ToInt32(dr["Id"]),
                    Name = dr["Name"].ToString(),
                    Email = dr["Email"].ToString()
                });
            }
        }

        // ✅ Dashboard stats + recent appointments
        int totalAppointments = 0, totalDoctors = 0, totalPatients = 0, pendingRequests = 0;
        List<AppointmentViewModel> recentAppointments = new List<AppointmentViewModel>();

        using (SqlConnection con = new SqlConnection(
            ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString))
        {
            con.Open();

            // ---- Stats ----
            totalAppointments = (int)(new SqlCommand("SELECT COUNT(*) FROM Appointments", con)).ExecuteScalar();
            totalDoctors = (int)(new SqlCommand("SELECT COUNT(*) FROM Doctors", con)).ExecuteScalar();
            totalPatients = (int)(new SqlCommand("SELECT COUNT(*) FROM Users", con)).ExecuteScalar();
            pendingRequests = (int)(new SqlCommand("SELECT COUNT(*) FROM Appointments WHERE Status='Pending'", con)).ExecuteScalar();

            // ---- Top 5 Recent Appointments ----
            string query = @"
            SELECT TOP 5 
                A.AppointmentId, 
                A.AppointmentDate, 
                A.Status,
                U.Name AS UserName, 
                D.Name AS DoctorName, 
                D.Specialty
            FROM Appointments A
            INNER JOIN Users U ON A.Id = U.Id
            INNER JOIN Doctors D ON A.DoctorId = D.DoctorId
            ORDER BY A.AppointmentDate DESC";

            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                recentAppointments.Add(new AppointmentViewModel
                {
                    AppointmentId = Convert.ToInt32(dr["AppointmentId"]),
                    AppointmentDate = Convert
                        .ToDateTime(dr["AppointmentDate"])
                        .ToString("yyyy-MM-dd HH:mm"),
                    Status = dr["Status"].ToString(),
                    UserName = dr["UserName"].ToString(),
                    DoctorName = dr["DoctorName"].ToString(),
                    Specialty = dr["Specialty"].ToString()
                });
            }
        }

        // ✅ Data ViewBag me bheja
        ViewBag.TotalAppointments = totalAppointments;
        ViewBag.TotalDoctors = totalDoctors;
        ViewBag.TotalPatients = totalPatients;
        ViewBag.PendingRequests = pendingRequests;
        ViewBag.RecentAppointments = recentAppointments;
        ViewBag.Users = users;

        return View();
    }



    // GET: AddDoctor
    [HttpGet]
    public ActionResult AddDoctor()
    {
        if (Session["IsAdmin"] == null) return RedirectToAction("Login", "AdminAccount");

        return View();
    }

    // POST: AddDoctor
    [HttpPost]
    public ActionResult AddDoctor(Doctor doctor, HttpPostedFileBase ProfileImageFile)
    {
        if (ModelState.IsValid)
        {
            if (ProfileImageFile != null && ProfileImageFile.ContentLength > 0)
            {
                // unique filename
                string fileName = Guid.NewGuid() + Path.GetExtension(ProfileImageFile.FileName);
                string path = Path.Combine(Server.MapPath("~/Content/DoctorImages"), fileName);
                ProfileImageFile.SaveAs(path);

                doctor.ProfileImage = "/Content/DoctorImages/" + fileName;
            }

            db.Doctors.Add(doctor);
            db.SaveChanges();

            return RedirectToAction("Doctors"); // redirect after save
        }

        return View(doctor);
    }

    // Doctors List
    public ActionResult Doctors()
    {
        if (Session["IsAdmin"] == null) return RedirectToAction("Login", "AdminAccount");

        var doctors = db.Doctors.ToList();
        return View(doctors);
    }
    // Edit Doctor - GET
    [HttpGet]
    public ActionResult EditDoctor(int id)
    {
        var doctor = db.Doctors.Find(id);
        if (doctor == null)
        {
            return HttpNotFound();
        }
        return View(doctor);
    }

    // Edit Doctor - POST
    [HttpPost]
    public ActionResult EditDoctor(Doctor doctor, HttpPostedFileBase ProfileImageFile)
    {
        if (Session["IsAdmin"] == null) return RedirectToAction("Login", "AdminAccount");

        if (ModelState.IsValid)
        {
            var existingDoctor = db.Doctors.Find(doctor.DoctorId);
            if (existingDoctor != null)
            {
                existingDoctor.Name = doctor.Name;
                existingDoctor.Specialty = doctor.Specialty;
                existingDoctor.Experience = doctor.Experience;
                existingDoctor.Contact = doctor.Contact;
                existingDoctor.Location = doctor.Location;

                if (ProfileImageFile != null && ProfileImageFile.ContentLength > 0)
                {
                    string fileName = Guid.NewGuid() + Path.GetExtension(ProfileImageFile.FileName);
                    string path = Path.Combine(Server.MapPath("~/Content/DoctorImages"), fileName);
                    ProfileImageFile.SaveAs(path);

                    existingDoctor.ProfileImage = "/Content/DoctorImages/" + fileName;
                }

                db.SaveChanges();
            }
            return RedirectToAction("Doctors");
        }
        return View(doctor);
    }

    // Delete Doctor
    [HttpGet]
    public ActionResult DeleteDoctor(int id)
    {
        var doctor = db.Doctors.Find(id);
        if (doctor != null)
        {
            db.Doctors.Remove(doctor);
            db.SaveChanges();
        }
        return RedirectToAction("Doctors");
    }



    public ActionResult ManageAppointments()
    {
        if (Session["IsAdmin"] == null) return RedirectToAction("Login", "AdminAccount");

        List<AppointmentViewModel> appointments = new List<AppointmentViewModel>();

        using (SqlConnection con = new SqlConnection(
            ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString))
        {
            string query = @"SELECT A.AppointmentId, A.AppointmentDate, A.Status, 
                                U.Name AS UserName, U.Email, 
                                D.Name AS DoctorName, D.Specialty
                         FROM Appointments A
                         INNER JOIN Users U ON A.Id = U.Id
                         INNER JOIN Doctors D ON A.DoctorId = D.DoctorId";

            SqlCommand cmd = new SqlCommand(query, con);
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
                    Specialty = dr["Specialty"].ToString(),
                    UserName = dr["UserName"].ToString(),
                    UserEmail = dr["Email"].ToString()
                });
            }
        }

        return View(appointments);
    }
    [HttpPost]
    public ActionResult UpdateAppointmentStatus(int appointmentId, string status)
    {
        string connStr = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

        using (SqlConnection con = new SqlConnection(connStr))
        {
            string query = "UPDATE Appointments SET Status=@Status WHERE AppointmentId=@AppointmentId";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                // Parameters
                cmd.Parameters.AddWithValue("@Status", status);
                cmd.Parameters.AddWithValue("@AppointmentId", appointmentId);

                // ✅ Timeout बढ़ाया
                cmd.CommandTimeout = 60;

                // Open connection and execute
                con.Open();
                int rows = cmd.ExecuteNonQuery();

                // Safety check
                if (rows == 0)
                {
                return  Content("<script>alert('Appointment updated successfully!'); location.href='/Admin/ManageAppointments'</script>");
                   // TempData["Message"] = "No appointment found to update!";
                }
                else
                {

                    Content("<script>alert('Appointment updated successfully!'); location.href='/Admin/ManageAppointments'</script>");
                   // TempData["Message"] = "Appointment updated successfully!";
                }
            }
        }

        return RedirectToAction("ManageAppointments");
    }




    // ✅ Show all registered users
    string connStr = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
    public ActionResult Users()
    {
        if (Session["IsAdmin"] == null) return RedirectToAction("Login", "AdminAccount");

        List<UserViewModel> users = new List<UserViewModel>();

        using (SqlConnection con = new SqlConnection(connStr))
        {
            string query = "SELECT Id, Name, Email, Password FROM Users";
            SqlCommand cmd = new SqlCommand(query, con);
            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                users.Add(new UserViewModel
                {
                    Id = Convert.ToInt32(dr["Id"]),
                    Name = dr["Name"].ToString(),
                    Email = dr["Email"].ToString(),
                    Password = dr["Password"].ToString()
                });
            }
        }

        return View(users);
    }

    // ✅ Delete User
    public ActionResult DeleteUser(int id)
    {
        using (SqlConnection con = new SqlConnection(connStr))
        {
            string query = "DELETE FROM Users WHERE Id=@Id";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Id", id);
            con.Open();
            cmd.ExecuteNonQuery();
        }

        return RedirectToAction("Users");
    }
}




// ✅ Reuse ViewModel
public class AppointmentViewModel
    {
        public int AppointmentId { get; set; }
        public string AppointmentDate { get; set; }
        public string Status { get; set; }
        public string DoctorName { get; set; }
        public string Specialty { get; set; }
    public int DoctorId { get; internal set; }
    public int Experience { get; internal set; }
    public string Location { get; internal set; }
    public string ProfileImage { get; internal set; }
    public string Contact { get; internal set; }
    public string UserName { get; internal set; }
    public string UserEmail { get; internal set; }

    //public static implicit operator AppointmentViewModel(AppointmentViewModel v)
    //{
    //    throw new NotImplementedException();
    //}
}





