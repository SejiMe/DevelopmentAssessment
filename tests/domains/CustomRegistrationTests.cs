using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.domain;



namespace tests.domains
{
    public class CustomRegistrationTest
    {
        const string firstName = "Juan";
        const string lastName = "Dela Cruz";
        [Fact]
        public void Customer_Throw_When_Email_Is_Invalid()
        {
            // Arrange
            string invalidEmail = "invalid-email.com";
            

            // Act // Assert
            Assert.Throws<ArgumentException>(() => new Customer( null, invalidEmail)
            {
                FirstName = firstName,
                LastName = lastName
            });
        } 

        [Fact]
        public void Customer_Throw_When_PhoneNumberAndEmail_Are_Both_Missing()
        {
            // Arrange

            // Act // Assert
            Assert.Throws<ArgumentNullException>(() => new Customer( null, null)
            {
                FirstName = firstName,
                LastName = lastName
            });
        }
    }
}