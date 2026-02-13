using System.ComponentModel.DataAnnotations.Schema;

namespace UserAPI.Domain.Entities
{
    public class User
    {
        public Guid Id { get; set; }
        public string Email { get; set; }

        public string PasswordHash { get; set; }


        public int RoleId { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [ForeignKey("RoleId")]
        public Roles Roles { get; set; }
    }
}
