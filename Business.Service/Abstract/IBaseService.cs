using Core.Utilities.Results;
using System.Collections.Generic;

namespace Business.Service.Abstract
{
    /// <summary>
    /// Tüm servislerin ortak sözleşmesi. UI katmanı yalnızca DTO'larla konuşur,
    /// entity sınıflarını hiç görmez.
    /// </summary>
    public interface IBaseService<T> where T : class
    {
        IDataResult<List<T>> GetAll();

        IDataResult<T> GetById(int id);

        IResult Add(T dto);

        IResult Update(T dto);

        IResult Delete(int id);
    }
}
