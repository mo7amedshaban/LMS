using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Identity;
using my_api.DTOs;
using my_api.Models;

namespace my_api
{
    public class MappingProfile :Profile
    {
        public MappingProfile()
        {
            CreateMap<RegisterDto,AppUser>()
                .ForMember(dest => dest.PasswordHash, opt => opt.Ignore())
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Email))
            .ReverseMap();
            
        }
        
    }
}