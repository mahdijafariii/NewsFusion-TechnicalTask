using NewsFusion.Application.Interfaces;
using NewsFusion.Application.Mappers;
using NewsFusion.Infrastructure.Repository.ArticleRepository;
using NewsFusion.Infrastructure.Repository.ReporterRepository;
using NewsFusion.Infrastructure.Repository.UnitOfWork;

namespace NewsFusion.Application.Services;

public class ImportArticlesService : IImportArticlesService
{
    private readonly ICsvReaderService _csvReader;
    private readonly ICsvToArticleMapper _mapper;
    private readonly IReporterRepository _reporterRepo;
    private readonly IArticleRepository _articleRepo;
    private readonly IUnitOfWork _unitOfWork;

    public ImportArticlesService(
        ICsvReaderService csvReader,
        ICsvToArticleMapper mapper,
        IReporterRepository reporterRepo,
        IArticleRepository articleRepo)
    {
        _csvReader = csvReader;
        _mapper = mapper;
        _reporterRepo = reporterRepo;
        _articleRepo = articleRepo;
    }

    public async Task ImportArticlesAsync(string csvFilePath)
    {
        var records = await _csvReader.ReadCsvAsync(csvFilePath);

        foreach (var record in records)
        {
            var (article, reporter) = _mapper.Map(record);

            var existingReporter = await _reporterRepo.GetByFullNameAsync(reporter.FirstName!, reporter.LastName!);
            if (existingReporter != null)
            {
                article.Reporter = existingReporter;
            }
            else
            {
                await _reporterRepo.AddAsync(reporter);
                article.Reporter = reporter;
            }

            await _articleRepo.AddAsync(article);
        }

        await _unitOfWork.SaveChangesAsync(); 
    }
}