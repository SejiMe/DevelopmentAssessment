namespace api.features.customer_onboarding.application.services;

public class SignatureService : ISignatureService
{
    private const long MaxSignatureSizeInBytes = 2 * 1024 * 1024;

    public async Task<string> ConvertImageToBase64Async(
        IFormFile signatureImage,
        CancellationToken cancellationToken = default)
    {
        if (signatureImage.Length == 0)
            throw new ArgumentException("Signature image cannot be empty.", nameof(signatureImage));

        if (signatureImage.Length > MaxSignatureSizeInBytes)
            throw new ArgumentException("Signature image cannot be larger than 2 MB.", nameof(signatureImage));

        if (!signatureImage.ContentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Signature must be an image file.", nameof(signatureImage));

        using var memoryStream = new MemoryStream();
        await signatureImage.CopyToAsync(memoryStream, cancellationToken);

        return Convert.ToBase64String(memoryStream.ToArray());
    }
}
