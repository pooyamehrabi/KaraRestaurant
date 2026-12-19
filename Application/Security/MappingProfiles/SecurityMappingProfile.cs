using Application.Organizations.Dtos;
using Application.Security.Dtos;
using AutoMapper;
using Domain.Organizations.Entities;
using Domain.Security.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Security.MappingProfiles
{
    public class SecurityMappingProfile : Profile
    {
        public SecurityMappingProfile()
        {
            CreateMap<User, UserDto>().ReverseMap();
            CreateMap<Role, RoleDto>().ReverseMap();
            CreateMap<Function, FunctionDto>().ReverseMap();
            CreateMap<UserRole, UserRoleDto>().ReverseMap();
            CreateMap<RoleFunction, RoleFunctionDto>().ReverseMap();
            CreateMap<UserFunction, UserFunctionDto>().ReverseMap();
			//CreateMap<UserDto, LoginDto>().ReverseMap();
			CreateMap<UserDto, LoginDto>()
			.ForMember(dest => dest.Token, opt => opt.Ignore());

			CreateMap<LoginDto, UserDto>()
				.ForMember(dest => dest.Password, opt => opt.Ignore())
				.ForMember(dest => dest.PersonId, opt => opt.Ignore())
				.ForMember(dest => dest.TwoFactorEnabled, opt => opt.Ignore())
				.ForMember(dest => dest.LockedStartTime, opt => opt.Ignore())
				.ForMember(dest => dest.LockedEndTime, opt => opt.Ignore())
				.ForMember(dest => dest.PersonName, opt => opt.Ignore())
				.ForMember(dest => dest.PersonFamily, opt => opt.Ignore())
				.ForMember(dest => dest.CardNo, opt => opt.Ignore());
		}
    }
}
