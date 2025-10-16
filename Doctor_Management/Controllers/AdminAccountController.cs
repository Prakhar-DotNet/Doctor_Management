using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Doctor_Management.Controllers
{
    public class AdminAccountController : Controller
    {
    
            // GET: Admin/Login
            public ActionResult Login()
            {
                return View();
            }

            // POST: Admin/Login
            [HttpPost]
            public ActionResult Login(string username, string password)
            {
                // Simple hardcoded admin credentials (for learning only)
                if (!string.IsNullOrEmpty(username) && !string.IsNullOrEmpty(password))
                {
                    if (username.ToLower() == "prakhar" && password == "123")
                    {
                        // set admin session
                        Session["IsAdmin"] = true;
                        Session["AdminName"] = "Prakhar";
                        return RedirectToAction("Dashboard", "Admin"); // admin dashboard
                    }
                }

                ViewBag.Error = "Invalid admin credentials";
                return View();
            }

            // GET: Admin/Logout
            public ActionResult Logout()
            {
                Session.Remove("IsAdmin");
                Session.Remove("AdminName");
                return RedirectToAction("Login");
            }
        }
    }
