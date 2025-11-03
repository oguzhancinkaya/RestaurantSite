using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using RestaurantSite.Models.Classes;

namespace RestaurantSite.Controllers
{
    public class CommentController : Controller
    {
        Context c = new Context();
        public ActionResult Index()
        {
            var values = c.Comments.ToList();
            return View(values);
        }

        [HttpGet]
        public ActionResult AddComment()
        {
            return View();
        }

        [HttpPost]
        public ActionResult AddComment(Comment p)
        {
            c.Comments.Add(p);
            c.SaveChanges();
            return RedirectToAction("Index");
        }

    }
}