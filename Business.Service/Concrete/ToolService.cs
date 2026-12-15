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
    public class ToolService : ServiceBase<Tool, ToolDTO>, IToolService
    {
        public ToolService() : this(new EfToolDAL())
        {
        }

        public ToolService(IToolDAL toolDal) : base(toolDal, new ToolValidator())
        {
        }

        protected override IEnumerable<Tool> Sort(IEnumerable<Tool> entities)
        {
            return entities.OrderBy(t => t.DisplayOrder).ThenBy(t => t.Id);
        }

        protected override ToolDTO ToDto(Tool t)
        {
            return new ToolDTO { Id = t.Id, Name = t.Name, DisplayOrder = t.DisplayOrder };
        }

        protected override void MapToEntity(ToolDTO dto, Tool t)
        {
            t.Name = dto.Name.Trim();
            t.DisplayOrder = dto.DisplayOrder;
        }

        protected override int GetId(ToolDTO dto)
        {
            return dto.Id;
        }
    }
}
