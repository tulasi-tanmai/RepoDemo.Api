//This controller manages the product-related API endpoints like CRUD operations
// It is used to interact with the product data in the database
//All the action methods in this controller will use the UnitOfWork to perform database operations
//Unit of Work further abstracts the repository layer and provides a single point of access to all repositories
//Unit of work is responsible for managing the lifetime of the repositories and ensuring that all changes are saved to the database in a single transaction

using Microsoft.AspNetCore.Mvc;
using RepoDemo.Api.Models;
using RepoDemo.Api.Repository.Interfaces; // Add this if IUnitOfWork is in this namespace
using RepoDemo.Api.Repository; // Add this if UnitOfWork is in this namespace
namespace RepoDemo.Api.Controller
{
    [Route("api/[controller]")] // defines the route for the controller
    [ApiController] // enables attribute routing and automatic model validation
    public class ProductsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public ProductsController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllProducts()
        {
            var products = await _unitOfWork.Products.GetAllAsync();
            return Ok(products);
        }

        // Action method to know details of a specific product
        [HttpGet("{id}")]
        [HttpPost]
        public async Task<IActionResult> CreateProduct([FromBody] Product product)
        {
            if (product == null)
            {
                return BadRequest();
            }

            await _unitOfWork.Products.AddAsync(product);
            await _unitOfWork.SaveChangesAsync();

            return CreatedAtAction(nameof(GetProductById), new { id = product.Id }, product);
        }
        public async Task<IActionResult> GetProductById(int id)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            return Ok(product);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(int id, [FromBody] Product product)
        {
            if (product == null || product.Id != id)
            {
                return BadRequest();
            }

            var existingProduct = await _unitOfWork.Products.GetByIdAsync(id);
            if (existingProduct == null)
            {
                return NotFound();
            }

            existingProduct.Name = product.Name;
            existingProduct.Price = product.Price;

            await _unitOfWork.Products.UpdateAsync(existingProduct);
            await _unitOfWork.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var existingProduct = await _unitOfWork.Products.GetByIdAsync(id);
            if (existingProduct == null)
            {
                return NotFound();
            }

            await _unitOfWork.Products.DeleteAsync(existingProduct.Id);
            await _unitOfWork.SaveChangesAsync();

            return NoContent();
        }
    }
}