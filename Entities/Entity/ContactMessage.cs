using Core.Entities;

namespace Entities.Entity
{
    /// <summary>İletişim formundan gönderilen mesaj.</summary>
    public class ContactMessage : EntityBase
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Message { get; set; }
        public bool IsRead { get; set; }
    }
}
