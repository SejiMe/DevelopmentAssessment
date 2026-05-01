using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.common.helpers;

namespace tests.helpers
{
    public class Base64ValidatorTest 
    {
        [Fact]
        public void IsBase64String_ValidBase64_ReturnsTrue()
        {
            // Arrange
            string validBase64 = "SGVsbG8gV29ybGQh"; // "Hello World!" in Base64

            // Act
            bool result = IsValidBase64.Check(validBase64);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public void IsBase64String_InvalidBase64_ReturnsFalse()
        {
            // Arrange
            string invalidBase64 = "ThisIsNotBase64!";

            // Act
            bool result = IsValidBase64.Check(invalidBase64);

            // Assert
            Assert.False(result);
        }
    }
}