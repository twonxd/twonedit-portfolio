using Business.Service.Abstract;
using Business.Service.Constants;
using Business.Service.ValidationRules.FluentValidation;
using Core.Utilities.Results;
using DataProvider.Abstract;
using DataProvider.Concrete.EntityFramework;
using Entities.DTO;
using Entities.Entity;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Business.Service.Concrete
{
    public class ContactMessageService : ServiceBase<ContactMessage, ContactMessageDTO>, IContactMessageService
    {
        public ContactMessageService() : this(new EfContactMessageDAL())
        {
        }

        public ContactMessageService(IContactMessageDAL messageDal) : base(messageDal, new ContactMessageValidator())
        {
        }

        public override IResult Add(ContactMessageDTO dto)
        {
            dto.IsRead = false;
            var result = base.Add(dto);
            return result.Success ? new SuccessResult(Messages.MessageSent) : result;
        }

        public IResult MarkAsRead(int id)
        {
            try
            {
                var entity = Repository.Get(m => m.Id == id);
                if (entity == null)
                {
                    return new ErrorResult(Messages.NotFound);
                }

                entity.IsRead = true;
                entity.UpdatedDate = DateTime.Now;
                Repository.Update(entity);
                return new SuccessResult(Messages.MessageMarkedAsRead);
            }
            catch (Exception ex)
            {
                return new ErrorResult(DatabaseMessage(ex));
            }
        }

        protected override IEnumerable<ContactMessage> Sort(IEnumerable<ContactMessage> entities)
        {
            return entities.OrderBy(m => m.IsRead).ThenByDescending(m => m.CreatedDate);
        }

        protected override ContactMessageDTO ToDto(ContactMessage m)
        {
            return new ContactMessageDTO { Id = m.Id, FullName = m.FullName, Email = m.Email, Message = m.Message, IsRead = m.IsRead, CreatedDate = m.CreatedDate };
        }

        protected override void MapToEntity(ContactMessageDTO dto, ContactMessage m)
        {
            m.FullName = dto.FullName.Trim();
            m.Email = dto.Email.Trim();
            m.Message = dto.Message.Trim();
            m.IsRead = dto.IsRead;
        }

        protected override int GetId(ContactMessageDTO dto)
        {
            return dto.Id;
        }
    }
}
