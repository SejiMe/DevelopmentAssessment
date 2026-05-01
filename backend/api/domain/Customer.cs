using System;

namespace api.domain;

public class Customer
{
    public Guid PK_Customer { get; set; } 
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public string? PhoneNumber { get; set; } = string.Empty;
    public string? Email {get; set; } = string.Empty;
    public DateTime CreatedAt {get; set;} = DateTime.UtcNow;

    public Customer()
    {
        
    }

    public Customer( string? phoneNumber, string? email)
    {

        ChangeContactDetails(phoneNumber, email);
    }
    
    public List<CustomerOnboard> CustomerOnboards {get; set;} = new();

    public void ChangeName(string? firstName, string? lastName)
    {
        if(string.IsNullOrEmpty(firstName))
            throw new ArgumentNullException(nameof(firstName),"First name cannot be null or empty.");
        
        if(string.IsNullOrEmpty(lastName))
            throw new ArgumentNullException(nameof(lastName),"Last name cannot be null or empty.");
        
        FirstName = firstName;
        LastName = lastName;
    }

    public void ChangeEmail(string? email)
    {
        if(string.IsNullOrEmpty(email))
            throw new ArgumentNullException(nameof(email),"Email cannot be null or empty.");
        
        if(!email.Contains("@"))
            throw new ArgumentException("Email must contain '@' character.", nameof(email));
        
        if(ContactValidator.IsValidEmail(email))
            Email = email;
    }

    public void ChangeContactDetails(string? phoneNumber, string? email)
    {
        if (string.IsNullOrEmpty(email) && string.IsNullOrEmpty(phoneNumber))
            throw new ArgumentNullException("At least one contact detail (email or phone number) must be provided.");{
        }
            

        if (!string.IsNullOrEmpty(phoneNumber)){
            if(phoneNumber.Length < 7 || phoneNumber.Length > 15)
            throw new ArgumentException("Phone number must be between 7 and 15 characters long.", nameof(phoneNumber));

            if(ContactValidator.IsValidPhilippineMobileNumber(phoneNumber))
                PhoneNumber = phoneNumber;
        }

        if (!string.IsNullOrEmpty(email)){

            if(!email.Contains("@"))
            throw new ArgumentException("Email must contain '@' character.", nameof(email));

            if(ContactValidator.IsValidEmail(email))
                Email = email;
        }
    }

    public string FullName => $"{FirstName} {LastName}";
    public string FullNameReversed => $"{LastName}, {FirstName}";

}
