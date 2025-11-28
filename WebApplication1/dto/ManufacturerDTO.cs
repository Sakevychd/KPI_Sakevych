using System.ComponentModel.DataAnnotations;

namespace WebApplication1.DTO
{
    public class ManufacturerDTO
    {
        [Required(ErrorMessage = "Назва виробника не може бути порожньою")]
        [StringLength(100, MinimumLength = 2,
            ErrorMessage = "Назва має бути від 2 до 100 символів")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Країна не може бути порожньою")]
        public string Country { get; set; } = string.Empty;

        [Range(1800, 2100,
            ErrorMessage = "Рік заснування має бути в діапазоні від 1800 до 2100")]
        public int YearFounded { get; set; }
    }
}
