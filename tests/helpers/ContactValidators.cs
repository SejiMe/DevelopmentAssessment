using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.common.helpers;

namespace tests.helpers
{
    public class ContactValidators
    {
        [Fact]
        public void ContactValidator_IsValidEmail_ValidEmail_ReturnsTrue()
        {
            // Arrange
            string validEmail = "test@example.com";

            // Act 
            var result = ContactValidator.IsValidEmail(validEmail);
            
            Assert.True(result);
        }

        [Fact]
        public void ContactValidator_IsValidPhilippineMobileNumber_InvalidMobileNumber_ReturnFalse()
        {
            // Arrange
            string invalidMobileNumber = "1234567890";

            // Act
            var result = ContactValidator.IsValidPhilippineMobileNumber(invalidMobileNumber);

            // Assert
            Assert.False(result);
        }
    }
}