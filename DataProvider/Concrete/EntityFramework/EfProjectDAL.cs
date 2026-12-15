using Core.DataAccess.EntityFramework;
using DataProvider.Abstract;
using DataProvider.Concrete.Context;
using Entities.Entity;

namespace DataProvider.Concrete.EntityFramework
{
    public class EfProjectDAL : EfRepositoryBase<Project, PortfolioContext>, IProjectDAL
    {
    }
}
