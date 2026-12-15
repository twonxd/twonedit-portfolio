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
    public class SkillService : ServiceBase<Skill, SkillDTO>, ISkillService
    {
        public SkillService() : this(new EfSkillDAL())
        {
        }

        public SkillService(ISkillDAL skillDal) : base(skillDal, new SkillValidator())
        {
        }

        protected override IEnumerable<Skill> Sort(IEnumerable<Skill> entities)
        {
            return entities.OrderBy(s => s.DisplayOrder).ThenBy(s => s.Id);
        }

        protected override SkillDTO ToDto(Skill s)
        {
            return new SkillDTO { Id = s.Id, Name = s.Name, Description = s.Description, Level = s.Level, DisplayOrder = s.DisplayOrder };
        }

        protected override void MapToEntity(SkillDTO dto, Skill s)
        {
            s.Name = dto.Name.Trim();
            s.Description = dto.Description;
            s.Level = dto.Level;
            s.DisplayOrder = dto.DisplayOrder;
        }

        protected override int GetId(SkillDTO dto)
        {
            return dto.Id;
        }
    }
}
