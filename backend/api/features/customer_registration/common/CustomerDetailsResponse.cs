using System;

namespace api.features.customer_registration.common;

public record CustomerDetailsResponse(
    string FirstName,
    string LastName,
    string FullNameReversed,
    string FullName,
    Guid CustomerId,
    string MobileNumber,
    string Email
    );

