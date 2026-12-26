using CustomerLeadManagerDataService.Interfaces;
using CustomerLeadManagerModels.Entities;
using CustomerLeadManagerBusinessService.Interfaces;

namespace CustomerLeadManagerBusinessService.Implementation
{
    public class CustomerImageService : ICustomerImageService
    {
        private readonly ICustomerDataService _dataService;

        public CustomerImageService(ICustomerDataService dataService) => _dataService = dataService;

        public async Task<Customer?> GetCustomerAsync(int customerId)
        {
            return await _dataService.GetCustomerWithImagesAsync(customerId);
        }

        public async Task<bool> UploadImagesAsync(int customerId, List<string> base64Images)
        {
            var customer = await _dataService.GetCustomerWithImagesAsync(customerId);
            if (customer == null) return false;

            ImageUploadRules.Check(customer.Images.Count, base64Images);

            var newImages = base64Images.Select(b => new CustomerImage { Base64Data = b });
            _dataService.AddCustomerImages(customer, newImages);
            await _dataService.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteImageAsync(int imageId)
        {
            var image = await _dataService.GetCustomerImageByIdAsync(imageId);
            if (image == null) return false;

            _dataService.RemoveCustomerImage(image);
            await _dataService.SaveChangesAsync();
            return true;
        }
    }
}