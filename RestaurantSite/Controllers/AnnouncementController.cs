using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using RestaurantSite.Models.Classes;

namespace RestaurantSite.Controllers
{
    public class AnnouncementController : Controller
    {
        Context c = new Context();
        public ActionResult Index()
        {
            var values = c.Announcements.ToList();
            return View(values);
        }
    }
}