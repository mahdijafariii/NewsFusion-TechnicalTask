using NewsFusion.Application.Mappers;
using NewsFusion.Infrastructure.Repository.ArticleRepository;
using NewsFusion.Infrastructure.Repository.ReporterRepository;
using NewsFusion.Infrastructure.Repository.UnitOfWork;

namespace NewsFusion.Application.Interfaces;

public interface IImportArticlesService
{
    Task ImportArticlesAsync(string csvFilePath);
}