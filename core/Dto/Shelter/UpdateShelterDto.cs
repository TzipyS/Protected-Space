using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Dto.Location
{
    public class UpdateShelterDto
    {
        public bool IsOpen24_7 { get; set; }
        public int Capacity { get; set; }
        public int CurrentOccupancy { get; set; }

        public string ContactName { get; set; }
        public string Phone { get; set; }

        public string ImageUrl { get; set; }
    }
}
