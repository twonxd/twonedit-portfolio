using Core.Entities;

namespace Entities.Entity
{
    /// <summary>Site sahibinin kişisel bilgileri (tek satır).</summary>
    public class Profile : EntityBase
    {
        public string FullName { get; set; }
        public string ShortName { get; set; }
        public string Initials { get; set; }
        public string LogoText { get; set; }
        public string JobTitle { get; set; }
        public string HeroText { get; set; }
        public string AboutText1 { get; set; }
        public string AboutText2 { get; set; }
        public string Quote { get; set; }
        public string Location { get; set; }
        public string Email { get; set; }
        public string LinkedInUrl { get; set; }
        public string InstagramUrl { get; set; }
        public string ShowreelUrl { get; set; }
        public int YearsOfExperience { get; set; }
        public int CompletedProjects { get; set; }
        public int HappyClients { get; set; }
        public bool IsAvailable { get; set; }
    }
}
