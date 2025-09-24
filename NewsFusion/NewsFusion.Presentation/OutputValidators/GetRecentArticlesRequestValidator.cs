using FluentValidation;
using Microsoft.Extensions.Localization;
using NewsFusion.Application.Resources;
using NewsFusion.DTOs;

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
            .WithMessage(_localizer["PageSizeRange"].Value);
    }
}