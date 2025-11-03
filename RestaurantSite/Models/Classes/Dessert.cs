using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace RestaurantSite.Models.Classes
{
    public class Dessert
    {
        [Key]
        public int ID { get; set; }
        public string DessertImage { get; set; }
        public string Title { get; set; }
    }
}