using Application.Menu.Dtos;
using AutoMapper;
using Domain.Menu.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Menu.MappingProfiles
{
	public class MenuMappingProfile : Profile
	{
		public MenuMappingProfile() 
		{
			CreateMap<Food, FoodDto>().ReverseMap();
		}
	}
}
