using NewsFusion.Application.Interfaces;
using NewsFusion.Application.Interfaces.Cache;
using NewsFusion.Application.Mappers;
using NewsFusion.CrossCutting.Logger;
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
    private readonly ICacheService _cacheService;
    private readonly IAppLogger<ImportArticlesService> _logger;


    public ImportArticlesService(
        ICsvReaderService csvReader,
        ICsvToArticleMapper mapper,
        IReporterRepository reporterRepo,
        IArticleRepository articleRepo, IUnitOfWork unitOfWork, ICacheService cacheService, IAppLogger<ImportArticlesService> logger)
    {
        _csvReader = csvReader;
        _mapper = mapper;
        _reporterRepo = reporterRepo;
        _articleRepo = articleRepo;
        _unitOfWork = unitOfWork;
        _cacheService = cacheService;
        _logger = logger;
    }

    public async Task ImportArticlesAsync(Stream csvStream)
    {
        await _cacheService.ClearAllCache();
        var records = await _csvReader.ReadCsvAsync(csvStream);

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