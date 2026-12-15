using Core.Entities;

namespace Entities.Entity
{
    /// <summary>Yetenekler sayfasındaki yüzdeli yetenek satırı.</summary>
    public class Skill : EntityBase
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public int Level { get; set; }
        public int DisplayOrder { get; set; }
    }
}
