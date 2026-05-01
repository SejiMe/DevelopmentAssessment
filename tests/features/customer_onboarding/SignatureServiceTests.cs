using api.features.customer_onboarding.application.services;
using Microsoft.AspNetCore.Http;

namespace tests.features.customer_onboarding;

public class SignatureServiceTests
{
    private readonly SignatureService _signatureService = new();

    [Fact]
    public async Task ConvertImageToBase64Async_WhenImageIsValid_ReturnsBase64String()
    {
        // Arrange
        byte[] imageBytes = [1, 2, 3, 4, 5];
        IFormFile signatureImage = CreateFormFile(imageBytes, "image/png");

        // Act
        string result = await _signatureService.ConvertImageToBase64Async(signatureImage);

        // Assert
        Assert.Equal(Convert.ToBase64String(imageBytes), result);
    }

    [Fact]
    public async Task ConvertImageToBase64Async_WhenImageIsEmpty_ThrowsArgumentException()
    {
        // Arrange
        IFormFile signatureImage = CreateFormFile([], "image/png");

        // Act / Assert
        await Assert.ThrowsAsync<ArgumentException>(
            () => _signatureService.ConvertImageToBase64Async(signatureImage));
    }

    [Fact]
    public async Task ConvertImageToBase64Async_WhenFileIsNotImage_ThrowsArgumentException()
    {
        // Arrange
        IFormFile signatureImage = CreateFormFile([1, 2, 3], "text/plain");

        // Act / Assert
        await Assert.ThrowsAsync<ArgumentException>(
            () => _signatureService.ConvertImageToBase64Async(signatureImage));
    }

    [Fact]
    public async Task ConvertImageToBase64Async_WhenImageIsTooLarge_ThrowsArgumentException()
    {
        // Arrange
        byte[] imageBytes = new byte[(2 * 1024 * 1024) + 1];
        IFormFile signatureImage = CreateFormFile(imageBytes, "image/png");

        // Act / Assert
        await Assert.ThrowsAsync<ArgumentException>(
            () => _signatureService.ConvertImageToBase64Async(signatureImage));
    }

    private static IFormFile CreateFormFile(byte[] content, string contentType)
    {
        var stream = new MemoryStream(content);

        return new FormFile(stream, 0, content.Length, "signatureImage", "signature.png")
        {
            Headers = new HeaderDictionary(),
            ContentType = contentType
        };
    }
}
