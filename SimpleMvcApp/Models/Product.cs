using System.ComponentModel.DataAnnotations;  // Додаємо простір імен для атрибутів

namespace SimpleMvcApp.Models
{
    public class Product
    {
        public int Id { get; set; }  // Унікальний ідентифікатор продукту

        [Required]  // Властивість Name обов'язкова
        [StringLength(100)]  // Максимальна довжина назви продукту
        public string Name { get; set; }  // Назва продукту

        [Range(0, double.MaxValue, ErrorMessage = "Ціна повинна бути більшою за 0.")]
        public decimal Price { get; set; }  // Ціна продукту

        // Додамо конструктор для ініціалізації властивостей
        public Product(string name, decimal price)
        {
            Name = name ?? throw new ArgumentNullException(nameof(name));  // Забезпечуємо, що Name не null
            Price = price;
        }

        // Пустий конструктор для Entity Framework
        public Product() { }
    }
}
