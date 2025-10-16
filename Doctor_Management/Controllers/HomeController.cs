using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Doctor_Management.Models;

namespace Doctor_Management.Controllers
{
    public class HomeController : Controller
    {
        // GET: Home
     
            ApplicationDbContext db = new ApplicationDbContext();

            public ActionResult Index()
            {
                // Doctors list nikalna
                var doctors = db.Doctors.ToList();

                // View me bhejna
                return View(doctors);
            }
        
        public ActionResult ContactUs()
        {
            return View();
        }
        public ActionResult AboutUs()
        {
            return View();
        }
        public ActionResult AdminLogin()
        {
            return View();
        }
        [HttpPost]
        public ActionResult AdminLogin(string userid, string password)
        {

            if (userid.Equals("prakhar") && password.Equals("123"))
            {
                Session["admin"] = userid;
                return Content("<script>alert('Welcome Admin');location.href='/Admin/Dashboard'</script>");

            }
            else
            {
                return Content("<script>alert('Incorrect Userid');location.href='/Account/Login'</script>");
            }
        }
    }
}