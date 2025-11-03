using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace RestaurantSite.Models.Classes
{
    public class Drink
    {
        [Key]
        public int ID { get; set; }
        public string DrinkImage { get; set; }
        public string Title { get; set; }
    }
}