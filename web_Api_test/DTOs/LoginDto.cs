using System.ComponentModel.DataAnnotations;

namespace web_Api_test.DTOs
{
    public class LoginDto
    {
        [Required]

        public string UserName { get; set; }
        [Required]
        public string Password { get; set; }
    }

    public class RegisterDto
    {
        [Required]

        public string UserName { get; set; }

        [Required]
        public string Email { get; set; }
        [Required]
        public string Password { get; set; }
    }
}
