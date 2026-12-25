using CustomerLeadManagerModels.Entities;

namespace CustomerLeadManagerDataService.Interfaces
{
    public interface ICustomerDataService
    {
        Task<Customer?> GetCustomerWithImagesAsync(int customerId);
        Task<List<CustomerImage>> GetCustomerImagesAsync(int customerId);
        Task<CustomerImage?> GetCustomerImageByIdAsync(int imageId);
        void AddCustomerImages(Customer customer, IEnumerable<CustomerImage> images);
        void RemoveCustomerImage(CustomerImage image);
        Task SaveChangesAsync();
    }
}