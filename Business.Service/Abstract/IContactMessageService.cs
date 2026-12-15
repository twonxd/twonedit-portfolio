using Core.Utilities.Results;
using Entities.DTO;

namespace Business.Service.Abstract
{
    public interface IContactMessageService : IBaseService<ContactMessageDTO>
    {
        IResult MarkAsRead(int id);
    }
}
