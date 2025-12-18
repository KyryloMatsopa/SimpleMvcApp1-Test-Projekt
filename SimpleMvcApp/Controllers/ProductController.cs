using Microsoft.AspNetCore.Mvc;
using SimpleMvcApp.Models;
using System.Linq;

namespace SimpleMvcApp.Controllers
{
    // Контролер для продуктів
    public class ProductController : Controller
    {
        private readonly AppDbContext _context;

        // Конструктор для ін'єкції контексту бази даних
        public ProductController(AppDbContext context)
        {
            _context = context;
        }

        // Дія для відображення списку продуктів
        public IActionResult Index()
        {
            // Отримуємо всі продукти з бази даних
            var products = _context.Products.ToList();
            return View(products);  // Повертаємо їх в представлення
        }

        // Дія для створення нового продукту (відображення форми)
        public IActionResult Create()
        {
            return View();  // Повертаємо порожнє представлення для створення продукту
        }

        // Дія для обробки форми створення нового продукту
        [HttpPost]
        [ValidateAntiForgeryToken]  // Додавання захисту від CSRF атак
        public IActionResult Create(Product product)
        {
            if (ModelState.IsValid)  // Перевіряємо, чи є помилки в моделі
            {
                _context.Products.Add(product);  // Додаємо новий продукт до бази даних
                _context.SaveChanges();  // Зберігаємо зміни в базі даних
                return RedirectToAction("Index");  // Перенаправляємо на сторінку з усіма продуктами
            }
            return View(product);  // Якщо є помилки, повертаємо на форму
        }
    }
}
