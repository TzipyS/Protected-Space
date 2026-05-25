using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Models
{
    public class Shelter
    {
            public int Id { get; set; } // מזהה ייחודי

            public double Latitude { get; set; }  // קו רוחב
            public double Longitude { get; set; } // קו אורך

            public int BuildingTypeId { get; set; } // FK לסוג מבנה
            public BuildingType BuildingType { get; set; } // קשר לאובייקט

            public bool IsOpen24_7 { get; set; } // פתוח תמיד או לא
            public int YearBuilt { get; set; }   // שנת בנייה

            public string ContactName { get; set; } // איש קשר
            public string Phone { get; set; }       // טלפון
            public bool SupportsSms { get; set; }   // האם אפשר לשלוח SMS

            public int Capacity { get; set; }          // קיבולת מקסימלית
            public int CurrentOccupancy { get; set; }  // כמות אנשים כרגע

            public DateTime CreatedAt { get; set; } // תאריך הוספה

            public string ImageUrl { get; set; } // קישור לתמונה

            public ICollection<Review> Reviews { get; set; }// רשימת חוות דעת למיקום
            public int CreatedByUserId { get; set; } // מי יצר (להרשאות)
    }
}
