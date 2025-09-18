using System.ComponentModel.DataAnnotations;

namespace e.authapi.Models.Entities
{
    public class User : BaseEntity
    {
        [Key]
        public Guid UserUID { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        public string UserName { get; set; }
        [Required]
        public string Password { get; set; }
    }
}