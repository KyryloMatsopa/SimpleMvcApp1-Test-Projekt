using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SimpleMvcApp.Controllers;
using SimpleMvcApp.Models;
using Xunit;


namespace SimpleMvcApp.Tests
{
    public class ProductControllerTests
    {
        private readonly ProductController _controller;
        private readonly AppDbContext _context;

        public ProductControllerTests()
        {
            // Використовуємо In-Memory Database для тестів
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: "TestDatabase")
                .Options;

            _context = new AppDbContext(options);
            _controller = new ProductController(_context);
        }

        // Тест для Index Action
        [Fact]
        public void Index_ReturnsAViewResult_WithAListOfProducts()
        {
            // Arrange
            _context.Products.Add(new Product { Name = "Test Product", Price = 10.99m });
            _context.SaveChanges();

            // Act
            var result = _controller.Index();

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsAssignableFrom<IQueryable<Product>>(viewResult.Model);
            Assert.Single(model);  // Перевіряємо, що є лише один продукт
        }

        // Тест для Create (POST)
        [Fact]
        public void Create_Post_ReturnsRedirectToActionResult_WhenProductIsV_
