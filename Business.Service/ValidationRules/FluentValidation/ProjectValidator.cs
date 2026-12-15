using Business.Service.Constants;
using Entities.DTO;
using FluentValidation;
using System;

namespace Business.Service.ValidationRules.FluentValidation
{
    public class ProjectValidator : AbstractValidator<ProjectDTO>
    {
        public ProjectValidator()
        {
            RuleFor(p => p.Title).NotEmpty().MaximumLength(100).WithName("Proje adı");
            RuleFor(p => p.Subtitle).MaximumLength(150).WithName("Alt başlık");
            RuleFor(p => p.Label).MaximumLength(50).WithName("Kart etiketi");
            RuleFor(p => p.Year).InclusiveBetween(2000, 2100).WithName("Yıl");
            RuleFor(p => p.Category).Must(c => c != null && ProjectOptions.Categories.ContainsKey(c))
                .WithMessage("Geçerli bir kategori seçin.");
            RuleFor(p => p.ArtTheme).Must(t => t != null && ProjectOptions.ArtThemes.ContainsKey(t))
                .WithMessage("Geçerli bir kart rengi seçin.");
            RuleFor(p => p.MockType).Must(t => t != null && ProjectOptions.MockTypes.ContainsKey(t))
                .WithMessage("Geçerli bir kart çizimi seçin.");
            RuleFor(p => p.MockText).NotEmpty().MaximumLength(100).WithName("Kart yazısı");
            RuleFor(p => p.MockSubText).MaximumLength(100).WithName("Kart alt yazısı");
            RuleFor(p => p.VideoUrl).MaximumLength(250).Must(BeHttpUrl)
                .When(p => !string.IsNullOrWhiteSpace(p.VideoUrl))
                .WithMessage("Video bağlantısı http:// veya https:// ile başlayan geçerli bir adres olmalıdır.");
            RuleFor(p => p.Duration).Matches(@"^\d{1,2}:\d{2}(:\d{2})?$")
                .When(p => !string.IsNullOrWhiteSpace(p.Duration))
                .WithMessage("Süre 02:30 veya 1:02:30 biçiminde olmalıdır.");
            RuleFor(p => p.DisplayOrder).GreaterThanOrEqualTo(0).WithName("Sıra");
        }

        internal static bool BeHttpUrl(string url)
        {
            Uri uri;
            return Uri.TryCreate(url.Trim(), UriKind.Absolute, out uri)
                   && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
        }
    }
}
