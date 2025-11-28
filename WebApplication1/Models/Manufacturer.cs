using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class Manufacturer
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Назва виробника обов'язкова")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Назва має бути від 2 до 100 символів")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Країна обов'язкова")]
        [StringLength(100)]
        public string Country { get; set; } = string.Empty;

        [Range(1800, 2100, ErrorMessage = "Рік заснування має бути в діапазоні 1800–2100")]
        public int YearFounded { get; set; }
    }
}
