using Business.Service.Abstract;
using Business.Service.Constants;
using Core.CrossCuttingConcerns.Validation;
using Core.DataAccess.EntityFramework.Abstract;
using Core.Entities;
using Core.Utilities.Results;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Business.Service.Concrete
{
    /// <summary>
    /// Servislerin ortak gövdesi: doğrulama (FluentValidation), DTO &lt;-&gt; Entity dönüşümü
    /// ve hata yönetimi burada bir kez yazılır. Alt sınıflar yalnızca eşlemeyi tanımlar.
    /// </summary>
    public abstract class ServiceBase<TEntity, TDto> : IBaseService<TDto>
        where TEntity : EntityBase, new()
        where TDto : class
    {
        protected readonly IEntityRepository<TEntity> Repository;
        private readonly IValidator<TDto> _validator;

        protected ServiceBase(IEntityRepository<TEntity> repository, IValidator<TDto> validator)
        {
            Repository = repository;
            _validator = validator;
        }

        /// <summary>Entity'yi UI'ya gidecek DTO'ya çevirir.</summary>
        protected abstract TDto ToDto(TEntity entity);

        /// <summary>DTO'daki değerleri entity'ye aktarır (ekleme ve güncellemede).</summary>
        protected abstract void MapToEntity(TDto dto, TEntity entity);

        protected abstract int GetId(TDto dto);

        /// <summary>Listeleme sırası; varsayılan Id sırası.</summary>
        protected virtual IEnumerable<TEntity> Sort(IEnumerable<TEntity> entities)
        {
            return entities.OrderBy(e => e.Id);
        }

        public virtual IDataResult<List<TDto>> GetAll()
        {
            try
            {
                var list = Sort(Repository.GetAll()).Select(ToDto).ToList();
                return new SuccessDataResult<List<TDto>>(list, Messages.Listed);
            }
            catch (Exception ex)
            {
                return new ErrorDataResult<List<TDto>>(new List<TDto>(), DatabaseMessage(ex));
            }
        }

        public virtual IDataResult<TDto> GetById(int id)
        {
            try
            {
                var entity = Repository.Get(e => e.Id == id);
                return entity == null
                    ? (IDataResult<TDto>)new ErrorDataResult<TDto>(null, Messages.NotFound)
                    : new SuccessDataResult<TDto>(ToDto(entity));
            }
            catch (Exception ex)
            {
                return new ErrorDataResult<TDto>(null, DatabaseMessage(ex));
            }
        }

        public virtual IResult Add(TDto dto)
        {
            var errors = ValidationTool.Validate(_validator, dto);
            if (errors.Count > 0)
            {
                return new ErrorResult(Messages.ValidationError, errors);
            }

            try
            {
                var entity = new TEntity();
                MapToEntity(dto, entity);
                entity.CreatedDate = DateTime.Now;
                Repository.Add(entity);
                return new SuccessResult(Messages.Added);
            }
            catch (Exception ex)
            {
                return new ErrorResult(DatabaseMessage(ex));
            }
        }

        public virtual IResult Update(TDto dto)
        {
            var errors = ValidationTool.Validate(_validator, dto);
            if (errors.Count > 0)
            {
                return new ErrorResult(Messages.ValidationError, errors);
            }

            try
            {
                int id = GetId(dto);
                var entity = Repository.Get(e => e.Id == id);
                if (entity == null)
                {
                    return new ErrorResult(Messages.NotFound);
                }

                MapToEntity(dto, entity);
                entity.UpdatedDate = DateTime.Now;
                Repository.Update(entity);
                return new SuccessResult(Messages.Updated);
            }
            catch (Exception ex)
            {
                return new ErrorResult(DatabaseMessage(ex));
            }
        }

        public virtual IResult Delete(int id)
        {
            try
            {
                var entity = Repository.Get(e => e.Id == id);
                if (entity == null)
                {
                    return new ErrorResult(Messages.NotFound);
                }

                Repository.Delete(entity);
                return new SuccessResult(Messages.Deleted);
            }
            catch (Exception ex)
            {
                return new ErrorResult(DatabaseMessage(ex));
            }
        }

        protected static string DatabaseMessage(Exception ex)
        {
            return Messages.DatabaseError + " (" + ex.GetBaseException().Message + ")";
        }
    }
}
