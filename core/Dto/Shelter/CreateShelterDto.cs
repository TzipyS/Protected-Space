using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Dto.Location
{
    public class CreateShelterDto
    {
        public double Latitude { get; set; }
        public double Longitude { get; set; }

        public int BuildingTypeId { get; set; }

        public bool IsOpen24_7 { get; set; }
        public int YearBuilt { get; set; }

        public string ContactName { get; set; }
        public string Phone { get; set; }
        public bool SupportsSms { get; set; }

        public int Capacity { get; set; }

        public string ImageUrl { get; set; }
    }
}
