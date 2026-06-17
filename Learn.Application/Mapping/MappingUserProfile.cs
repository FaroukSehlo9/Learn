using AutoMapper;
using Learn.Application.DTOS.UserDTO;
using Learn.Application.Models.AuthDTO;
using Learn.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Learn.Application.Mapping
{
    public class MappingUserProfile : Profile
    {
        public MappingUserProfile()
        {

            //CreateMap<UserInput, User>()
                // .ForMember(dest => dest.AlternativePhone, opt => opt.MapFrom(src => src.AlternativePhone))
            CreateMap<RegistrationRequest, User>();
            CreateMap<UserInput, User>();
            CreateMap<UserUpdateInput, User>();

        }
    }
    }
