using System.ComponentModel.DataAnnotations;

namespace WebApplication1.DTO
{
    public class PlaneDTO
    {
        [Required(ErrorMessage = "Модель літака не може бути порожньою")]
        public string Model { get; set; } = string.Empty;

        [Range(1, int.MaxValue,
            ErrorMessage = "Місткість має бути більшою за 0")]
        public int Capacity { get; set; }

        [Range(0, double.MaxValue,
            ErrorMessage = "Паливо не може бути від’ємним")]
        public double Fuel { get; set; }

        [Range(1, double.MaxValue,
            ErrorMessage = "Дальність польоту має бути більшою за 0")]
        public double Distance { get; set; }

        [Required(ErrorMessage = "Потрібно вказати виробника")]
        public long ManufacturerId { get; set; }
    }
}
