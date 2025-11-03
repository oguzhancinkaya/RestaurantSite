using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace RestaurantSite.Models.Classes
{
    public class DataReception
    {
        public IEnumerable<News> NewsDetailValue { get; set; }
        public IEnumerable<News> NewsValue { get; set; }
        public IEnumerable<Announcement> AnnouncementValue { get; set; }
        public IEnumerable<Home> HomeSliderValue { get; set; }


    }
}