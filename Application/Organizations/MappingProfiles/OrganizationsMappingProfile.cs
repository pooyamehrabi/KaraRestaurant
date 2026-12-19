using Application.Menu.Dtos;
using Application.Organizations.Dtos;
using AutoMapper;
using Domain.Menu.Entities;
using Domain.Organizations.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Organizations.MappingProfiles
{
    public class OrganizationsMappingProfile : Profile
    {
        public OrganizationsMappingProfile()
        {
            CreateMap<Person, PersonDto>().ReverseMap();
            CreateMap<Organization, OrganizationDto>().ReverseMap();
            CreateMap<Domain.Organizations.Entities.Restaurant, RestaurantDto>().ReverseMap();
        }
    }
}
