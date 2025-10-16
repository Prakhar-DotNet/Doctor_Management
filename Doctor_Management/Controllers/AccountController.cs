using Doctor_Management.Models;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Web.Mvc;

namespace Doctor_Management.Controllers
{
    public class AccountController : Controller
    {
        private string connectionString = @"Data Source=SANATANI\SQLEXPRESS;Initial Catalog = DoctorDB; Integrated Security = True;";

        // GET: Register
        public ActionResult Register()
        {
            return View();
        }

        // POST: Register
        [HttpPost]
        public ActionResult Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query = "INSERT INTO Users (Name, Email, Password) VALUES (@Name, @Email, @Password)";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Name", model.Name);
                        cmd.Parameters.AddWithValue("@Email", model.Email);
                        cmd.Parameters.AddWithValue("@Password", model.Password);

                        try
                        {
                            cmd.ExecuteNonQuery();
                            ViewBag.Message = "Registration successful!";
                        }
                        catch (SqlException ex)
                        {
                            if (ex.Number == 2627) // Unique constraint error
                                ModelState.AddModelError("", "Email already exists!");
                            else
                                ModelState.AddModelError("", "Error: " + ex.Message);
                        }
                    }
                }
            }
            return View(model);
        }

        // GET: Login
        public ActionResult Login()
        {
            return View();
        }

        // POST: Login
        [HttpPost]
       
        public ActionResult Login(string email, string password)
        {
            // Clear old session first
            Session.Clear();
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString))
            {
                string query = "SELECT Id, Name, Email FROM Users WHERE Email=@Email AND Password=@Password";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@Password", password);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    Session["UserId"] = dr["Id"];
                    Session["UserName"] = dr["Name"];
                    Session["UserEmail"] = dr["Email"];
                    return RedirectToAction("Dashboard", "Patient");
                }
            }
            ViewBag.Error = "Invalid Email or Password";
            return View();
        }

        // Logout
        public ActionResult Logout()
        {
            Session.Clear();   // Sab session variables clear kar do
            return RedirectToAction("Login", "Account"); // Login page pe redirect
        }
    }
}
