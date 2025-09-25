using FluentValidation;
using Microsoft.Extensions.Localization;
using NewsFusion.DTOs;
using NewsFusion.Presentation;
namespace NewsFusion.OutputValidators;

public class GetTopReportersRequestValidator 
    : AbstractValidator<GetTopReportersRequest>
{
    private readonly IStringLocalizer<OutputMessages> _localizer;

    public GetTopReportersRequestValidator(IStringLocalizer<OutputMessages> localizer)
    {
        _localizer = localizer;

        RuleFor(x => x.FromDate)
            .Must(date => date == null || date <= DateTime.UtcNow)
            .WithMessage(OutputMessages.DateFuture);

        RuleFor(x => x.Top)
            .InclusiveBetween(1, 20)
            .WithMessage(OutputMessages.TopLimit);
    }
}