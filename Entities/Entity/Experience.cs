using Core.Entities;

namespace Entities.Entity
{
    /// <summary>Hakkımda sayfasındaki deneyim / eğitim zaman çizelgesi öğesi.</summary>
    public class Experience : EntityBase
    {
        public string Period { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int DisplayOrder { get; set; }
    }
}
