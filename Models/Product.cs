using System.ComponentModel.DataAnnotations;

namespace RepoDemo.Api.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string? Name { get; set; }

        [Range(0.01, double.MaxValue)]
        public decimal Price { get; set; }
        
        public int Stock { get; set; }
    }
}