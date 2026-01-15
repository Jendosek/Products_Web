using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Products_Web.Pages;

public class ProductsModel : PageModel
{
    public enum ProductCategory
    {
        Electronics,
        Food,
        Clothing,
        Books
    }

    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public bool IsAvailable { get; set; }
        public bool IsDiscounted { get; set; }
        public DateTime CreatedDate { get; set; }
        public ProductCategory Category { get; set; }
    }

    public List<Product> ProductList { get; set; } = new();

    public void OnGet()
    {
        ProductList = new List<Product>
        {
            new Product
            {
                Id = 1,
                Name = "MacBook Air M2",
                Price = 1200.00m,
                Quantity = 5,
                IsAvailable = true,
                IsDiscounted = false,
                CreatedDate = DateTime.Now.AddMonths(-2),
                Category = ProductCategory.Electronics
            },
            new Product
            {
                Id = 2,
                Name = "Футболка бавовняна",
                Price = 15.50m,
                Quantity = 100,
                IsAvailable = true,
                IsDiscounted = true,
                CreatedDate = DateTime.Now.AddDays(-10),
                Category = ProductCategory.Clothing
            },
            new Product
            {
                Id = 3,
                Name = "Органічне яблуко (1 кг)",
                Price = 2.00m,
                Quantity = 0, // Немає в наявності
                IsAvailable = false,
                IsDiscounted = false,
                CreatedDate = DateTime.Now.AddDays(-1),
                Category = ProductCategory.Food
            },
            new Product
            {
                Id = 4,
                Name = "Кобзар (Т. Шевченко)",
                Price = 10.00m,
                Quantity = 20,
                IsAvailable = true,
                IsDiscounted = true,
                CreatedDate = new DateTime(2023, 5, 20),
                Category = ProductCategory.Books
            },
            new Product
            {
                Id = 5,
                Name = "Навушники Sony",
                Price = 150.00m,
                Quantity = 12,
                IsAvailable = true,
                IsDiscounted = false,
                CreatedDate = DateTime.Now.AddMonths(-1),
                Category = ProductCategory.Electronics
            }
        };
    }
}