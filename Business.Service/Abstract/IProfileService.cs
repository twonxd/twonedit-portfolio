using Core.Utilities.Results;
using Entities.DTO;

namespace Business.Service.Abstract
{
    public interface IProfileService : IBaseService<ProfileDTO>
    {
        /// <summary>Sitedeki tek profil kaydını getirir.</summary>
        IDataResult<ProfileDTO> GetProfile();
    }
}
