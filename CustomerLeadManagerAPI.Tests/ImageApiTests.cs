using System.Net;
using System.Net.Http.Json;
using CustomerLeadManagerModels.DTO;
using Microsoft.AspNetCore.Mvc.Testing;

namespace CustomerLeadManagerAPI.Tests;

/// <summary>Runs the real API with its sample data. Customers and leads share the same rules, so both are tested.</summary>
[TestClass]
[DoNotParallelize]
public class ImageApiTests
{
    private const string Pixel = "iVBORw0KGgo=";

    private static WebApplicationFactory<Program> s_factory = null!;
    private static HttpClient s_client = null!;

    [ClassInitialize]
    public static void Start(TestContext _)
    {
        s_factory = new WebApplicationFactory<Program>();
        s_client = s_factory.CreateClient();
    }

    [ClassCleanup]
    public static void Stop()
    {
        s_client.Dispose();
        s_factory.Dispose();
    }

    [TestMethod]
    [DataRow("/api/customers/1/images")]
    [DataRow("/api/leads/2/images")]
    public async Task UploadedImage_IsListedAndCanBeDeleted(string address)
    {
        var before = await GetImages(address);

        var upload = await Upload(address, Pixel, "data:image/png;base64," + Pixel);
        Assert.AreEqual(HttpStatusCode.OK, upload.StatusCode);

        var added = (await GetImages(address)).ExceptBy(before.Select(i => i.Id), i => i.Id).ToList();
        Assert.HasCount(2, added);

        foreach (var image in added)
        {
            var delete = await s_client.DeleteAsync($"{address}/{image.Id}");
            Assert.AreEqual(HttpStatusCode.OK, delete.StatusCode);
        }

        Assert.HasCount(before.Count, await GetImages(address));
    }

    [TestMethod]
    [DataRow("/api/customers/2/images")]
    [DataRow("/api/leads/1/images")]
    public async Task Upload_IsRejectedWhenItBreaksARule(string address)
    {
        int before = (await GetImages(address)).Count;

        await AssertRejected(await Upload(address), "At least one image is required.");
        await AssertRejected(await Upload(address, "not base64!"), "Every image must be base64 text.");
        await AssertRejected(await Upload(address, [.. Enumerable.Repeat(Pixel, 8)]), "Max 10 images allowed.");

        Assert.HasCount(before, await GetImages(address));
    }

    [TestMethod]
    [DataRow("/api/customers/999/images")]
    [DataRow("/api/leads/999/images")]
    public async Task UnknownOwner_IsNotFound(string address)
    {
        Assert.AreEqual(HttpStatusCode.NotFound, (await s_client.GetAsync(address)).StatusCode);
        Assert.AreEqual(HttpStatusCode.NotFound, (await Upload(address, Pixel)).StatusCode);
        Assert.AreEqual(HttpStatusCode.NotFound, (await s_client.DeleteAsync(address + "/1")).StatusCode);
    }

    [TestMethod]
    public async Task Delete_IgnoresAnImageOfAnotherCustomer()
    {
        // Image 1 belongs to customer 2.
        var response = await s_client.DeleteAsync("/api/customers/1/images/1");

        Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Contains(image => image.Id == 1, await GetImages("/api/customers/2/images"));
    }

    private static Task<HttpResponseMessage> Upload(string address, params string[] images) =>
        s_client.PostAsJsonAsync(address, new ImageUploadDto { Base64Images = [.. images] });

    private static async Task<List<Image>> GetImages(string address) =>
        (await s_client.GetFromJsonAsync<ApiResponse<List<Image>>>(address))!.Data!;

    private static async Task AssertRejected(HttpResponseMessage response, string message)
    {
        Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.AreEqual(message, (await response.Content.ReadFromJsonAsync<ApiResponse<string>>())!.Message);
    }

    private sealed record Image(int Id, string Base64Data);
}
