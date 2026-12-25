using System.Buffers.Text;

namespace CustomerLeadManagerBusinessService
{
    /// <summary>The upload rules shared by customers and leads.</summary>
    public static class ImageUploadRules
    {
        public const int MaxImages = 10;

        public static void Check(int existingImages, IReadOnlyCollection<string> newImages)
        {
            if (newImages.Count == 0)
            {
                throw new InvalidImageUploadException("At least one image is required.");
            }

            if (existingImages + newImages.Count > MaxImages)
            {
                throw new InvalidImageUploadException($"Max {MaxImages} images allowed.");
            }

            if (!newImages.All(IsBase64))
            {
                throw new InvalidImageUploadException("Every image must be base64 text.");
            }
        }

        // Browsers often send "data:image/png;base64,<data>", so that prefix is allowed.
        private static bool IsBase64(string? image)
        {
            if (string.IsNullOrWhiteSpace(image))
            {
                return false;
            }

            const string marker = ";base64,";
            int start = image.StartsWith("data:", StringComparison.OrdinalIgnoreCase)
                ? image.IndexOf(marker, StringComparison.OrdinalIgnoreCase)
                : -1;

            return Base64.IsValid(start < 0 ? image : image.AsSpan(start + marker.Length), out int length) && length > 0;
        }
    }
}
