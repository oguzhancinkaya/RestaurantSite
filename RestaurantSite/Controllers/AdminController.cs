using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using RestaurantSite.Models.Classes;

namespace RestaurantSite.Controllers
{
    public class AdminController : Controller
    {
        Context c = new Context();
        public ActionResult Index()
        {
            var values = c.Homes.ToList();
            return View(values);
        }

        [HttpGet]
        public ActionResult AddIndex()
        {
            return View();
        }

        [HttpPost]
        public ActionResult AddIndex(Home p)
        {
            c.Homes.Add(p);
            c.SaveChanges();
            return RedirectToAction("Index");
        }

        public ActionResult DeleteIndex(int id)
        {
            var b = c.Homes.Find(id);
            c.Homes.Remove(b);
            c.SaveChanges();
            return RedirectToAction("Index");
        }

        public ActionResult GetIndex(int id)
        {
            var ga = c.Homes.Find(id);
            return View("GetIndex", ga);
        }

        public ActionResult UpdateIndex(Home b)
        {
            var ua = c.Homes.Find(b.ID);
            ua.SliderImage = b.SliderImage;
            c.SaveChanges();
            return RedirectToAction("Index");
        }

        public ActionResult About()
        {
            var values = c.Abouts.ToList();
            return View(values);
        }

        public ActionResult GetAbout(int id)
        {
            var ga = c.Abouts.Find(id);
            return View("GetAbout", ga);
        }

        public ActionResult UpdateAbout(About b)
        {
            var ua = c.Abouts.Find(b.ID);
            ua.AboutImage = b.AboutImage;
            ua.Description = b.Description;
            c.SaveChanges();
            return RedirectToAction("About");
        }

        public ActionResult Announcement()
        {
            var values = c.Announcements.ToList();
            return View(values);
        }

        [HttpGet]
        public ActionResult AddAnnouncement()
        {
            return View();
        }

        [HttpPost]
        public ActionResult AddAnnouncement(Announcement d)
        {
            c.Announcements.Add(d);
            c.SaveChanges();
            return RedirectToAction("Announcement");
        }

        public ActionResult DeleteAnnouncement(int id)
        {
            var b = c.Announcements.Find(id);
            c.Announcements.Remove(b);
            c.SaveChanges();
            return RedirectToAction("Announcement");
        }

        public ActionResult GetAnnouncement(int id)
        {
            var ga = c.Announcements.Find(id);
            return View("GetAnnouncement", ga);
        }

        public ActionResult UpdateAnnouncement(Announcement b)
        {
            var ua = c.Announcements.Find(b.ID);
            ua.Title = b.Title;
            ua.Description = b.Description;
            c.SaveChanges();
            return RedirectToAction("Announcement");
        }

        public ActionResult Comment()
        {
            var values = c.Comments.ToList();
            return View(values);
        }

        public ActionResult DeleteComment(int id)
        {
            var b = c.Comments.Find(id);
            c.Comments.Remove(b);
            c.SaveChanges();
            return RedirectToAction("Comment");
        }

        public ActionResult Employee()
        {
            var values = c.Employees.ToList();
            return View(values);
        }


        [HttpGet]
        public ActionResult AddEmployee()
        {
            return View();
        }

        [HttpPost]
        public ActionResult AddEmployee(Employee d)
        {
            c.Employees.Add(d);
            c.SaveChanges();
            return RedirectToAction("Employee");
        }

        public ActionResult DeleteEmployee(int id)
        {
            var b = c.Employees.Find(id);
            c.Employees.Remove(b);
            c.SaveChanges();
            return RedirectToAction("Employee");
        }

        public ActionResult News()
        {
            var values = c.Newss.ToList();
            return View(values);
        }

        [HttpGet]
        public ActionResult AddNews()
        {
            return View();
        }

        [HttpPost]
        public ActionResult AddNews(News d)
        {
            c.Newss.Add(d);
            c.SaveChanges();
            return RedirectToAction("News");
        }

        public ActionResult DeleteNews(int id)
        {
            var b = c.Newss.Find(id);
            c.Newss.Remove(b);
            c.SaveChanges();
            return RedirectToAction("News");
        }

        public ActionResult GetNews(int id)
        {
            var ga = c.Newss.Find(id);
            return View("GetNews", ga);
        }

        public ActionResult UpdateNews(News b)
        {
            var ua = c.Newss.Find(b.ID);
            ua.Title = b.Title;
            ua.NewsImage = b.NewsImage;
            ua.Description = b.Description;
            c.SaveChanges();
            return RedirectToAction("News");
        }


        public ActionResult Food()
        {
            var values = c.Foods.ToList();
            return View(values);
        }

        [HttpGet]
        public ActionResult AddFood()
        {
            return View();
        }

        [HttpPost]
        public ActionResult AddFood(Food d)
        {
            c.Foods.Add(d);
            c.SaveChanges();
            return RedirectToAction("Food");
        }

        public ActionResult DeleteFood(int id)
        {
            var b = c.Foods.Find(id);
            c.Foods.Remove(b);
            c.SaveChanges();
            return RedirectToAction("Food");
        }

        public ActionResult GetFood(int id)
        {
            var ga = c.Foods.Find(id);
            return View("GetFood", ga);
        }

        public ActionResult UpdateFood(Food b)
        {
            var ua = c.Foods.Find(b.ID);
            ua.Title = b.Title;
            ua.FoodImage = b.FoodImage;
            c.SaveChanges();
            return RedirectToAction("Food");
        }

        public ActionResult Drink()
        {
            var values = c.Drinks.ToList();
            return View(values);
        }

        [HttpGet]
        public ActionResult AddDrink()
        {
            return View();
        }

        [HttpPost]
        public ActionResult AddDrink(Drink d)
        {
            c.Drinks.Add(d);
            c.SaveChanges();
            return RedirectToAction("Drink");
        }

        public ActionResult DeleteDrink(int id)
        {
            var b = c.Drinks.Find(id);
            c.Drinks.Remove(b);
            c.SaveChanges();
            return RedirectToAction("Drink");
        }

        public ActionResult GetDrink(int id)
        {
            var ga = c.Drinks.Find(id);
            return View("GetDrink", ga);
        }

        public ActionResult UpdateDrink(Drink b)
        {
            var ua = c.Drinks.Find(b.ID);
            ua.Title = b.Title;
            ua.DrinkImage = b.DrinkImage;
            c.SaveChanges();
            return RedirectToAction("Drink");
        }

        public ActionResult Dessert()
        {
            var values = c.Desserts.ToList();
            return View(values);
        }

        [HttpGet]
        public ActionResult AddDessert()
        {
            return View();
        }

        [HttpPost]
        public ActionResult AddDessert(Dessert d)
        {
            c.Desserts.Add(d);
            c.SaveChanges();
            return RedirectToAction("Dessert");
        }

        public ActionResult DeleteDessert(int id)
        {
            var b = c.Desserts.Find(id);
            c.Desserts.Remove(b);
            c.SaveChanges();
            return RedirectToAction("Dessert");
        }

        public ActionResult GetDessert(int id)
        {
            var ga = c.Desserts.Find(id);
            return View("GetDessert", ga);
        }

        public ActionResult UpdateDessert(Dessert b)
        {
            var ua = c.Desserts.Find(b.ID);
            ua.Title = b.Title;
            ua.DessertImage = b.DessertImage;
            c.SaveChanges();
            return RedirectToAction("Dessert");
        }
    }
}