using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class Plane
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Модель літака не може бути порожньою")]
        public string Model { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Місткість має бути більшою за 0")]
        public int Capacity { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Паливо не може бути від’ємним")]
        public double Fuel { get; set; }

        [Range(1, double.MaxValue, ErrorMessage = "Дальність польоту має бути більшою за 0")]
        public double Distance { get; set; }

        [Required(ErrorMessage = "Потрібно вказати виробника")]
        public int ManufacturerId { get; set; }

        // навігаційна властивість (не обов'язкова для моделі, але зручно)
        public Manufacturer? Manufacturer { get; set; }
    }
}
