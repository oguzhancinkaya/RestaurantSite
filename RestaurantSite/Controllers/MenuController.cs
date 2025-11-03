using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using RestaurantSite.Models.Classes;

namespace RestaurantSite.Controllers
{
    public class MenuController : Controller
    {
        Context c = new Context();
        public ActionResult Index()
        {
            var values = c.Foods.ToList();
            return View(values);
        }

        public ActionResult Dessert()
        {
            var values = c.Desserts.ToList();
            return View(values);
        }

        public ActionResult Drink()
        {
            var values = c.Drinks.ToList();
            return View(values);
        }
    }
}