using AutoMapper;
using NewsFusion.Application.DTOs;
using NewsFusion.Domain;

namespace NewsFusion.Application.Mappers.MappingProfiles;

public class ArticleProfile : Profile
{
    public ArticleProfile()
    {
        CreateMap<Article, ArticleDto>();
    }
}