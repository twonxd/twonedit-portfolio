using FluentValidation;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Core.CrossCuttingConcerns.Validation
{
    /// <summary>
    /// FluentValidation doğrulayıcısını çalıştırıp hata mesajlarını liste olarak döndürür.
    /// Liste boşsa nesne geçerlidir.
    /// </summary>
    public static class ValidationTool
    {
        static ValidationTool()
        {
            // FluentValidation'ın hazır hata mesajları Türkçe gelsin.
            ValidatorOptions.Global.LanguageManager.Culture = new CultureInfo("tr");
        }

        public static List<string> Validate<T>(IValidator<T> validator, T instance)
        {
            var result = validator.Validate(instance);
            return result.Errors.Select(e => e.ErrorMessage).ToList();
        }
    }
}
