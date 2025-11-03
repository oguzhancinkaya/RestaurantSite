using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using RestaurantSite.Models.Classes;

namespace RestaurantSite.Controllers
{
    public class DefaultController : Controller
    {
        Context c = new Context();

        DataReception dr = new DataReception();
        public ActionResult Index()
        {
            dr.HomeSliderValue = c.Homes.ToList();
            dr.AnnouncementValue = c.Announcements.ToList();
            dr.NewsValue = c.Newss.ToList();
            return View(dr);
        }
    }
}