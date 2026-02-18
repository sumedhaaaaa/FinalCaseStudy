using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class AccountController : Controller
    {
        FlightDBEntities1 db = new FlightDBEntities1();

        // ================= REGISTER =================
        public ActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(User user)
        {
            if (ModelState.IsValid)
            {
                user.Role = "Passenger";

                db.Users.Add(user);
                db.SaveChanges();

                // 🔥 Auto login after register
                Session["UserId"] = user.UserId;
                Session["UserName"] = user.Name;
                Session["Role"] = user.Role;

                return RedirectToAction("Index", "Home");
            }

            return View(user);
        }


        // ================= LOGIN =================
        public ActionResult Login(string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }



        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public ActionResult Login(string email, string password,string role, string returnUrl)
        //{
        //    var user = db.Users
        //         .FirstOrDefault(u => u.Email == email
        //                           && u.Password == password
        //                          );

        //    if (user != null)
        //    {
        //        // ✅ SET SESSION (VERY IMPORTANT)
        //        Session["UserId"] = user.UserId;
        //        Session["UserName"] = user.Name;
        //        Session["Role"] = user.Role;

        //        if (!string.IsNullOrEmpty(returnUrl))
        //        {
        //            return Redirect(returnUrl);
        //        }

        //        // ✅ If user tried to book before login
        //        // ✅ If user came from Payment page

        //        // ✅ If user tried to book before login (old logic)
        //        if (Session["PendingFlightId"] != null)
        //        {
        //            int flightId = (int)Session["PendingFlightId"];
        //            Session.Remove("PendingFlightId");

        //            return RedirectToAction("ReviewDetails", "Flight", new { flightId = flightId });
        //        }


        //        // ✅ Normal flow
        //        if (user.Role == "Admin")
        //            return RedirectToAction("Dashboard", "Admin");

        //        return RedirectToAction("Dashboard", "Passenger");
        //    }

        //    ViewBag.Error = "Invalid Email or Password";

        //    return View();
        //}

        [HttpPost]
        public JsonResult Login(string email, string password)
        {
            var user = db.Users
                .FirstOrDefault(u => u.Email == email && u.Password == password);

            if (user != null)
            {
                Session["UserId"] = user.UserId;
                Session["UserName"] = user.Name;
                Session["Role"] = user.Role;

                return Json(new { success = true });
            }

            return Json(new { success = false, message = "Invalid Email or Password" });
        }


        // ================= LOGOUT =================
        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
