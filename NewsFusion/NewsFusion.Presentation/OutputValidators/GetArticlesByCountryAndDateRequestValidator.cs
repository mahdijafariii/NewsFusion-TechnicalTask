
using FluentValidation;
using Microsoft.Extensions.Localization;
using NewsFusion.Application.Resources;
using NewsFusion.DTOs;

public class GetArticlesByCountryAndDateRequestValidator 
    : AbstractValidator<GetArticlesByCountryAndDateRequest>
{
    private readonly IStringLocalizer<OutputMessages> _localizer;
    
    public GetArticlesByCountryAndDateRequestValidator(IStringLocalizer<OutputMessages> localizer)
    {
        _localizer = localizer;
        RuleFor(x => x.Country)
            .NotEmpty().WithMessage(_localizer["CountryRequired"].Value)
            .MaximumLength(30).WithMessage(_localizer["CountryMaxLength"].Value);

        RuleFor(x => x.Date)
            .Must(date => date == null || date <= DateTime.UtcNow)
            .WithMessage(_localizer["CountryMaxLength"].Value);

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 30)
            .WithMessage(_localizer["PageSizeRange"].Value);
    }
}
