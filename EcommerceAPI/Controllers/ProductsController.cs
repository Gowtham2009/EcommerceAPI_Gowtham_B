using EcommerceAPI.DTOs;
using EcommerceAPI.Interfaces;
using EcommerceAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EcommerceAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public ProductsController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // GET: api/Products
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetAllProducts()
        {
            // Eager load Category to get CategoryName for the DTO
            var products = await _unitOfWork.Products.GetAllAsync(); // Ensure your GetAllAsync includes Category
                                                                     // If GetAllAsync doesn't include Category, you might need a specific method in your repository:
                                                                     // var products = await _unitOfWork.Products.GetAllWithCategoryAsync(); // Example custom method

            var productDtos = products.Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                QuantityInStock = p.QuantityInStock,
                ImageUrl = p.ImageUrl,
                CategoryId = p.CategoryId,
                CategoryName = p.Category?.Name ?? "N/A" // Null-check in case category wasn't loaded
            }).ToList();

            return Ok(productDtos);
        }

        // GET: api/Products/5
        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<ActionResult<ProductDto>> GetProductById(int id)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(id); // Ensure your GetByIdAsync includes Category
                                                                       // If GetByIdAsync doesn't include Category, you might need a specific method in your repository:
                                                                       // var product = await _unitOfWork.Products.GetByIdWithCategoryAsync(id); // Example custom method

            if (product == null)
            {
                return NotFound();
            }

            var productDto = new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                QuantityInStock = product.QuantityInStock,
                ImageUrl = product.ImageUrl,
                CategoryId = product.CategoryId,
                CategoryName = product.Category?.Name ?? "N/A"
            };

            return Ok(productDto);
        }

        // POST: api/Products
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ProductDto>> PostProduct([FromBody] Product product)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            await _unitOfWork.Products.AddAsync(product);
            await _unitOfWork.CompleteAsync();

            // Fetch the category to get the name
            var category = await _unitOfWork.Categories.GetByIdAsync(product.CategoryId);

            var productDto = new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                QuantityInStock = product.QuantityInStock,
                ImageUrl = product.ImageUrl,
                CategoryId = product.CategoryId,
            };

            return CreatedAtAction(nameof(GetProductById), new { id = product.Id }, productDto);
        }


        // PUT: api/Products/5
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")] // Only Admins can update products
        public async Task<IActionResult> PutProduct(int id, [FromBody] ProductDto productDto)
        {
            if (id != productDto.Id)
            {
                return BadRequest("Product ID mismatch.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Fetch the existing product to update its properties
            var existingProduct = await _unitOfWork.Products.GetByIdAsync(id);
            if (existingProduct == null)
            {
                return NotFound();
            }

            // Manually map properties from the incoming DTO to the existing entity
            existingProduct.Name = productDto.Name;
            existingProduct.Description = productDto.Description;
            existingProduct.Price = productDto.Price;
            existingProduct.QuantityInStock = productDto.QuantityInStock;
            existingProduct.ImageUrl = productDto.ImageUrl;
            existingProduct.CategoryId = productDto.CategoryId;

            _unitOfWork.Products.Update(existingProduct); // Mark for update

            try
            {
                await _unitOfWork.CompleteAsync(); // Save changes
            }
            catch (DbUpdateConcurrencyException)
            {
                if (await _unitOfWork.Products.GetByIdAsync(id) == null) // Check if it was deleted concurrently
                {
                    return NotFound();
                }
                else
                {
                    throw; // Re-throw other concurrency issues
                }
            }

            return NoContent(); // 204 No Content for successful update
        }

        // DELETE: api/Products/5
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")] // Only Admins can delete products
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            _unitOfWork.Products.Delete(product);
            await _unitOfWork.CompleteAsync(); // Save changes

            return NoContent();
        }
    }
}
