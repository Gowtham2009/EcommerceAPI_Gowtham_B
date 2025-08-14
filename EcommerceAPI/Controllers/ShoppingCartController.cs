using EcommerceAPI.Interfaces;
using EcommerceAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using EcommerceAPI.DTOs;

namespace EcommerceAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ShoppingCartController : ControllerBase
    {
        private readonly IShoppingCartRepository _shoppingCartRepository;
        private readonly IProductRepository _productRepository;
        private readonly UserManager<ApplicationUser> _userManager;

        public ShoppingCartController(IShoppingCartRepository shoppingCartRepository, IProductRepository productRepository, UserManager<ApplicationUser> userManager)
        {
            _shoppingCartRepository = shoppingCartRepository;
            _productRepository = productRepository;
            _userManager = userManager;
        }

        private async Task<string> GetCurrentUserId()
        {
            return (await _userManager.GetUserAsync(User)).Id;
        }

        [HttpGet]
        public async Task<ActionResult<ShoppingCartResponseDto>> GetCart()
        {
            var userId = await GetCurrentUserId();
            var cartItems = await _shoppingCartRepository.GetCartItemsByUserIdAsync(userId);
            var responseDto = new ShoppingCartResponseDto
            {
                UserId = userId,
                Items = new List<ShoppingCartItemResponseDto>()
            };
            foreach (var item in cartItems)
            {
                // Fetch the latest product price and image URL, as cart should reflect current data
                var product = await _productRepository.GetByIdAsync(item.ProductId);
                if (product == null)
                {
                    // Handle case where product was deleted but still in cart (unlikely with ON DELETE CASCADE, but good for robustness)
                    continue; // Skip this item or log a warning
                }

                responseDto.Items.Add(new ShoppingCartItemResponseDto
                {
                    Id = item.Id,
                    ProductId = item.ProductId,
                    ProductName = product.Name,
                    ProductImageUrl = product.ImageUrl,
                    Price = product.Price, // Use current product price
                    Quantity = item.Quantity
                });
            }

            return Ok(responseDto);
        }

        [HttpPost("add")]
        public async Task<ActionResult<ShoppingCartItemResponseDto>> AddItemToCart([FromBody] AddItemToCartDto addItemDto)
        {
            var userId = await GetCurrentUserId();

            // 1. Validate Product Existence
            var product = await _productRepository.GetByIdAsync(addItemDto.ProductId);
            if (product == null)
            {
                return NotFound($"Product with ID {addItemDto.ProductId} not found.");
            }

            // TODO: Optional - Add inventory check here:
            // if (product.StockQuantity < addItemDto.Quantity)
            // {
            //     return BadRequest("Not enough stock available for this product.");
            // }

            // 2. Add or Update item in repository
            var addedOrUpdatedItem = await _shoppingCartRepository.AddItemAsync(userId, addItemDto.ProductId, addItemDto.Quantity);

            // 3. Prepare response DTO
            var responseItem = new ShoppingCartItemResponseDto
            {
                Id = addedOrUpdatedItem.Id,
                ProductId = addedOrUpdatedItem.ProductId,
                ProductName = product.Name,
                ProductImageUrl = product.ImageUrl,
                Price = product.Price,
                Quantity = addedOrUpdatedItem.Quantity
            };

            return Ok(responseItem); // Or Created(..) if you want to follow REST best practices more strictly
        }

        /// <summary>
        /// Updates the quantity of a specific item in the authenticated user's shopping cart.
        /// </summary>
        /// <param name="updateDto">Cart item ID and new quantity.</param>
        /// <returns>Updated cart item or error.</returns>
        [HttpPut("update")]
        public async Task<ActionResult<ShoppingCartItemResponseDto>> UpdateCartItemQuantity([FromBody] UpdateCartItemQuantityDto updateDto)
        {
            var userId = await GetCurrentUserId();

            // 1. Get the cart item and ensure it belongs to the current user
            var cartItem = await _shoppingCartRepository.GetCartItemByIdAsync(updateDto.CartItemId);
            if (cartItem == null || cartItem.UserId != userId)
            {
                return NotFound($"Cart item with ID {updateDto.CartItemId} not found or does not belong to the current user.");
            }

            // 2. Get the product to validate quantity against stock (if desired)
            var product = await _productRepository.GetByIdAsync(cartItem.ProductId);
            if (product == null)
            {
                // This scenario might happen if product was deleted after being added to cart
                return BadRequest("Associated product not found.");
            }

            // TODO: Optional - Add inventory check here:
            // if (product.StockQuantity < updateDto.Quantity)
            // {
            //     return BadRequest("Not enough stock available for this product.");
            // }

            // 3. Update quantity via repository
            var updatedItem = await _shoppingCartRepository.UpdateItemQuantityAsync(updateDto.CartItemId, updateDto.Quantity);

            // 4. Prepare response DTO
            var responseItem = new ShoppingCartItemResponseDto
            {
                Id = updatedItem.Id,
                ProductId = updatedItem.ProductId,
                ProductName = product.Name,
                ProductImageUrl = product.ImageUrl,
                Price = product.Price,
                Quantity = updatedItem.Quantity
            };

            return Ok(responseItem);
        }

        /// <summary>
        /// Removes a specific item from the authenticated user's shopping cart.
        /// </summary>
        /// <param name="cartItemId">The ID of the cart item to remove.</param>
        /// <returns>No content on success or error.</returns>
        [HttpDelete("remove/{cartItemId}")]
        public async Task<ActionResult> RemoveCartItem(int cartItemId)
        {
            var userId = await GetCurrentUserId();

            // 1. Get the cart item and ensure it belongs to the current user
            var cartItem = await _shoppingCartRepository.GetCartItemByIdAsync(cartItemId);
            if (cartItem == null || cartItem.UserId != userId)
            {
                return NotFound($"Cart item with ID {cartItemId} not found or does not belong to the current user.");
            }

            // 2. Remove item via repository
            await _shoppingCartRepository.RemoveItemAsync(cartItemId);

            return NoContent(); // 204 No Content indicates successful deletion
        }

        /// <summary>
        /// Clears all items from the authenticated user's shopping cart.
        /// </summary>
        /// <returns>No content on success.</returns>
        [HttpDelete("clear")]
        public async Task<ActionResult> ClearCart()
        {
            var userId = await GetCurrentUserId();
            await _shoppingCartRepository.ClearCartAsync(userId);
            return NoContent();
        }
    }
}
