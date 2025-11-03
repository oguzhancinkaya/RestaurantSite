using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace RestaurantSite.Models.Classes
{
    public class Comment
    {
        public int ID { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string CommentDetail { get; set; }
        public int Star { get; set; }

    }
}