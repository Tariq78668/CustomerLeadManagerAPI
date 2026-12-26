using CustomerLeadManagerBusinessService;
using CustomerLeadManagerBusinessService.Interfaces;
using CustomerLeadManagerModels.DTO;
using Microsoft.AspNetCore.Mvc;

namespace CustomerLeadManagerAPI.Controllers
{
    [ApiController]
    [Route("api/customers")]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerImageService _imageService;

        public CustomerController(ICustomerImageService imageService)
        {
            _imageService = imageService;
        }

        [HttpPost("{customerId}/images")]
        public async Task<IActionResult> UploadImages(int customerId, [FromBody] ImageUploadDto dto)
        {
            try
            {
                return await _imageService.UploadImagesAsync(customerId, dto.Base64Images)
                    ? Ok(ApiResponse<string>.Ok(null, "Images uploaded successfully"))
                    : NotFound(ApiResponse<string>.Fail("Customer not found"));
            }
            catch (InvalidImageUploadException exception)
            {
                return BadRequest(ApiResponse<string>.Fail(exception.Message));
            }
        }

        [HttpGet("{customerId}/images")]
        public async Task<IActionResult> GetImages(int customerId)
        {
            var customer = await _imageService.GetCustomerAsync(customerId);
            if (customer == null)
            {
                return NotFound(ApiResponse<string>.Fail("Customer not found"));
            }

            var images = customer.Images.Select(image => new { image.Id, image.Base64Data });
            return Ok(ApiResponse<IEnumerable<object>>.Ok(images));
        }

        [HttpDelete("{customerId}/images/{imageId}")]
        public async Task<IActionResult> DeleteImage(int customerId, int imageId)
        {
            var customer = await _imageService.GetCustomerAsync(customerId);
            if (customer == null)
            {
                return NotFound(ApiResponse<string>.Fail("Customer not found"));
            }

            // Only delete an image that belongs to the customer in the address.
            if (!customer.Images.Any(image => image.Id == imageId))
            {
                return NotFound(ApiResponse<string>.Fail("Image not found"));
            }

            await _imageService.DeleteImageAsync(imageId);
            return Ok(ApiResponse<string>.Ok(null, "Image deleted successfully"));
        }
    }
}
