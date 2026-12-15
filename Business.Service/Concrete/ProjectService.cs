using Business.Service.Abstract;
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
    public class ProjectService : ServiceBase<Project, ProjectDTO>, IProjectService
    {
        public ProjectService() : this(new EfProjectDAL())
        {
        }

        public ProjectService(IProjectDAL projectDal) : base(projectDal, new ProjectValidator())
        {
        }

        public IDataResult<List<ProjectDTO>> GetFeatured(int count)
        {
            try
            {
                var list = Sort(Repository.GetAll(p => p.IsFeatured)).Take(count).Select(ToDto).ToList();
                return new SuccessDataResult<List<ProjectDTO>>(list);
            }
            catch (Exception ex)
            {
                return new ErrorDataResult<List<ProjectDTO>>(new List<ProjectDTO>(), DatabaseMessage(ex));
            }
        }

        protected override IEnumerable<Project> Sort(IEnumerable<Project> entities)
        {
            return entities.OrderBy(p => p.DisplayOrder).ThenByDescending(p => p.Year);
        }

        protected override ProjectDTO ToDto(Project p)
        {
            return new ProjectDTO
            {
                Id = p.Id,
                Title = p.Title,
                Subtitle = p.Subtitle,
                Description = p.Description,
                Year = p.Year,
                Category = p.Category,
                Label = p.Label,
                ArtTheme = p.ArtTheme,
                MockType = p.MockType,
                MockText = p.MockText,
                MockSubText = p.MockSubText,
                VideoUrl = p.VideoUrl,
                Duration = p.Duration,
                IsFeatured = p.IsFeatured,
                DisplayOrder = p.DisplayOrder
            };
        }

        protected override void MapToEntity(ProjectDTO dto, Project p)
        {
            p.Title = dto.Title.Trim();
            p.Subtitle = dto.Subtitle;
            p.Description = dto.Description;
            p.Year = dto.Year;
            p.Category = dto.Category;
            p.Label = dto.Label;
            p.ArtTheme = dto.ArtTheme;
            p.MockType = dto.MockType;
            p.MockText = dto.MockText;
            p.MockSubText = dto.MockSubText;
            p.VideoUrl = string.IsNullOrWhiteSpace(dto.VideoUrl) ? null : dto.VideoUrl.Trim();
            p.Duration = dto.Duration;
            p.IsFeatured = dto.IsFeatured;
            p.DisplayOrder = dto.DisplayOrder;
        }

        protected override int GetId(ProjectDTO dto)
        {
            return dto.Id;
        }
    }
}
