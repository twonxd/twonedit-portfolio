using Core.DataAccess.EntityFramework;
using DataProvider.Abstract;
using DataProvider.Concrete.Context;
using Entities.Entity;

namespace DataProvider.Concrete.EntityFramework
{
    public class EfContactMessageDAL : EfRepositoryBase<ContactMessage, PortfolioContext>, IContactMessageDAL
    {
    }
}
