using Entities.DTO;
using FluentValidation;

namespace Business.Service.ValidationRules.FluentValidation
{
    public class SkillValidator : AbstractValidator<SkillDTO>
    {
        public SkillValidator()
        {
            RuleFor(s => s.Name).NotEmpty().MaximumLength(100).WithName("Yetenek adı");
            RuleFor(s => s.Description).MaximumLength(300).WithName("Açıklama");
            RuleFor(s => s.Level).InclusiveBetween(0, 100).WithName("Seviye (%)");
            RuleFor(s => s.DisplayOrder).GreaterThanOrEqualTo(0).WithName("Sıra");
        }
    }
}
