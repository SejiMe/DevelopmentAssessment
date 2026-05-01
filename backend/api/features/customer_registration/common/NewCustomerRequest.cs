namespace api.features.customer_registration.common;

/// <summary>
/// 
/// </summary>
/// <param name="FirstName"></param>
/// <param name="LastName"></param>
/// <param name="Email"></param>
/// <param name="MobileNumber"></param>
/// <returns></returns>
public record NewCustomerRequest(string FirstName, string LastName, string? Email, string? MobileNumber);


