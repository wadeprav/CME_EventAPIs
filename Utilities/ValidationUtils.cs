using Microsoft.AspNetCore.Http;
using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace CME.Utilities
{
    public static class ValidationUtils
    {
        // Minimum 8 characters, at least 1 uppercase, 1 lowercase, 1 digit, 1 special character
        private static readonly Regex PasswordRegex = new Regex(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&#^()_\-+=\[\]{}|\\:;""'<>,.?/])[A-Za-z\d@$!%*?&#^()_\-+=\[\]{}|\\:;""'<>,.?/]{8,}$");
        
        // E.164 phone format: + followed by 7 to 15 digits
        private static readonly Regex E164PhoneRegex = new Regex(@"^\+[1-9]\d{6,14}$");

        // Allowed attachment extensions
        private static readonly string[] AllowedExtensions = { ".pdf", ".jpg", ".jpeg", ".png" };
        
        // 5 MB limit
        private const long MaxFileSizeBytes = 5 * 1024 * 1024;

        public static bool IsValidPassword(string password, out string errorMessage)
        {
            errorMessage = string.Empty;
            if (string.IsNullOrWhiteSpace(password))
            {
                errorMessage = "Password is required.";
                return false;
            }
            if (password.Length < 8)
            {
                errorMessage = "Password must be at least 8 characters long.";
                return false;
            }
            if (!PasswordRegex.IsMatch(password))
            {
                errorMessage = "Password must contain at least 1 uppercase letter, 1 lowercase letter, 1 number, and 1 special character.";
                return false;
            }
            return true;
        }

        public static bool IsValidE164Phone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return true; // Optional field

            return E164PhoneRegex.IsMatch(phone.Trim());
        }

        public static bool IsValidCmeDateRange(DateTime startDate, DateTime endDate, out string errorMessage)
        {
            errorMessage = string.Empty;
            if (startDate.Date > endDate.Date)
            {
                errorMessage = "CME StartDate cannot be later than EndDate.";
                return false;
            }
            if (endDate.Date < DateTime.UtcNow.Date.AddDays(-1))
            {
                errorMessage = "CME EndDate cannot be in the past.";
                return false;
            }
            return true;
        }

        public static bool IsValidCertificateFile(IFormFile file, out string errorMessage)
        {
            errorMessage = string.Empty;
            if (file == null || file.Length == 0)
            {
                errorMessage = "Uploaded file is empty or missing.";
                return false;
            }
            if (file.Length > MaxFileSizeBytes)
            {
                errorMessage = $"File '{file.FileName}' exceeds the maximum allowed size of 5 MB.";
                return false;
            }
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(ext))
            {
                errorMessage = $"File '{file.FileName}' has an invalid extension '{ext}'. Allowed extensions: .pdf, .jpg, .jpeg, .png.";
                return false;
            }
            return true;
        }
    }
}
