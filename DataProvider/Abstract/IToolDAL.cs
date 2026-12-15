using Core.DataAccess.EntityFramework.Abstract;
using Entities.Entity;

namespace DataProvider.Abstract
{
    public interface IToolDAL : IEntityRepository<Tool>
    {
    }
}
