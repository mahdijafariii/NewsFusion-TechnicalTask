using FluentValidation;
using NewsFusion.DTOs;
using NewsFusion.Presentation;

public class GetArticlesOrderedByDateRequestValidator 
    : AbstractValidator<GetArticlesOrderedByDateRequest>
{
    public GetArticlesOrderedByDateRequestValidator()
    {
        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 30)
            .WithMessage(OutputMessages.PageSizeRange);
        
        RuleFor(x => x.PageNumber)
            .GreaterThanOrEqualTo(1)
            .WithMessage(OutputMessages.PageNumberRange);
    }
}