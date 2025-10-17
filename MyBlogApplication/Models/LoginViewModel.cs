using System.ComponentModel.DataAnnotations;

namespace MyBlogApplication.Models
{
    public class LoginViewModel
    {

        [Required]
        public string Email { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }

    }
}

