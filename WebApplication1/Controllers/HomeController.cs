using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication1.Models;


namespace WebApplication1.Controllers
{
    public class HomeController : Controller
    {
        // Landing Page
        public ActionResult Index()
        {
            return View();
        }

        // About Page
        public ActionResult About()
        {
            ViewBag.Message = "Flight Reservation System allows passengers to search and book flights easily.";
            return View();
        }

        // Contact Page
        public ActionResult Contact()
        {
            ViewBag.Message = "Contact us for support regarding flight booking.";
            return View();
        }

       


        // Redirect based on login
        public ActionResult RedirectUser()
        {
            if (Session["UserId"] == null)
                return RedirectToAction("Login", "Account");

            if (Session["Role"].ToString() == "Admin")
                return RedirectToAction("Dashboard", "Admin");

            return RedirectToAction("Dashboard", "Passenger");
        }

        // Auto Suggest Cities (AJAX)
        public JsonResult GetCities(string term)
        {
            FlightDBEntities1 db = new FlightDBEntities1();

            var sourceCities = db.Flights
                        .Where(f => f.Source.StartsWith(term))
                        .Select(f => f.Source);

            var destinationCities = db.Flights
                                      .Where(f => f.Destination.StartsWith(term))
                                      .Select(f => f.Destination);

            var cities = sourceCities
                         .Union(destinationCities)
                         .Distinct()
                         .Take(10)
                         .ToList();

            return Json(cities, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ChooseLogin()
        {
            return View();
        }


    }
}