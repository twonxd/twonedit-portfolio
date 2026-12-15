using System;

namespace Core.Entities
{
    /// <summary>
    /// Tüm tabloların ortak alanları: birincil anahtar ve tarih bilgileri.
    /// </summary>
    public abstract class EntityBase : IEntity
    {
        public int Id { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public DateTime? UpdatedDate { get; set; }
    }
}
