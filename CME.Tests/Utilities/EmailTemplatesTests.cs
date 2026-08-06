using CME.Model;
using CME.Utilities;
using System;
using Xunit;

namespace CME.Tests.Utilities
{
    public class EmailTemplatesTests
    {
        [Fact]
        public void BuildAdminUserCreateEmail_ReturnsValidHtml()
        {
            var user = new User
            {
                Id = "U1001",
                Email = "dr.test@cme.com",
                Prefix = "Dr",
                FirstName = "PravinTesting_20260806_John",
                LastName = "PravinTesting_20260806_Doe",
                UserRole = "Doctor",
                IsActive = true,
                City = "Mumbai",
                State = "Maharashtra",
                Country = "India"
            };

            var html = EmailTemplates.BuildAdminUserCreateEmail(user, "admin@cme.com");

            Assert.NotNull(html);
            Assert.Contains("USER CREATION AUDIT", html);
            Assert.Contains("dr.test@cme.com", html);
            Assert.Contains("PravinTesting_20260806_John", html);
            Assert.Contains("admin@cme.com", html);
        }

        [Fact]
        public void BuildAdminUserUpdateEmail_ReturnsValidHtml()
        {
            var user = new User
            {
                Id = "U1001",
                Email = "dr.test@cme.com",
                Prefix = "Dr",
                FirstName = "PravinTesting_20260806_John",
                LastName = "PravinTesting_20260806_Doe_Updated",
                UserRole = "Doctor",
                IsActive = true
            };

            var html = EmailTemplates.BuildAdminUserUpdateEmail(user, "admin@cme.com");

            Assert.NotNull(html);
            Assert.Contains("USER UPDATE AUDIT", html);
            Assert.Contains("dr.test@cme.com", html);
        }

        [Fact]
        public void BuildAdminUserDeleteEmail_ReturnsValidHtml()
        {
            var user = new User
            {
                Id = "U1001",
                Email = "dr.test@cme.com",
                Prefix = "Dr",
                FirstName = "PravinTesting_20260806_John",
                LastName = "PravinTesting_20260806_Doe",
                UserRole = "Doctor"
            };

            var html = EmailTemplates.BuildAdminUserDeleteEmail(user, "admin@cme.com");

            Assert.NotNull(html);
            Assert.Contains("USER DELETION AUDIT", html);
            Assert.Contains("dr.test@cme.com", html);
        }

        [Fact]
        public void BuildAdminCmeCreateEmail_ReturnsValidHtml()
        {
            var cme = new CMEModel
            {
                CMEId = "PravinTesting_20260806_CME_100",
                Title = "PravinTesting_20260806_Cardiology_Symposium",
                Credits = 6,
                TotalSeats = 100,
                StartDate = DateTime.UtcNow,
                EndDate = DateTime.UtcNow.AddDays(2),
                Organizer = new Organizer { Email = "organizer@cme.org" }
            };

            var html = EmailTemplates.BuildAdminCmeCreateEmail(cme, "admin@cme.com");

            Assert.NotNull(html);
            Assert.Contains("CME CREATION AUDIT", html);
            Assert.Contains("PravinTesting_20260806_CME_100", html);
            Assert.Contains("PravinTesting_20260806_Cardiology_Symposium", html);
        }

        [Fact]
        public void BuildAdminCmeUpdateEmail_ReturnsValidHtml()
        {
            var cme = new CMEModel
            {
                CMEId = "PravinTesting_20260806_CME_100",
                Title = "PravinTesting_20260806_Cardiology_Symposium_Updated",
                Credits = 8,
                TotalSeats = 150,
                IsActive = true
            };

            var html = EmailTemplates.BuildAdminCmeUpdateEmail(cme, "admin@cme.com");

            Assert.NotNull(html);
            Assert.Contains("CME UPDATE AUDIT", html);
            Assert.Contains("PravinTesting_20260806_CME_100", html);
        }

        [Fact]
        public void BuildAdminCmeDeleteEmail_ReturnsValidHtml()
        {
            var cme = new CMEModel
            {
                CMEId = "PravinTesting_20260806_CME_100",
                Title = "PravinTesting_20260806_Cardiology_Symposium"
            };

            var html = EmailTemplates.BuildAdminCmeDeleteEmail(cme, "admin@cme.com");

            Assert.NotNull(html);
            Assert.Contains("CME DELETION AUDIT", html);
            Assert.Contains("PravinTesting_20260806_CME_100", html);
        }

        [Fact]
        public void BuildAdminRegistrationCreateEmail_ReturnsValidHtml()
        {
            var reg = new CMERegistrationByUser
            {
                Id = "REG1001",
                CMEId = "PravinTesting_20260806_CME_100",
                EmailId = "dr.test@cme.com",
                IsCMEAttended = true
            };

            var html = EmailTemplates.BuildAdminRegistrationCreateEmail(reg, "admin@cme.com");

            Assert.NotNull(html);
            Assert.Contains("REGISTRATION CREATION AUDIT", html);
            Assert.Contains("PravinTesting_20260806_CME_100", html);
            Assert.Contains("dr.test@cme.com", html);
        }

        [Fact]
        public void BuildAdminRegistrationUpdateEmail_ReturnsValidHtml()
        {
            var reg = new CMERegistrationByUser
            {
                Id = "REG1001",
                CMEId = "PravinTesting_20260806_CME_100",
                EmailId = "dr.test@cme.com",
                IsCMEAttended = true
            };

            var html = EmailTemplates.BuildAdminRegistrationUpdateEmail(reg, "admin@cme.com");

            Assert.NotNull(html);
            Assert.Contains("REGISTRATION UPDATE AUDIT", html);
            Assert.Contains("REG1001", html);
        }

        [Fact]
        public void BuildAdminRegistrationDeleteEmail_ReturnsValidHtml()
        {
            var reg = new CMERegistrationByUser
            {
                Id = "REG1001",
                CMEId = "PravinTesting_20260806_CME_100",
                EmailId = "dr.test@cme.com"
            };

            var html = EmailTemplates.BuildAdminRegistrationDeleteEmail(reg, "admin@cme.com");

            Assert.NotNull(html);
            Assert.Contains("REGISTRATION DELETION AUDIT", html);
            Assert.Contains("REG1001", html);
        }

        [Fact]
        public void BuildSystemErrorEmail_ReturnsValidHtml()
        {
            var ex = new InvalidOperationException("Test exception message for email template");
            var html = EmailTemplates.BuildSystemErrorEmail("/api/Admin/users/create", "POST", ex);

            Assert.NotNull(html);
            Assert.Contains("ERROR TRACE LOGGED", html);
            Assert.Contains("Test exception message for email template", html);
            Assert.Contains("POST /api/Admin/users/create", html);
        }
    }
}
