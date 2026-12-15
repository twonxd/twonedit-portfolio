using Business.Service.Abstract;
using Business.Service.Constants;
using Business.Service.ValidationRules.FluentValidation;
using Core.Utilities.Results;
using DataProvider.Abstract;
using DataProvider.Concrete.EntityFramework;
using Entities.DTO;
using Entities.Entity;
using System;
using System.Linq;

namespace Business.Service.Concrete
{
    public class ProfileService : ServiceBase<Profile, ProfileDTO>, IProfileService
    {
        public ProfileService() : this(new EfProfileDAL())
        {
        }

        public ProfileService(IProfileDAL profileDal) : base(profileDal, new ProfileValidator())
        {
        }

        public IDataResult<ProfileDTO> GetProfile()
        {
            try
            {
                var entity = Repository.GetAll().OrderBy(p => p.Id).FirstOrDefault();
                return entity == null
                    ? (IDataResult<ProfileDTO>)new ErrorDataResult<ProfileDTO>(null, Messages.NotFound)
                    : new SuccessDataResult<ProfileDTO>(ToDto(entity));
            }
            catch (Exception ex)
            {
                return new ErrorDataResult<ProfileDTO>(null, DatabaseMessage(ex));
            }
        }

        protected override ProfileDTO ToDto(Profile p)
        {
            return new ProfileDTO
            {
                Id = p.Id,
                FullName = p.FullName,
                ShortName = p.ShortName,
                Initials = p.Initials,
                LogoText = p.LogoText,
                JobTitle = p.JobTitle,
                HeroText = p.HeroText,
                AboutText1 = p.AboutText1,
                AboutText2 = p.AboutText2,
                Quote = p.Quote,
                Location = p.Location,
                Email = p.Email,
                LinkedInUrl = p.LinkedInUrl,
                InstagramUrl = p.InstagramUrl,
                ShowreelUrl = p.ShowreelUrl,
                YearsOfExperience = p.YearsOfExperience,
                CompletedProjects = p.CompletedProjects,
                HappyClients = p.HappyClients,
                IsAvailable = p.IsAvailable
            };
        }

        protected override void MapToEntity(ProfileDTO dto, Profile p)
        {
            p.FullName = dto.FullName.Trim();
            p.ShortName = dto.ShortName;
            p.Initials = dto.Initials;
            p.LogoText = dto.LogoText;
            p.JobTitle = dto.JobTitle;
            p.HeroText = dto.HeroText;
            p.AboutText1 = dto.AboutText1;
            p.AboutText2 = dto.AboutText2;
            p.Quote = dto.Quote;
            p.Location = dto.Location;
            p.Email = dto.Email.Trim();
            p.LinkedInUrl = dto.LinkedInUrl;
            p.InstagramUrl = dto.InstagramUrl;
            p.ShowreelUrl = string.IsNullOrWhiteSpace(dto.ShowreelUrl) ? null : dto.ShowreelUrl.Trim();
            p.YearsOfExperience = dto.YearsOfExperience;
            p.CompletedProjects = dto.CompletedProjects;
            p.HappyClients = dto.HappyClients;
            p.IsAvailable = dto.IsAvailable;
        }

        protected override int GetId(ProfileDTO dto)
        {
            return dto.Id;
        }
    }
}
