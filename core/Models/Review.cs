using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Models
{
    public class Review
    {
        public int Id { get; set; } // מזהה
        public int ShelterId { get; set; } // FK למיקום
        public Shelter Shelter { get; set; } // קשר לאובייקט מיקום
        public int Rating { get; set; } // דירוג (למשל 1-5)
        public string Content { get; set; } // תוכן חוות דעת
        public DateTime CreatedAt { get; set; } // תאריך
        public List<ReviewImage> Images { get; set; } // תמונות
    }
}
