using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class PassengerController : Controller
    {
        FlightDBEntities1 db = new FlightDBEntities1();

        // 🔒 Session Protection
        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            string actionName = filterContext.ActionDescriptor.ActionName;

            // Allow Book (POST) without login
            if (actionName == "Book")
            {
                base.OnActionExecuting(filterContext);
                return;
            }

            // If not logged in OR not Passenger
            if (Session["UserId"] == null ||
                Session["Role"] == null ||
                Session["Role"].ToString() != "Passenger")
            {
                string returnUrl = filterContext.HttpContext.Request.RawUrl;

                filterContext.Result = RedirectToAction(
                    "Login",
                    "Account",
                    new { returnUrl = returnUrl }
                );

                return; // 🔥 IMPORTANT — STOP execution here
            }

            base.OnActionExecuting(filterContext);
        }



        [HttpPost]
        public ActionResult SearchAjax(string source, string destination)
        {
            var flights = db.sp_SearchFlights(source, destination).ToList();
            return PartialView("_SearchResultPartial", flights);
        }


        // ================= DASHBOARD =================
        public ActionResult Dashboard()
        {
            return View();
        }

        // ================= SEARCH FLIGHTS =================
        public ActionResult Search()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Search(string source, string destination)
        {
            var flights = db.sp_SearchFlights(source, destination).ToList();
            return View("SearchResult", flights);
        }

        // ================= BOOK TICKET =================
        public ActionResult Book(int flightId)
        {
            // If user not logged in
            if (Session["UserId"] == null)
            {
                Session["PendingFlightId"] = flightId;
                return RedirectToAction("Login", "Account");
            }

            ViewBag.FlightId = flightId;
            return View("SelectSeats");
        }

        [HttpPost]
        public ActionResult Book(int flightId, string selectedSeats)
        {
            // 🔐 If user not logged in → go to Login
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "Account",
                    new { returnUrl = Url.Action("Payment", "Passenger") });
            }

            var flight = db.Flights.Find(flightId);

            if (flight == null)
                return RedirectToAction("Dashboard");

            // 🚨 No seat selected
            if (string.IsNullOrEmpty(selectedSeats))
            {
                TempData["SeatError"] = "Please select your seat(s).";
                return RedirectToAction("SelectSeats", "Flight", new { id = flightId });
            }

            string[] seatsArray = selectedSeats.Split(',');
            int selectedSeatCount = seatsArray.Length;

            // ✅ Get traveller count from session
            int travellerCount = Session["TravellerCount"] != null
                ? (int)Session["TravellerCount"]
                : 1;

            // 🚨 CRITICAL VALIDATION
            if (selectedSeatCount != travellerCount)
            {
                TempData["SeatError"] = "Number of selected seats must match number of travellers.";
                return RedirectToAction("SelectSeats", "Flight", new { id = flightId });
            }

            decimal baseFare = flight.Fare;

            string tripType = Session["TripType"]?.ToString();
            string travelClass = Session["TravelClass"]?.ToString();
            string specialFare = Session["SpecialFare"]?.ToString();

            // Travel Class multiplier
            if (travelClass == "Premium Economy")
                baseFare *= 1.5m;
            else if (travelClass == "Business")
                baseFare *= 2m;
            else if (travelClass == "First Class")
                baseFare *= 3m;

            // Special Fare discount
            if (specialFare == "Student")
                baseFare *= 0.9m;
            else if (specialFare == "Armed Forces")
                baseFare *= 0.85m;

            // Round trip multiplier
            if (tripType == "RoundTrip")
                baseFare *= 2m;

            decimal totalAmount = selectedSeatCount * baseFare;

            // ✅ Store booking data in Session
            Session["BookingFlightId"] = flightId;
            Session["BookingSeats"] = selectedSeatCount;
            Session["SelectedSeats"] = selectedSeats;
            Session["PreviewAmount"] = totalAmount;

            return RedirectToAction("Payment", "Passenger");
        }




        // ================= VIEW MY BOOKINGS =================
        public ActionResult MyBookings()
        {
            int userId = (int)Session["UserId"];
            var bookings = db.sp_GetBookingsByUser(userId).ToList();
            return View(bookings);
        }

        public ActionResult Payment()
        {
            // If user not logged in
            if (Session["UserId"] == null)
            {
                string returnUrl = Url.Action("Payment", "Passenger");
                return RedirectToAction("Login", "Account", new { returnUrl = returnUrl });
            }

            if (Session["BookingFlightId"] == null ||
                Session["BookingSeats"] == null)
            {
                return RedirectToAction("Dashboard");
            }

            ViewBag.FlightId = Session["BookingFlightId"];
            ViewBag.Seats = Session["BookingSeats"];

            return View();
        }


        [HttpPost]
        public ActionResult ConfirmPayment(string paymentMethod)
        {
            if (Session["BookingFlightId"] == null ||
                Session["BookingSeats"] == null ||
                Session["UserId"] == null)
            {
                return RedirectToAction("Dashboard");
            }

            int flightId = (int)Session["BookingFlightId"];
            int seats = (int)Session["BookingSeats"];
            int userId = (int)Session["UserId"];

            // 🔥 Get real values from Session
            string tripType = Session["TripType"]?.ToString();
            string travelClass = Session["TravelClass"]?.ToString();
            string specialFare = Session["SpecialFare"]?.ToString();
            DateTime departureDate = (DateTime)Session["DepartureDate"];
            DateTime? returnDate = Session["ReturnDate"] as DateTime?;

            db.sp_BookTicket(userId,
                             flightId,
                             seats,
                             tripType,
                             travelClass,
                             specialFare,
                             departureDate,
                             returnDate);

            db.SaveChanges();

            // Clean booking-related session
            Session.Remove("BookingFlightId");
            Session.Remove("BookingSeats");

            return RedirectToAction("MyBookings");
        }

        // ================= CANCEL BOOKING =================
        public ActionResult Cancel(int bookingId)
        {
            db.sp_CancelTicket(bookingId);
            db.SaveChanges();

            return RedirectToAction("MyBookings");
        }




        public ActionResult BookingDetails(int bookingId)
        {
            var booking = db.Bookings
                            .Include("Flight")
                            .FirstOrDefault(b => b.BookingId == bookingId);

            if (booking == null)
                return HttpNotFound();

            return PartialView("_BookingDetailsPartial", booking);
        }



    }
}