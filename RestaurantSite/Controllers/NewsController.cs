using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Newtonsoft.Json.Linq;
using RestaurantSite.Models.Classes;

namespace RestaurantSite.Controllers
{
    public class NewsController : Controller
    {

        Context c = new Context();
        public ActionResult Index()
        {
            var values = c.Newss.ToList();
            return View(values);
        }

        DataReception dr = new DataReception();
        public ActionResult NewsDetail(int id)
        {
            dr.NewsDetailValue = c.Newss.Where(x => x.ID == id).ToList();
            return View(dr);
        }

    }
}