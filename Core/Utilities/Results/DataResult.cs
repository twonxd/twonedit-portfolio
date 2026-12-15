namespace Core.Utilities.Results
{
    /// <summary>
    /// Veri de taşıyan sonuç (listeleme, tek kayıt getirme gibi işlemler için).
    /// </summary>
    public interface IDataResult<out T> : IResult
    {
        T Data { get; }
    }

    public class DataResult<T> : Result, IDataResult<T>
    {
        public DataResult(T data, bool success, string message = null) : base(success, message)
        {
            Data = data;
        }

        public T Data { get; }
    }

    public class SuccessDataResult<T> : DataResult<T>
    {
        public SuccessDataResult(T data, string message = null) : base(data, true, message)
        {
        }
    }

    public class ErrorDataResult<T> : DataResult<T>
    {
        public ErrorDataResult(T data, string message) : base(data, false, message)
        {
        }
    }
}
