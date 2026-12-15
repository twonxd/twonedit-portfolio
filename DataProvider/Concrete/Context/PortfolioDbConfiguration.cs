using System.Data.Entity;
using System.Data.Entity.SqlServer;

namespace DataProvider.Concrete.Context
{
    /// <summary>
    /// EF6 kod tabanlı yapılandırma: SQL Server sağlayıcısını tanıtır.
    /// Böylece Web.config içinde ayrıca &lt;entityFramework&gt; bölümü gerekmez.
    /// </summary>
    public class PortfolioDbConfiguration : DbConfiguration
    {
        public PortfolioDbConfiguration()
        {
            SetProviderServices(SqlProviderServices.ProviderInvariantName, SqlProviderServices.Instance);
        }
    }
}
