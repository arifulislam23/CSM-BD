using AutoMapper;
using BCS.BLL.Services.Book.DTOs;
using BCS.Entities.Entities;

namespace BCS.BLL.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Book, BookDTO>()
                .ForMember(dest => dest.CreatedByName, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedByName, opt => opt.Ignore())
                .ReverseMap();
        }
    }
}