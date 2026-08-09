using CME.Utilities;
using Microsoft.AspNetCore.Http;
using Moq;
using System;
using System.IO;
using Xunit;

namespace CME.Tests.Utilities
{
    public class ValidationUtilsTests
    {
        [Theory]
        [InlineData("Pass123!", true)]
        [InlineData("ComplexP@ssw0rd!", true)]
        [InlineData("short", false)]
        [InlineData("alllowercase123!", false)]
        [InlineData("ALLUPPERCASE123!", false)]
        [InlineData("NoSpecialChar123", false)]
        public void IsValidPassword_ValidatesComplexity(string password, bool expectedResult)
        {
            // Act
            bool result = ValidationUtils.IsValidPassword(password, out string errorMessage);

            // Assert
            Assert.Equal(expectedResult, result);
            if (!expectedResult)
            {
                Assert.False(string.IsNullOrWhiteSpace(errorMessage));
            }
        }

        [Theory]
        [InlineData("+919876543210", true)]
        [InlineData("+14155552671", true)]
        [InlineData("9876543210", false)]
        [InlineData("invalid_phone", false)]
        [InlineData("", true)]
        public void IsValidE164Phone_ValidatesFormat(string phone, bool expectedResult)
        {
            // Act
            bool result = ValidationUtils.IsValidE164Phone(phone);

            // Assert
            Assert.Equal(expectedResult, result);
        }

        [Fact]
        public void IsValidCmeDateRange_StartDateAfterEndDate_ReturnsFalse()
        {
            // Arrange
            var start = DateTime.UtcNow.AddDays(10);
            var end = DateTime.UtcNow.AddDays(5);

            // Act
            bool result = ValidationUtils.IsValidCmeDateRange(start, end, out string error);

            // Assert
            Assert.False(result);
            Assert.Contains("cannot be later than EndDate", error);
        }

        [Fact]
        public void IsValidCmeDateRange_SameStartDateAndEndDate_ReturnsTrue()
        {
            // Arrange
            var sameDate = DateTime.UtcNow.Date.AddDays(5);

            // Act
            bool result = ValidationUtils.IsValidCmeDateRange(sameDate, sameDate, out string error);

            // Assert
            Assert.True(result);
            Assert.True(string.IsNullOrEmpty(error));
        }

        [Fact]
        public void IsValidCmeDateRange_ValidDates_ReturnsTrue()
        {
            // Arrange
            var start = DateTime.UtcNow.AddDays(5);
            var end = DateTime.UtcNow.AddDays(10);

            // Act
            bool result = ValidationUtils.IsValidCmeDateRange(start, end, out string error);

            // Assert
            Assert.True(result);
            Assert.True(string.IsNullOrEmpty(error));
        }

        [Fact]
        public void IsValidCertificateFile_ExceedsSizeLimit_ReturnsFalse()
        {
            // Arrange
            var fileMock = new Mock<IFormFile>();
            fileMock.Setup(f => f.FileName).Returns("large_certificate.pdf");
            fileMock.Setup(f => f.Length).Returns(6 * 1024 * 1024); // 6 MB

            // Act
            bool result = ValidationUtils.IsValidCertificateFile(fileMock.Object, out string error);

            // Assert
            Assert.False(result);
            Assert.Contains("maximum allowed size", error);
        }

        [Fact]
        public void IsValidCertificateFile_InvalidExtension_ReturnsFalse()
        {
            // Arrange
            var fileMock = new Mock<IFormFile>();
            fileMock.Setup(f => f.FileName).Returns("script.exe");
            fileMock.Setup(f => f.Length).Returns(1000);

            // Act
            bool result = ValidationUtils.IsValidCertificateFile(fileMock.Object, out string error);

            // Assert
            Assert.False(result);
            Assert.Contains("invalid extension", error);
        }

        [Fact]
        public void IsValidCertificateFile_ValidPdfFile_ReturnsTrue()
        {
            // Arrange
            var fileMock = new Mock<IFormFile>();
            fileMock.Setup(f => f.FileName).Returns("my_cme_cert.pdf");
            fileMock.Setup(f => f.Length).Returns(2 * 1024 * 1024); // 2 MB

            // Act
            bool result = ValidationUtils.IsValidCertificateFile(fileMock.Object, out string error);

            // Assert
            Assert.True(result);
            Assert.True(string.IsNullOrEmpty(error));
        }
    }
}
