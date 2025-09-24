using FluentValidation;
using Microsoft.Extensions.Localization;
using NewsFusion.Application.Resources;
using NewsFusion.DTOs;

public class GetArticlesOrderedByDateRequestValidator 
    : AbstractValidator<GetArticlesOrderedByDateRequest>
{
    private readonly IStringLocalizer<OutputMessages> _localizer;

    public GetArticlesOrderedByDateRequestValidator(IStringLocalizer<OutputMessages> localizer)
    {
        _localizer = localizer;

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 30)
            .WithMessage(_localizer["PageSizeRange"].Value);
    }
}