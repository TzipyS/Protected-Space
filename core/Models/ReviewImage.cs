using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Models
{
    public class ReviewImage
    {
        public int Id { get; set; } // מזהה
        public int ReviewId { get; set; } // FK לחוות דעת
        public string ImageUrl { get; set; } // קישור לתמונה
    }
}
