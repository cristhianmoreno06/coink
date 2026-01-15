using Coink.Contracts;
using FluentValidation;

namespace Coink.Validation;

public sealed class CreateUserRequestValidator : AbstractValidator<CreateUserRequest>
{
    public CreateUserRequestValidator()
    {
        RuleFor(x => x.FullName).NotEmpty().MinimumLength(3).MaximumLength(200);
        RuleFor(x => x.Phone).NotEmpty().Matches(@"^\d{7,10}$");
        RuleFor(x => x.Address).NotEmpty().MinimumLength(5).MaximumLength(250);

        RuleFor(x => x.CountryId).GreaterThan(0);
        RuleFor(x => x.DepartmentId).GreaterThan(0);
        RuleFor(x => x.MunicipalityId).GreaterThan(0);
    }
}