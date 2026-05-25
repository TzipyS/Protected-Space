using AutoMapper;
using Core.Dto.Location;
using Core.Dto.Reviews;
using Core.Dto.Shelters;
using Core.Models;
using Core.Dto.BuildingTypes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Mapping
{
    public class MyProfile:Profile
    {
        public MyProfile()
        {

            // =========================
            // BuildingType
            // =========================

            CreateMap<BuildingType, BuildingTypeDto>();
            CreateMap<CreateBuildingTypeDto, BuildingType>();
            CreateMap<UpdateBuildingTypeDto, BuildingType>();

            // =========================
            // Shelter (הישות שלך)
            // =========================

            CreateMap<Shelter, ShelterDto>()
                .ForMember(dest => dest.BuildingTypeName,
                    opt => opt.MapFrom(src => src.BuildingType.Name))
                .ForMember(dest => dest.Latitude,
                    opt => opt.MapFrom(src => src.Latitude))
                .ForMember(dest => dest.Longitude,
                    opt => opt.MapFrom(src => src.Longitude));

            CreateMap<CreateShelterDto, Shelter>();
            CreateMap<UpdateShelterDto, Shelter>();

            // =========================
            // Review
            // =========================

            CreateMap<Review, ReviewDto>()
                .ForMember(dest => dest.Images,
                    opt => opt.MapFrom(src =>
                        src.Images.Select(i => i.ImageUrl).ToList()));

            CreateMap<CreateReviewDto, Review>();
        }
    }
}
