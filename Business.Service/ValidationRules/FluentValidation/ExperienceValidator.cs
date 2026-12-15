using Entities.DTO;
using FluentValidation;

namespace Business.Service.ValidationRules.FluentValidation
{
    public class ExperienceValidator : AbstractValidator<ExperienceDTO>
    {
        public ExperienceValidator()
        {
            RuleFor(e => e.Period).NotEmpty().MaximumLength(50).WithName("Dönem");
            RuleFor(e => e.Title).NotEmpty().MaximumLength(150).WithName("Başlık");
            RuleFor(e => e.Description).MaximumLength(500).WithName("Açıklama");
        }
    }
}
