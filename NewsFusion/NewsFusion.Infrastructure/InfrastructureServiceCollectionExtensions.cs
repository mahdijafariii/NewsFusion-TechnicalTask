using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NewsFusion.Infrastructure.Repository.ArticleRepository;
using NewsFusion.Infrastructure.Repository.ReporterRepository;
using NewsFusion.Infrastructure.Repository.UnitOfWork;

namespace NewsFusion.Infrastructure;

public static class InfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
    {
        services.AddScoped<IArticleRepository, ArticleRepository>();
        services.AddScoped<IReporterRepository, ReporterRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        return services;
    }
}
