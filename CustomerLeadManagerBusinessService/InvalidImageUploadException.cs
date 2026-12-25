namespace CustomerLeadManagerBusinessService
{
    /// <summary>The caller sent images that break a rule. The message is safe to show to them.</summary>
    public class InvalidImageUploadException(string message) : Exception(message);
}
