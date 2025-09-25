using FluentValidation;
using NewsFusion.DTOs;
using NewsFusion.Presentation;

public class GetArticlesByCountryAndDateRequestValidator 
    : AbstractValidator<GetArticlesByCountryAndDateRequest>
{
    public GetArticlesByCountryAndDateRequestValidator()
    {
        RuleFor(x => x.Country)
            .NotEmpty().WithMessage(OutputMessages.CountryRequired)
            .MaximumLength(30).WithMessage(OutputMessages.CountryMaxLength);

        RuleFor(x => x.Date)
            .Must(date => date == null || date <= DateTime.UtcNow)
            .WithMessage(OutputMessages.DateFuture);

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 30)
            .WithMessage(OutputMessages.PageSizeRange);
        
        RuleFor(x => x.PageNumber)
            .GreaterThanOrEqualTo(1)
            .WithMessage(OutputMessages.PageNumberRange);
    }
}