using System.ComponentModel.DataAnnotations;

namespace Ecomm.Models.Dtos
{
    public class Userdto
    {
        [Required, MaxLength(100)]
        public string FirstName { get; set; } = "";

        [Required,MaxLength(100)]
        public string LastName { get; set; } = "";

        [Required,EmailAddress, MaxLength(100)]
        public string Email { get; set; } = "";

        [MaxLength(10)]
        public string? Phone { get; set; }

        [MaxLength(100)]
        public string Address { get; set; } = "";

        [Required, MinLength(8)]
        public string Password { get; set; } = "";
    }
}
