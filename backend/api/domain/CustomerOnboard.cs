using System;

namespace api.domain;

public class CustomerOnboard
{
    public Guid PK_CustomerOnboard { get; set; }
    public Guid FK_Customer { get; set; }
    public int FK_OnboardingEvent { get; set; }
    public char OnboardingStatus { get; set; }
    public DateTime CreatedDate {get; set;}

    
    public string CustomerSignature {get; set;} = string.Empty;

    public void AddCustomerSignature(string base64Signature)
    {
        // This must be a base64 string of the customer's signature image
        if(IsValidBase64.Check(base64Signature))
            CustomerSignature = base64Signature;
        else
            throw new ArgumentException("Invalid base64 string for customer signature.");
    }
    
    public bool CustomerHasSigned => !string.IsNullOrEmpty(CustomerSignature);
    
    public string OnboardingStatusDescription => OnboardingStatus switch
    {
        'P' => "Pending",
        'C' => "Completed",
        'F' => "Failed",
        _ => "Unknown"
    };
    
    public Customer CustomersNavigation { get; set; } = null!;
    public OnboardingEvent OnboardingEventsNavigation { get; set; } = null!;


}
