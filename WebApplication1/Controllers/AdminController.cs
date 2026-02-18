using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication1.Models;


        

namespace WebApplication1.Controllers
    {
        public class AdminController : Controller
        {
            // ✅ Entity Framework Context
            FlightDBEntities1 db = new FlightDBEntities1();

            // 🔒 Session Protection
            protected override void OnActionExecuting(ActionExecutingContext filterContext)
            {
                if (Session["UserId"] == null ||
                    Session["Role"] == null ||
                    Session["Role"].ToString() != "Admin")
                {
                    filterContext.Result = RedirectToAction("Login", "Account");
                }

                base.OnActionExecuting(filterContext);
            }

            // ================= DASHBOARD =================
            public ActionResult Dashboard()
            {
                return View();
            }

            // ================= ADD FLIGHT =================
            public ActionResult AddFlight()
            {
                return View();
            }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddFlight(Flight flight)
        {
            if (ModelState.IsValid)
            {
                flight.AvailableSeats = flight.TotalSeats;   // Important

                db.Flights.Add(flight);
                db.SaveChanges();

                return RedirectToAction("ViewFlights");
            }

            return View(flight);
        }


        // ================= VIEW FLIGHTS =================
        public ActionResult ViewFlights()
            {
                var flights = db.Flights.ToList();
                return View(flights);
            }

            // ================= EDIT FLIGHT =================
            public ActionResult EditFlight(int id)
            {
                var flight = db.Flights.Find(id);
                return View(flight);
            }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditFlight(Flight flight)
        {
            if (ModelState.IsValid)
            {
                var existingFlight = db.Flights.Find(flight.FlightId);

                if (existingFlight != null)
                {
                    existingFlight.FlightNumber = flight.FlightNumber;
                    existingFlight.Source = flight.Source;
                    existingFlight.Destination = flight.Destination;
                    existingFlight.DepartureTime = flight.DepartureTime;
                    existingFlight.ArrivalTime = flight.ArrivalTime;
                    existingFlight.TotalSeats = flight.TotalSeats;
                    existingFlight.Fare = flight.Fare;

                    db.SaveChanges();
                }

                return RedirectToAction("ViewFlights");
            }

            return View(flight);
        }


        // ================= DELETE FLIGHT =================
        public ActionResult DeleteFlight(int id)
        {
            var flight = db.Flights.Find(id);

            if (flight != null)
            {
                db.Flights.Remove(flight);
                db.SaveChanges();
            }

            return RedirectToAction("ViewFlights");
        }


        // ================= VIEW BOOKINGS =================
        public ActionResult ViewBookings(int flightId)
        {
            ViewBag.FlightId = flightId;

            var bookings = db.sp_GetBookingsByFlight(flightId).ToList();

            return View(bookings);
        }


        // ================= CANCEL BOOKING =================
        public ActionResult CancelBooking(int bookingId, int flightId)
        {
            db.sp_CancelTicket(bookingId);
            db.SaveChanges();

            return RedirectToAction("ViewBookings", new { flightId = flightId });
        }

    }
}


