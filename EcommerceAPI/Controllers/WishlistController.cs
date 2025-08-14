using System.Security.Claims;
using EcommerceAPI.DTOs;
using EcommerceAPI.Interfaces;
using EcommerceAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // Ensure that only authenticated users can access this controller
    public class WishlistController : ControllerBase
    {
        private readonly IWishListRepository _wishlistRepository;
        private readonly IProductRepository _productRepository; // To check if product exists and get details
        private readonly UserManager<ApplicationUser> _userManager; // To get the current user's ID

        public WishlistController(
            IWishListRepository wishlistRepository,
            IProductRepository productRepository,
            UserManager<ApplicationUser> userManager)
        {
            _wishlistRepository = wishlistRepository;
            _productRepository = productRepository;
            _userManager = userManager;
        }

        private string? GetCurrentUserId()
        {
            // This method retrieves the UserId from the authenticated user's claims.
            // Ensure your authentication setup correctly populates the NameIdentifier claim.
            return User.FindFirstValue(ClaimTypes.NameIdentifier);
        }

        /// <summary>
        /// Adds a product to the authenticated user's wishlist.
        /// </summary>
        /// <param name="addItemDto">The DTO containing the ProductId to add.</param>
        /// <returns>A 201 Created response if successful, 400 if invalid, 404 if product not found, 409 if already in wishlist.</returns>
        [HttpPost("add")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> AddItemToWishlist([FromBody] AddWishlistItemDto addItemDto)
        {
            var userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized("User ID not found. Please log in.");
            }

            // 1. Check if the product exists
            var product = await _productRepository.GetByIdAsync(addItemDto.ProductId);
            if (product == null)
            {
                return NotFound($"Product with ID {addItemDto.ProductId} not found.");
            }

            // 2. Check if the item is already in the wishlist for this user
            var existingWishlistItem = await _wishlistRepository.GetWishlistItemByProductAndUserAsync(userId, addItemDto.ProductId);
            if (existingWishlistItem != null)
            {
                return Conflict($"Product with ID {addItemDto.ProductId} is already in your wishlist.");
            }

            // 3. Create and add the new wishlist item
            var wishlistItem = new WishlistItem
            {
                UserId = userId,
                ProductId = addItemDto.ProductId,
                DateAdded = DateTime.UtcNow // Set creation date
            };

            var addedItem = await _wishlistRepository.AddWishlistItemAsync(wishlistItem);

            // Populate Product navigation property if not already loaded by the repository for the response DTO
            if (addedItem.Product == null)
            {
                addedItem.Product = product; // Use the product we fetched earlier
            }

            var responseDto = new WishlistItemResponseDto
            {
                Id = addedItem.Id,
                ProductId = addedItem.ProductId,
                ProductName = addedItem.Product?.Name ?? "N/A",
                ProductPrice = addedItem.Product?.Price ?? 0m,
                ProductImageUrl = addedItem.Product?.ImageUrl ?? "N/A",
                DateAdded = addedItem.DateAdded
            };

            return CreatedAtAction(nameof(GetUserWishlist), new { }, responseDto); // Return 201 Created
        }

        /// <summary>
        /// Retrieves the authenticated user's wishlist.
        /// </summary>
        /// <returns>A list of WishlistItemResponseDto.</returns>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<IEnumerable<WishlistItemResponseDto>>> GetUserWishlist()
        {
            var userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized("User ID not found. Please log in.");
            }

            var wishlistItems = await _wishlistRepository.GetUserWishlistAsync(userId);

            var responseDtos = wishlistItems.Select(wi => new WishlistItemResponseDto
            {
                Id = wi.Id,
                ProductId = wi.ProductId,
                ProductName = wi.Product?.Name ?? "N/A", // Use null conditional operator
                ProductPrice = wi.Product?.Price ?? 0m, // Use null conditional operator
                ProductImageUrl = wi.Product?.ImageUrl ?? "N/A", // Use null conditional operator
                DateAdded = wi.DateAdded
            }).ToList();

            return Ok(responseDtos);
        }

        /// <summary>
        /// Removes an item from the authenticated user's wishlist.
        /// </summary>
        /// <param name="wishlistItemId">The ID of the wishlist item to remove.</param>
        /// <returns>A 204 No Content response if successful, 404 if not found, 403 if not owned by user.</returns>
        [HttpDelete("remove/{wishlistItemId}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> RemoveItemFromWishlist(int wishlistItemId)
        {
            var userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized("User ID not found. Please log in.");
            }

            var wishlistItem = await _wishlistRepository.GetWishlistItemByIdAsync(wishlistItemId);
            if (wishlistItem == null)
            {
                return NotFound($"Wishlist item with ID {wishlistItemId} not found.");
            }

            // Ensure the wishlist item belongs to the authenticated user
            if (wishlistItem.UserId != userId)
            {
                return Forbid("You are not authorized to remove this wishlist item.");
            }

            await _wishlistRepository.RemoveWishlistItemAsync(wishlistItem);
            return NoContent(); // 204 No Content
        }
    }
}
