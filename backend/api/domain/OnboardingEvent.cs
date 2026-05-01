using System;

namespace api.domain;

public class OnboardingEvent
{
    public int PK_OnboardingEvent {get; set;}
    public required string EventName {get; set;}
    public string? Description { get; set; } = string.Empty;
    public DateTime CreatedAt {get; set;} = DateTime.UtcNow;

    public DateTime EventDate {get; set;}
    
    public List<CustomerOnboard> CustomerOnboards { get; set; } = new List<CustomerOnboard>(); 
}
