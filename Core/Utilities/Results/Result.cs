using System.Collections.Generic;

namespace Core.Utilities.Results
{
    /// <summary>
    /// Servis metotlarının UI'ya döndürdüğü sonuç: başarılı mı, mesaj ve hata listesi.
    /// </summary>
    public interface IResult
    {
        bool Success { get; }

        string Message { get; }

        List<string> Errors { get; }
    }

    public class Result : IResult
    {
        public Result(bool success, string message = null, IEnumerable<string> errors = null)
        {
            Success = success;
            Message = message;
            Errors = errors == null ? new List<string>() : new List<string>(errors);
        }

        public bool Success { get; }

        public string Message { get; }

        public List<string> Errors { get; }
    }

    public class SuccessResult : Result
    {
        public SuccessResult(string message = null) : base(true, message)
        {
        }
    }

    public class ErrorResult : Result
    {
        public ErrorResult(string message, IEnumerable<string> errors = null) : base(false, message, errors)
        {
        }
    }
}
