using Doctor_Management.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Doctor_Management.Controllers
{
    public class DoctorsController : Controller
{
    private ApplicationDbContext db = new ApplicationDbContext();

    // GET: Doctors/List
    public ActionResult List(string specialty)
    {
        // doctors list load
        var doctors = db.Doctors.ToList();

        // filter by specialty (अगर user ने select किया हो)
        if (!string.IsNullOrEmpty(specialty))
        {
            doctors = doctors
                      .Where(d => d.Specialty == specialty)
                      .ToList();
        }

        // dropdown के लिए specialties list
        ViewBag.Specialties = db.Doctors
                                .Select(d => d.Specialty)
                                .Distinct()
                                .OrderBy(s => s)
                                .ToList();

        return View(doctors);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            db.Dispose();
        }
        base.Dispose(disposing);
    }
}
}