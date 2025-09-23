using AutoMapper;
using NewsFusion.Application.DTOs;
using NewsFusion.Domain;

namespace NewsFusion.Application.Mappers.MappingProfiles;

public class ArticleProfile : Profile
{
    public ArticleProfile()
    {
        CreateMap<Article, ArticleDto>()
            .ForMember(dest => dest.ReporterFirstName,
                opt => opt.MapFrom(src => src.Reporter.FirstName))
            .ForMember(dest => dest.ReporterLastName, opt => opt.MapFrom(src => src.Reporter.LastName));
        ;
    }
}