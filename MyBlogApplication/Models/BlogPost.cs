using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;

namespace MyBlogApplication.Models
{
    public class BlogPost
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Başlık zorunlu!")]
        [StringLength(100, ErrorMessage = "Başlık en fazla 100 karakter olabilir!")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Başlık Zorunlu!")]
        [MinLength(10, ErrorMessage = "İçerik 10 karakterden fazla olmalı!")]
        public string Content { get; set; }

        [Required(ErrorMessage = "Blog yayınlama zamanı zorunlu!")]
        [DataType(DataType.Date)]
        [CustomValidation(typeof(BlogPost), nameof(ValidatePublishedDate))]
        public DateTime PublishedDate { get; set; } = DateTime.UtcNow;

        //Foreign Key
        public int UserId { get; set; }
        public User User { get; set; }
        public ICollection<Comments> Comments { get; set; }
    

        // Özel doğrulama metodu
    public static ValidationResult ValidatePublishedDate(DateTime PublishedDate, ValidationContext context)
        {
            if (PublishedDate > DateTime.UtcNow)
            {
                return new ValidationResult("Yayınlanma tarihi gelecekte olamaz!");
            }
            return ValidationResult.Success;
        }
    } 
}
