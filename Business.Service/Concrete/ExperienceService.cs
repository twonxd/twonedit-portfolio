using Business.Service.Abstract;
using Business.Service.ValidationRules.FluentValidation;
using DataProvider.Abstract;
using DataProvider.Concrete.EntityFramework;
using Entities.DTO;
using Entities.Entity;
using System.Collections.Generic;
using System.Linq;

namespace Business.Service.Concrete
{
    public class ExperienceService : ServiceBase<Experience, ExperienceDTO>, IExperienceService
    {
        public ExperienceService() : this(new EfExperienceDAL())
        {
        }

        public ExperienceService(IExperienceDAL experienceDal) : base(experienceDal, new ExperienceValidator())
        {
        }

        protected override IEnumerable<Experience> Sort(IEnumerable<Experience> entities)
        {
            return entities.OrderBy(e => e.DisplayOrder).ThenBy(e => e.Id);
        }

        protected override ExperienceDTO ToDto(Experience e)
        {
            return new ExperienceDTO { Id = e.Id, Period = e.Period, Title = e.Title, Description = e.Description, DisplayOrder = e.DisplayOrder };
        }

        protected override void MapToEntity(ExperienceDTO dto, Experience e)
        {
            e.Period = dto.Period.Trim();
            e.Title = dto.Title.Trim();
            e.Description = dto.Description;
            e.DisplayOrder = dto.DisplayOrder;
        }

        protected override int GetId(ExperienceDTO dto)
        {
            return dto.Id;
        }
    }
}
