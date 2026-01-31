using AutoMapper;
using BCS.BLL.Services.Book.DTOs;
using BCS.Web.ViewModels;

namespace BCS.Web.Mapping
{
    public class WebMappingProfile : Profile
    {
        public WebMappingProfile()
        {
            CreateMap<BookViewModel, BookDTO>().ReverseMap();
        }
    }
}
