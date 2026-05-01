namespace api.features.customer_onboarding.application.services;

public interface ISignatureService
{
    Task<string> ConvertImageToBase64Async(IFormFile signatureImage, CancellationToken cancellationToken = default);
}
