using System;
using System.Net.Mail;
using System.Text.RegularExpressions;

namespace api.common.helpers;

public  static class ContactValidator
{

    private static string PhilippineMobilePattern = @"^(09|\+639|639)\d{9}$";


    /// <summary>
    /// 
    /// </summary>
    /// <param name="email">Valid Email Addresses</param>
    /// <throws cref="ArgumentException"></throws>
    /// <returns></returns>
    public static bool IsValidEmail(string email) => MailAddress.TryCreate(email, out MailAddress? _);


    /// <summary>
    /// 
    /// </summary>
    /// <param name="phoneNumber"></param>
    /// <returns></returns>
    public static bool IsValidPhilippineMobileNumber(string? phoneNumber)
    {
        // Phone number is required.
        if (string.IsNullOrWhiteSpace(phoneNumber))
            return false;

        // Remove common visual separators.
        var cleanedPhoneNumber = phoneNumber
            .Trim()
            .Replace(" ", "")
            .Replace("-", "")
            .Replace("(", "")
            .Replace(")", "");


        return Regex.IsMatch(cleanedPhoneNumber, PhilippineMobilePattern);
    }
}
