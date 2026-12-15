using Core.Entities;

namespace Entities.Entity
{
    /// <summary>"Araç kutum" bölümündeki araç etiketi.</summary>
    public class Tool : EntityBase
    {
        public string Name { get; set; }
        public int DisplayOrder { get; set; }
    }
}
