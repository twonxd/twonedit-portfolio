using Entities.DTO;
using FluentValidation;

namespace Business.Service.ValidationRules.FluentValidation
{
    public class ProfileValidator : AbstractValidator<ProfileDTO>
    {
        public ProfileValidator()
        {
            RuleFor(p => p.FullName).NotEmpty().MaximumLength(100).WithName("Ad soyad");
            RuleFor(p => p.Email).NotEmpty().EmailAddress().MaximumLength(150).WithName("E-posta");
            RuleFor(p => p.Initials).MaximumLength(5).WithName("Baş harfler");
            RuleFor(p => p.LogoText).MaximumLength(10).WithName("Logo yazısı");
            RuleFor(p => p.JobTitle).MaximumLength(60).WithName("Ünvan");
            RuleFor(p => p.HeroText).MaximumLength(500).WithName("Giriş yazısı");
            RuleFor(p => p.Quote).MaximumLength(300).WithName("Alıntı");
            RuleFor(p => p.ShowreelUrl).MaximumLength(250).Must(ProjectValidator.BeHttpUrl)
                .When(p => !string.IsNullOrWhiteSpace(p.ShowreelUrl))
                .WithMessage("Showreel bağlantısı http:// veya https:// ile başlamalıdır.");
            RuleFor(p => p.YearsOfExperience).GreaterThanOrEqualTo(0).WithName("Deneyim yılı");
            RuleFor(p => p.CompletedProjects).GreaterThanOrEqualTo(0).WithName("Proje sayısı");
            RuleFor(p => p.HappyClients).GreaterThanOrEqualTo(0).WithName("Müşteri sayısı");
        }
    }
}
