using Core.Dto.Reviews;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Dto.Shelters
{
    public class ShelterDto
    {
        public int Id { get; set; }

    public double Latitude { get; set; }
    public double Longitude { get; set; }

    public string BuildingTypeName { get; set; }

    public bool IsOpen24_7 { get; set; }
    public int YearBuilt { get; set; }

    public string ContactName { get; set; }
    public string Phone { get; set; }
    public bool SupportsSms { get; set; }

    public int Capacity { get; set; }
    public int CurrentOccupancy { get; set; }

    public DateTime CreatedAt { get; set; }

    public string ImageUrl { get; set; }

    public int CreatedByUserId { get; set; }

    public double DistanceFromUser { get; set; } // מחושב ב-BLL

    public List<ReviewDto> Reviews { get; set; }
    }
}
