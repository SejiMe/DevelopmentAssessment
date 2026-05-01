namespace api.features.customer_registration.common;

/// <summary>
/// 
/// </summary>
/// <param name="FirstName"></param>
/// <param name="LastName"></param>
/// <param name="FullName"></param>
/// <param name="Email"></param>
/// <param name="MobileNumber"></param>
/// <returns></returns>
public record NewCustomerResponse(string FirstName, string LastName, string FullName, string? Email, string? MobileNumber);
