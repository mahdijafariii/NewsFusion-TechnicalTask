using Microsoft.Extensions.DependencyInjection;
using NewsFusion.Application.Features.Article;
using NewsFusion.Application.Features.Article.Read;
using NewsFusion.Application.Features.Article.Read.GetRecentArticles;
using NewsFusion.Application.Features.Article.Read.GetTopReporters;
using NewsFusion.Application.Features.Article.Write.AddBulkArticle;
using NewsFusion.Application.Interfaces;
using NewsFusion.Application.Interfaces.Cache;
using NewsFusion.Application.Mappers;
using NewsFusion.Application.Services;


namespace NewsFusion.Application;

public static class ApplicationServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        
        services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

        services.AddScoped<IAddArticleService, AddArticleService>();
        services.AddScoped<IAddBulkArticlesService, AddBulkArticlesService>();
        services.AddScoped<ICsvReaderService, CsvReaderService>();
        services.AddScoped<IImportArticlesService, ImportArticlesService>();
        services.AddScoped<ICsvToArticleMapper, CsvToArticleMapper>();
        
        
        services.AddScoped<IGetArticlesOrderedByDate, GetArticlesOrderedByDate>();
        services.AddScoped<IGetRecentArticles, GetRecentArticles>();
        services.AddScoped<IGetTopReporters, GetTopReporters>();
        services.AddScoped<IGetArticlesByCountryAndDate, GetArticlesByCountryAndDate>();


        return services;
    }
}
