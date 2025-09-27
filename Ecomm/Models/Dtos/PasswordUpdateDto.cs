using System.ComponentModel.DataAnnotations;

namespace Ecomm.Models.Dtos
{
        public class PasswordUpdateDto
        {
            [Required, MinLength(8)]
            public string CurrentPassword { get; set; } = "";

            [Required, MinLength(8)]
            public string NewPassword { get; set; } = "";
        }
}
