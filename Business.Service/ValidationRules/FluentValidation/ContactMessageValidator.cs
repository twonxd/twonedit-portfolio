using Entities.DTO;
using FluentValidation;

namespace Business.Service.ValidationRules.FluentValidation
{
    public class ContactMessageValidator : AbstractValidator<ContactMessageDTO>
    {
        public ContactMessageValidator()
        {
            RuleFor(m => m.FullName).NotEmpty().MinimumLength(3).MaximumLength(100).WithName("Ad soyad");
            RuleFor(m => m.Email).NotEmpty().EmailAddress().MaximumLength(150).WithName("E-posta");
            RuleFor(m => m.Message).NotEmpty().MinimumLength(10).MaximumLength(2000).WithName("Mesaj");
        }
    }
}
