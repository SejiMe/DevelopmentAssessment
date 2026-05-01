namespace api.features.customer_registration.common;

public record EditCustomerRequest(
    string? FirstName,
    string? LastName,
    string? Email,
    string? MobileNumber
);

