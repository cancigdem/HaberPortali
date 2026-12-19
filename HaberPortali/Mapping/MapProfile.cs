using AutoMapper;
using HaberPortali.Models;
using HaberPortali.ViewModels;

namespace HaberPortali.Mapping
{
    public class MapProfile : Profile
    {
        public MapProfile()
        {
            CreateMap<News, NewsModel>();
            CreateMap<Category, CategoryModel>();
            CreateMap<Comment, CommentModel>()
                .ForMember(d => d.UserFullName, o => o.MapFrom(s => s.User != null ? s.User.FullName : ""))
                .ForMember(d => d.UserName, o => o.MapFrom(s => s.User != null ? s.User.UserName : ""))
                .ForMember(d => d.NewsTitle, o => o.MapFrom(s => s.News != null ? s.News.Title : ""));
            CreateMap<AppUser, UserModel>()
                .ForMember(d => d.Roles, o => o.Ignore());
        }
    }
}
