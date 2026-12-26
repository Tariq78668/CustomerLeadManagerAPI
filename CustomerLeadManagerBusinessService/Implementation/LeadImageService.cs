using CustomerLeadManagerBusinessService.Interfaces;
using CustomerLeadManagerDataService.Interfaces;
using CustomerLeadManagerModels.Entities;

namespace CustomerLeadManagerBusinessService.Implementation
{
    public class LeadImageService : ILeadImageService
    {
        private readonly ILeadDataService _leadDataService;

        public LeadImageService(ILeadDataService leadDataService)
        {
            _leadDataService = leadDataService;
        }

        public async Task<Lead?> GetLeadAsync(int leadId)
        {
            return await _leadDataService.GetLeadWithImagesAsync(leadId);
        }

        public async Task<bool> UploadImagesAsync(int leadId, List<string> base64Images)
        {
            var lead = await _leadDataService.GetLeadWithImagesAsync(leadId);
            if (lead == null) return false;

            ImageUploadRules.Check(lead.Images.Count, base64Images);

            var newImages = base64Images.Select(b => new LeadImage { Base64Data = b });
            _leadDataService.AddLeadImages(lead, newImages);
            await _leadDataService.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteImageAsync(int imageId)
        {
            var image = await _leadDataService.GetLeadImageByIdAsync(imageId);
            if (image == null) return false;

            _leadDataService.RemoveLeadImage(image);
            await _leadDataService.SaveChangesAsync();

            return true;
        }

    }
}
