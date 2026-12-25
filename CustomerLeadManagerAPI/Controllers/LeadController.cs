using CustomerLeadManagerBusinessService;
using CustomerLeadManagerBusinessService.Interfaces;
using CustomerLeadManagerModels.DTO;
using Microsoft.AspNetCore.Mvc;

namespace CustomerLeadManagerAPI.Controllers
{
    [ApiController]
    [Route("api/leads")]
    public class LeadController : ControllerBase
    {
        private readonly ILeadImageService _imageService;

        public LeadController(ILeadImageService imageService)
        {
            _imageService = imageService;
        }

        [HttpPost("{leadId}/images")]
        public async Task<IActionResult> UploadImages(int leadId, [FromBody] ImageUploadDto dto)
        {
            try
            {
                return await _imageService.UploadImagesAsync(leadId, dto.Base64Images)
                    ? Ok(ApiResponse<string>.Ok(null, "Images uploaded successfully"))
                    : NotFound(ApiResponse<string>.Fail("Lead not found"));
            }
            catch (InvalidImageUploadException exception)
            {
                return BadRequest(ApiResponse<string>.Fail(exception.Message));
            }
        }

        [HttpGet("{leadId}/images")]
        public async Task<IActionResult> GetImages(int leadId)
        {
            var lead = await _imageService.GetLeadAsync(leadId);
            if (lead == null)
            {
                return NotFound(ApiResponse<string>.Fail("Lead not found"));
            }

            var images = lead.Images.Select(image => new { image.Id, image.Base64Data });
            return Ok(ApiResponse<IEnumerable<object>>.Ok(images));
        }

        [HttpDelete("{leadId}/images/{imageId}")]
        public async Task<IActionResult> DeleteImage(int leadId, int imageId)
        {
            var lead = await _imageService.GetLeadAsync(leadId);
            if (lead == null)
            {
                return NotFound(ApiResponse<string>.Fail("Lead not found"));
            }

            // Only delete an image that belongs to the lead in the address.
            if (!lead.Images.Any(image => image.Id == imageId))
            {
                return NotFound(ApiResponse<string>.Fail("Image not found"));
            }

            await _imageService.DeleteImageAsync(imageId);
            return Ok(ApiResponse<string>.Ok(null, "Image deleted successfully"));
        }
    }
}
