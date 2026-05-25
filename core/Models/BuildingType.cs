using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Models
{
    public class BuildingType
    {
        public int Id { get; set; }              // מזהה ייחודי
        public string Name { get; set; }         // שם סוג המבנה (ממד, מקלט וכו')
        public int  ProtectionLevel { get; set; } // רמת מיגון (מספרי / אפשר גם enum)

    }
}
