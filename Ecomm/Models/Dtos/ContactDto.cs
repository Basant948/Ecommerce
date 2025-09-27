using System.ComponentModel.DataAnnotations;

namespace Ecomm.Models.Dtos
{
    public class ContactDto
    {
        [Required, MaxLength(100)]
        public string FirstName { get; set; } = "";
        [Required, MaxLength(100)]
        public string LastName { get; set; } = "";
        [Required, MaxLength(100)]
        public string Email { get; set; } = "";
        [ MaxLength(10)]
        public string Phone { get; set; } = "";
        [Required]
        public int SubjectId { get; set; }
        [Required, MaxLength(4000)]
        public string Message { get; set; } = "";
    }
}
