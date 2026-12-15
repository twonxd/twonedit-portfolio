using Core.Utilities.Results;
using Entities.DTO;
using System.Collections.Generic;

namespace Business.Service.Abstract
{
    public interface IProjectService : IBaseService<ProjectDTO>
    {
        IDataResult<List<ProjectDTO>> GetFeatured(int count);
    }
}
