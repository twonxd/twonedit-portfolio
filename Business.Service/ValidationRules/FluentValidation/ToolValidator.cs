using Entities.DTO;
using FluentValidation;

namespace Business.Service.ValidationRules.FluentValidation
{
    public class ToolValidator : AbstractValidator<ToolDTO>
    {
        public ToolValidator()
        {
            RuleFor(t => t.Name).NotEmpty().MaximumLength(50).WithName("Araç adı");
            RuleFor(t => t.DisplayOrder).GreaterThanOrEqualTo(0).WithName("Sıra");
        }
    }
}
