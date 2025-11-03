using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace RestaurantSite.Models.Classes
{
    public class Employee
    {
        [Key]
        public int ID { get; set; }
        public string AboutImage { get; set; }
        public string Description { get; set; }
    }
}