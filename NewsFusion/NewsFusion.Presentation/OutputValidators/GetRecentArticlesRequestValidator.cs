using FluentValidation;
using Microsoft.Extensions.Localization;
using NewsFusion.DTOs;
using NewsFusion.Presentation;
namespace NewsFusion.OutputValidators;

public class GetRecentArticlesRequestValidator 
    : AbstractValidator<GetRecentArticlesRequest>
{
    private readonly IStringLocalizer<OutputMessages> _localizer;

    public GetRecentArticlesRequestValidator(IStringLocalizer<OutputMessages> localizer)
    {
        _localizer = localizer;

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 30)
            .WithMessage(OutputMessages.PageSizeRange);
        
        RuleFor(x => x.PageNumber)
            .GreaterThanOrEqualTo(1)
            .WithMessage(OutputMessages.PageNumberRange);
    }
}