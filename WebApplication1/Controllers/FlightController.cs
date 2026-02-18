using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class FlightController : Controller
    {
        FlightDBEntities1 db = new FlightDBEntities1();

        // ==============================
        // HOME
        // ==============================
        public ActionResult Index()
        {
            return View();
        }


       

        // ==============================
        // SEARCH FLIGHTS
        // ==============================
        [HttpPost]
        public ActionResult Search(string source,
                                   string destination,
                                   string tripType,
                                   DateTime departureDate,
                                   DateTime? returnDate,
                                   string travelClass,
                                   string specialFare)
        {
            // Store search selections in Session
            Session["TripType"] = tripType;
            Session["DepartureDate"] = departureDate;
            Session["ReturnDate"] = returnDate;
            Session["TravelClass"] = travelClass;
            Session["SpecialFare"] = specialFare;

            ViewBag.TripType = tripType;
            ViewBag.DepartureDate = departureDate;
            ViewBag.ReturnDate = returnDate;
            ViewBag.TravelClass = travelClass;
            ViewBag.SpecialFare = specialFare;

            var flights = db.Flights
                .Where(f => f.Source == source &&
                            f.Destination == destination &&
                            f.AvailableSeats > 0)
                .ToList();

            // 🔥 APPLY DISCOUNT LOGIC
            foreach (var flight in flights)
            {
                if (specialFare == "Student")
                {
                    flight.Fare = flight.Fare - (flight.Fare * 0.30m);
                }
                else if (specialFare == "Armed Forces")
                {
                    flight.Fare = flight.Fare - 600;

                    if (flight.Fare < 0)
                        flight.Fare = 0;
                }
            }


            return View("AvailableFlights", flights);
        }

        // ==============================
        // REVIEW DETAILS PAGE (NEW)
        // ==============================
        public ActionResult ReviewDetails(int flightId)
        {
            var flight = db.Flights.Find(flightId);

            if (flight == null)
                return RedirectToAction("Index");

            // Apply discount again (for safety)
            string specialFare = Session["SpecialFare"]?.ToString();

            if (specialFare == "Student")
            {
                flight.Fare = flight.Fare - (flight.Fare * 0.30m);
            }
            else if (specialFare == "Armed Forces")
            {
                flight.Fare = flight.Fare - 600;

                if (flight.Fare < 0)
                    flight.Fare = 0;
            }


            return View(flight);
        }

        // ==============================
        // CONTINUE TO SEAT SELECTION
        // ==============================
        [HttpPost]
        public ActionResult ReviewDetails(int flightId,
                                  string[] FirstName,
                                  string[] LastName,
                                  string[] Gender,
                                  string countryCode,
                                  string mobile,
                                  string email)
        {
            Session["FirstNames"] = FirstName;
            Session["LastNames"] = LastName;
            Session["Genders"] = Gender;
            Session["TravellerCount"] = FirstName.Length;

            Session["Mobile"] = mobile;
            Session["Email"] = email;

            return RedirectToAction("SelectSeats", "Flight", new { id = flightId });
        }

        // ==============================
        // SELECT SEATS
        // ==============================
        public ActionResult SelectSeats(int id)
        {
            var flight = db.Flights.Find(id);

            if (flight == null)
                return RedirectToAction("Index");

            return View(flight);
        }
    }
}
