using CME.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace CME.Utilities
{
    public static class EmailTemplates
    {
        // ======================================================
        // BASE HTML CONTAINER TEMPLATE WITH MODERN STYLING
        // ======================================================
        private static string WrapInTemplate(string title, string bannerColor, string iconHeader, string contentHtml)
        {
            var sb = new StringBuilder();
            sb.AppendLine("<!DOCTYPE html>");
            sb.AppendLine("<html>");
            sb.AppendLine("<head>");
            sb.AppendLine("  <meta charset='utf-8'>");
            sb.AppendLine("  <meta name='viewport' content='width=device-width, initial-scale=1.0'>");
            sb.AppendLine($"  <title>{title}</title>");
            sb.AppendLine("</head>");
            sb.AppendLine("<body style='margin:0; padding:0; background-color:#f4f6f9; font-family:-apple-system, BlinkMacSystemFont, \"Segoe UI\", Roboto, Helvetica, Arial, sans-serif;'>");
            sb.AppendLine("  <table width='100%' cellpadding='0' cellspacing='0' style='background-color:#f4f6f9; padding:30px 10px;'>");
            sb.AppendLine("    <tr>");
            sb.AppendLine("      <td align='center'>");
            sb.AppendLine("        <table width='600' cellpadding='0' cellspacing='0' style='background-color:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 6px 18px rgba(0,0,0,0.06); border:1px solid #e2e8f0;'>");
            
            // Header Banner
            sb.AppendLine($"          <tr><td style='background-color:{bannerColor}; padding:25px; text-align:center;'>");
            sb.AppendLine($"            <h1 style='color:#ffffff; margin:0; font-size:22px; font-weight:700; text-transform:uppercase; letter-spacing:0.5px;'>{iconHeader}</h1>");
            sb.AppendLine("          </td></tr>");

            // Main Body Content
            sb.AppendLine("          <tr><td style='padding:30px;'>");
            sb.AppendLine(contentHtml);
            sb.AppendLine("          </td></tr>");

            // Footer
            sb.AppendLine("          <tr><td style='background-color:#f8fafc; padding:20px; text-align:center; border-top:1px solid #e2e8f0; font-size:12px; color:#64748b;'>");
            sb.AppendLine("            <p style='margin:0 0 5px 0;'><strong>CME Event Management Platform</strong></p>");
            sb.AppendLine($"            <p style='margin:0;'>System Timestamp: {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss UTC}</p>");
            sb.AppendLine("          </td></tr>");

            sb.AppendLine("        </table>");
            sb.AppendLine("      </td>");
            sb.AppendLine("    </tr>");
            sb.AppendLine("  </table>");
            sb.AppendLine("</body>");
            sb.AppendLine("</html>");
            return sb.ToString();
        }

        private static string BuildTable(Dictionary<string, string> data)
        {
            var sb = new StringBuilder();
            sb.AppendLine("<table width='100%' cellpadding='8' cellspacing='0' style='border-collapse:collapse; margin-top:15px; font-size:14px;'>");
            int count = 0;
            foreach (var kvp in data)
            {
                var bg = (count++ % 2 == 0) ? "#f8fafc" : "#ffffff";
                sb.AppendLine($"<tr style='background-color:{bg}; border-bottom:1px solid #edf2f7;'>");
                sb.AppendLine($"  <td style='padding:10px; font-weight:600; color:#334155; width:38%;'>{kvp.Key}</td>");
                sb.AppendLine($"  <td style='padding:10px; color:#0f172a;'>{kvp.Value}</td>");
                sb.AppendLine("</tr>");
            }
            sb.AppendLine("</table>");
            return sb.ToString();
        }

        // ======================================================
        // 1. ADMIN USER CREATE TEMPLATE
        // ======================================================
        public static string BuildAdminUserCreateEmail(User user, string adminEmail)
        {
            var details = new Dictionary<string, string>
            {
                { "User ID", user.Id },
                { "Email Address", user.Email },
                { "Full Name", $"{user.Prefix} {user.FirstName} {user.LastName}" },
                { "User Role", user.UserRole },
                { "Account Status", user.IsActive ? "Active / Approved" : "Pending Approval" },
                { "Mobile Number", user.Mobile ?? "N/A" },
                { "Specialization", user.Specialization ?? "N/A" },
                { "Hospital / Clinic", user.HospitalOrClinic ?? "N/A" },
                { "License Number", user.LicenseNumber ?? "N/A" },
                { "Organization Name", user.OrganizationName ?? "N/A" },
                { "City / State / Country", $"{user.City}, {user.State}, {user.Country}" },
                { "Created By (Admin)", string.IsNullOrWhiteSpace(adminEmail) ? "System Admin" : adminEmail },
                { "Created Timestamp", DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss UTC") }
            };

            var body = $@"
            <h3 style='color:#0f172a; margin-top:0;'>👤 New User Account Created by Administrator</h3>
            <p style='color:#475569; font-size:14px;'>Administrator <strong>{adminEmail ?? "System Admin"}</strong> has created a new user account on the CME Platform.</p>
            {BuildTable(details)}
            <div style='margin-top:20px; background-color:#eff6ff; border-left:4px solid #3b82f6; padding:12px; font-size:13px; color:#1e40af;'>
                <strong>Audit Note:</strong> User account credentials and profile details registered in database.
            </div>";

            return WrapInTemplate("Admin Action: User Created", "#2563eb", "👤 USER CREATION AUDIT", body);
        }

        // ======================================================
        // 2. ADMIN USER UPDATE TEMPLATE
        // ======================================================
        public static string BuildAdminUserUpdateEmail(User user, string adminEmail)
        {
            var details = new Dictionary<string, string>
            {
                { "User ID", user.Id },
                { "Email Address", user.Email },
                { "Full Name", $"{user.Prefix} {user.FirstName} {user.LastName}" },
                { "User Role", user.UserRole },
                { "Account Status", user.IsActive ? "Active" : "Inactive" },
                { "Mobile Number", user.Mobile ?? "N/A" },
                { "Specialization", user.Specialization ?? "N/A" },
                { "Updated By (Admin)", string.IsNullOrWhiteSpace(adminEmail) ? "System Admin" : adminEmail },
                { "Updated Timestamp", DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss UTC") }
            };

            var body = $@"
            <h3 style='color:#0f172a; margin-top:0;'>✏️ User Account Updated by Administrator</h3>
            <p style='color:#475569; font-size:14px;'>User profile <strong>{user.Email}</strong> has been updated by administrator <strong>{adminEmail ?? "System Admin"}</strong>.</p>
            {BuildTable(details)}
            <div style='margin-top:20px; background-color:#f0fdf4; border-left:4px solid #22c55e; padding:12px; font-size:13px; color:#166534;'>
                <strong>Audit Note:</strong> Profile modification completed successfully.
            </div>";

            return WrapInTemplate("Admin Action: User Updated", "#059669", "✏️ USER UPDATE AUDIT", body);
        }

        // ======================================================
        // 3. ADMIN USER DELETE TEMPLATE
        // ======================================================
        public static string BuildAdminUserDeleteEmail(User user, string adminEmail)
        {
            var details = new Dictionary<string, string>
            {
                { "User ID", user.Id },
                { "Email Address", user.Email },
                { "Full Name", $"{user.Prefix} {user.FirstName} {user.LastName}" },
                { "User Role", user.UserRole },
                { "Deleted By (Admin)", string.IsNullOrWhiteSpace(adminEmail) ? "System Admin" : adminEmail },
                { "Deleted Timestamp", DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss UTC") }
            };

            var body = $@"
            <h3 style='color:#991b1b; margin-top:0;'>🗑️ User Account Deleted by Administrator</h3>
            <p style='color:#475569; font-size:14px;'>User account <strong>{user.Email}</strong> has been permanently removed by administrator <strong>{adminEmail ?? "System Admin"}</strong>.</p>
            {BuildTable(details)}
            <div style='margin-top:20px; background-color:#fef2f2; border-left:4px solid #ef4444; padding:12px; font-size:13px; color:#991b1b;'>
                <strong>Security Alert:</strong> User account purged from database.
            </div>";

            return WrapInTemplate("Admin Action: User Deleted", "#dc2626", "🗑️ USER DELETION AUDIT", body);
        }

        // ======================================================
        // 4. USER ACCOUNT SELF-DELETE TEMPLATE
        // ======================================================
        public static string BuildUserAccountDeleteEmail(User user)
        {
            var details = new Dictionary<string, string>
            {
                { "User ID", user.Id },
                { "Email Address", user.Email },
                { "Full Name", $"{user.Prefix} {user.FirstName} {user.LastName}" },
                { "User Role", user.UserRole },
                { "Deleted Timestamp", DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss UTC") }
            };

            var body = $@"
            <h3 style='color:#991b1b; margin-top:0;'>🗑️ User Account Deletion Confirmation</h3>
            <p style='color:#475569; font-size:14px;'>Your account <strong>{user.Email}</strong> has been deleted successfully.</p>
            {BuildTable(details)}
            <div style='margin-top:20px; background-color:#fef2f2; border-left:4px solid #ef4444; padding:12px; font-size:13px; color:#991b1b;'>
                <strong>Notice:</strong> Your personal information and account access have been removed.
            </div>";

            return WrapInTemplate("User Account Deleted", "#dc2626", "🗑️ ACCOUNT DELETION NOTICE", body);
        }

        // ======================================================
        // 5. ADMIN CME EVENT CREATE TEMPLATE
        // ======================================================
        public static string BuildAdminCmeCreateEmail(CMEModel cme, string adminEmail)
        {
            var details = new Dictionary<string, string>
            {
                { "CME ID", cme.CMEId },
                { "Event Title", cme.Title },
                { "CME Credits", cme.Credits.ToString() },
                { "Total Seats", cme.TotalSeats.ToString() },
                { "Start Date", cme.StartDate.ToString("yyyy-MM-dd HH:mm UTC") },
                { "End Date", cme.EndDate.ToString("yyyy-MM-dd HH:mm UTC") },
                { "Specialities", cme.Speciality != null ? string.Join(", ", cme.Speciality) : "N/A" },
                { "Venue Address", cme.Location?.Address ?? "N/A" },
                { "Venue City/State", $"{cme.Location?.City}, {cme.Location?.State}" },
                { "Organizer Email", cme.Organizer?.Email ?? "N/A" },
                { "Created By (Admin)", string.IsNullOrWhiteSpace(adminEmail) ? "System Admin" : adminEmail },
                { "Created Timestamp", DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss UTC") }
            };

            var body = $@"
            <h3 style='color:#0f172a; margin-top:0;'>📅 New CME Event Created by Administrator</h3>
            <p style='color:#475569; font-size:14px;'>CME Event <strong>{cme.Title}</strong> (ID: {cme.CMEId}) has been added by administrator <strong>{adminEmail ?? "System Admin"}</strong>.</p>
            {BuildTable(details)}
            <div style='margin-top:20px; background-color:#faf5ff; border-left:4px solid #a855f7; padding:12px; font-size:13px; color:#6b21a8;'>
                <strong>Audit Note:</strong> Event details saved into database.
            </div>";

            return WrapInTemplate("Admin Action: CME Event Created", "#7c3aed", "📅 CME CREATION AUDIT", body);
        }

        // ======================================================
        // 6. ADMIN CME EVENT UPDATE TEMPLATE
        // ======================================================
        public static string BuildAdminCmeUpdateEmail(CMEModel cme, string adminEmail)
        {
            var details = new Dictionary<string, string>
            {
                { "CME ID", cme.CMEId },
                { "Event Title", cme.Title },
                { "CME Credits", cme.Credits.ToString() },
                { "Total Seats", cme.TotalSeats.ToString() },
                { "Active Status", cme.IsActive ? "Active" : "Inactive" },
                { "Updated By (Admin)", string.IsNullOrWhiteSpace(adminEmail) ? "System Admin" : adminEmail },
                { "Updated Timestamp", DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss UTC") }
            };

            var body = $@"
            <h3 style='color:#0f172a; margin-top:0;'>✏️ CME Event Updated by Administrator</h3>
            <p style='color:#475569; font-size:14px;'>CME Event <strong>{cme.Title}</strong> (ID: {cme.CMEId}) has been updated by administrator <strong>{adminEmail ?? "System Admin"}</strong>.</p>
            {BuildTable(details)}
            <div style='margin-top:20px; background-color:#eff6ff; border-left:4px solid #3b82f6; padding:12px; font-size:13px; color:#1e40af;'>
                <strong>Audit Note:</strong> Event record updated in database.
            </div>";

            return WrapInTemplate("Admin Action: CME Event Updated", "#2563eb", "✏️ CME UPDATE AUDIT", body);
        }

        // ======================================================
        // 7. ADMIN CME EVENT DELETE TEMPLATE
        // ======================================================
        public static string BuildAdminCmeDeleteEmail(CMEModel cme, string adminEmail)
        {
            var details = new Dictionary<string, string>
            {
                { "CME ID", cme.CMEId },
                { "Event Title", cme.Title },
                { "Deleted By (Admin)", string.IsNullOrWhiteSpace(adminEmail) ? "System Admin" : adminEmail },
                { "Deleted Timestamp", DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss UTC") }
            };

            var body = $@"
            <h3 style='color:#991b1b; margin-top:0;'>🗑️ CME Event Deleted by Administrator</h3>
            <p style='color:#475569; font-size:14px;'>CME Event <strong>{cme.Title}</strong> (ID: {cme.CMEId}) has been deleted by administrator <strong>{adminEmail ?? "System Admin"}</strong>.</p>
            {BuildTable(details)}
            <div style='margin-top:20px; background-color:#fef2f2; border-left:4px solid #ef4444; padding:12px; font-size:13px; color:#991b1b;'>
                <strong>Security Alert:</strong> CME Event deleted from database.
            </div>";

            return WrapInTemplate("Admin Action: CME Event Deleted", "#b91c1c", "🗑️ CME DELETION AUDIT", body);
        }

        // ======================================================
        // 8. ADMIN REGISTRATION CREATE TEMPLATE
        // ======================================================
        public static string BuildAdminRegistrationCreateEmail(CMERegistrationByUser reg, string adminEmail)
        {
            var payment = (reg.PaymentDetails != null && reg.PaymentDetails.Count > 0) ? reg.PaymentDetails[0] : null;

            var details = new Dictionary<string, string>
            {
                { "Registration ID", reg.Id },
                { "CME ID", reg.CMEId },
                { "User Email", reg.EmailId },
                { "Payment Status", payment?.Status.ToString() ?? "Confirmed" },
                { "Mode of Payment", payment?.ModeOfPayment ?? "NetBanking" },
                { "Transaction ID", payment?.TransactionId ?? "N/A" },
                { "Amount Paid", payment != null ? $"₹{payment.Amount}" : "₹0" },
                { "Attendance Status", reg.IsCMEAttended ? "Attended" : "Not Attended" },
                { "Created By (Admin)", string.IsNullOrWhiteSpace(adminEmail) ? "System Admin" : adminEmail },
                { "Created Timestamp", DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss UTC") }
            };

            var body = $@"
            <h3 style='color:#0f172a; margin-top:0;'>📝 CME Registration Created by Administrator</h3>
            <p style='color:#475569; font-size:14px;'>Registration for Doctor <strong>{reg.EmailId}</strong> on CME <strong>{reg.CMEId}</strong> was added by administrator <strong>{adminEmail ?? "System Admin"}</strong>.</p>
            {BuildTable(details)}
            <div style='margin-top:20px; background-color:#f0fdf4; border-left:4px solid #22c55e; padding:12px; font-size:13px; color:#166534;'>
                <strong>Audit Note:</strong> Registration record created in database.
            </div>";

            return WrapInTemplate("Admin Action: Registration Created", "#16a34a", "📝 REGISTRATION CREATION AUDIT", body);
        }

        // ======================================================
        // 9. ADMIN REGISTRATION UPDATE TEMPLATE
        // ======================================================
        public static string BuildAdminRegistrationUpdateEmail(CMERegistrationByUser reg, string adminEmail)
        {
            var payment = (reg.PaymentDetails != null && reg.PaymentDetails.Count > 0) ? reg.PaymentDetails[0] : null;

            var details = new Dictionary<string, string>
            {
                { "Registration ID", reg.Id },
                { "CME ID", reg.CMEId },
                { "User Email", reg.EmailId },
                { "Payment Status", payment?.Status.ToString() ?? "Confirmed" },
                { "Attendance Status", reg.IsCMEAttended ? "Attended" : "Not Attended" },
                { "Updated By (Admin)", string.IsNullOrWhiteSpace(adminEmail) ? "System Admin" : adminEmail },
                { "Updated Timestamp", DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss UTC") }
            };

            var body = $@"
            <h3 style='color:#0f172a; margin-top:0;'>✏️ CME Registration Updated by Administrator</h3>
            <p style='color:#475569; font-size:14px;'>Registration record <strong>{reg.Id}</strong> for Doctor <strong>{reg.EmailId}</strong> has been updated by administrator <strong>{adminEmail ?? "System Admin"}</strong>.</p>
            {BuildTable(details)}
            <div style='margin-top:20px; background-color:#eff6ff; border-left:4px solid #3b82f6; padding:12px; font-size:13px; color:#1e40af;'>
                <strong>Audit Note:</strong> Registration details updated in database.
            </div>";

            return WrapInTemplate("Admin Action: Registration Updated", "#2563eb", "✏️ REGISTRATION UPDATE AUDIT", body);
        }

        // ======================================================
        // 10. ADMIN REGISTRATION DELETE TEMPLATE
        // ======================================================
        public static string BuildAdminRegistrationDeleteEmail(CMERegistrationByUser reg, string adminEmail)
        {
            var details = new Dictionary<string, string>
            {
                { "Registration ID", reg.Id },
                { "CME ID", reg.CMEId },
                { "User Email", reg.EmailId },
                { "Deleted By (Admin)", string.IsNullOrWhiteSpace(adminEmail) ? "System Admin" : adminEmail },
                { "Deleted Timestamp", DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss UTC") }
            };

            var body = $@"
            <h3 style='color:#991b1b; margin-top:0;'>🗑️ CME Registration Deleted by Administrator</h3>
            <p style='color:#475569; font-size:14px;'>Registration <strong>{reg.Id}</strong> for Doctor <strong>{reg.EmailId}</strong> has been deleted by administrator <strong>{adminEmail ?? "System Admin"}</strong>.</p>
            {BuildTable(details)}
            <div style='margin-top:20px; background-color:#fef2f2; border-left:4px solid #ef4444; padding:12px; font-size:13px; color:#991b1b;'>
                <strong>Security Alert:</strong> Registration record deleted from database.
            </div>";

            return WrapInTemplate("Admin Action: Registration Deleted", "#b91c1c", "🗑️ REGISTRATION DELETION AUDIT", body);
        }

        // ======================================================
        // 11. PASSWORD RESET TOKEN REQUEST TEMPLATE
        // ======================================================
        public static string BuildPasswordResetTokenEmail(string email, string resetToken)
        {
            var details = new Dictionary<string, string>
            {
                { "Account Email", email },
                { "Reset Security Token", resetToken },
                { "Request Timestamp", DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss UTC") },
                { "Token Validity", "15 Minutes" }
            };

            var body = $@"
            <h3 style='color:#0f172a; margin-top:0;'>🔑 Password Reset Request</h3>
            <p style='color:#475569; font-size:14px;'>We received a request to reset your password for your CME Management account <strong>{email}</strong>.</p>
            <div style='background:#f8fafc; border:1px solid #cbd5e1; padding:15px; border-radius:6px; margin:20px 0; text-align:center;'>
                <p style='margin:0 0 10px; font-weight:bold; color:#334155;'>Your Security Reset Token:</p>
                <code style='font-size:20px; font-weight:bold; color:#2563eb; background:#eff6ff; padding:10px 18px; border-radius:6px; display:inline-block;'>{resetToken}</code>
            </div>
            {BuildTable(details)}
            <p style='color:#64748b; font-size:13px; margin-top:15px;'>If you did not request this password reset, please ignore this email or contact support immediately.</p>";

            return WrapInTemplate("Password Reset Request", "#2563eb", "🔑 PASSWORD RESET TOKEN", body);
        }

        // ======================================================
        // 12. PASSWORD RESET SUCCESS TEMPLATE
        // ======================================================
        public static string BuildPasswordResetSuccessEmail(string email)
        {
            var details = new Dictionary<string, string>
            {
                { "Account Email", email },
                { "Status", "Password Successfully Updated" },
                { "Updated Timestamp", DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss UTC") }
            };

            var body = $@"
            <h3 style='color:#166534; margin-top:0;'>✅ Password Reset Successful</h3>
            <p style='color:#475569; font-size:14px;'>The password for your CME account <strong>{email}</strong> was successfully updated.</p>
            {BuildTable(details)}
            <div style='margin-top:20px; background-color:#f0fdf4; border-left:4px solid #22c55e; padding:12px; font-size:13px; color:#166534;'>
                You can now log in to the portal using your new credentials.
            </div>";

            return WrapInTemplate("Password Reset Successful", "#16a34a", "✅ PASSWORD RESET COMPLETE", body);
        }

        // ======================================================
        // 13. PASSWORD RESET FAILED TEMPLATE
        // ======================================================
        public static string BuildPasswordResetFailedEmail(string email)
        {
            var details = new Dictionary<string, string>
            {
                { "Account Email", email },
                { "Status", "Password Reset Attempt Failed" },
                { "Reason", "Invalid or Expired Reset Security Token" },
                { "Attempt Timestamp", DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss UTC") }
            };

            var body = $@"
            <h3 style='color:#991b1b; margin-top:0;'>⚠️ Password Reset Failed</h3>
            <p style='color:#475569; font-size:14px;'>An attempt to reset the password for account <strong>{email}</strong> failed due to an invalid or expired security token.</p>
            {BuildTable(details)}
            <div style='margin-top:20px; background-color:#fef2f2; border-left:4px solid #ef4444; padding:12px; font-size:13px; color:#991b1b;'>
                If you still need to reset your password, please submit a new password reset request.
            </div>";

            return WrapInTemplate("Password Reset Failed", "#dc2626", "⚠️ RESET ATTEMPT FAILED", body);
        }

        // ======================================================
        // 14. SYSTEM ERROR / EXCEPTION AUDIT TEMPLATE
        // ======================================================
        public static string BuildSystemErrorEmail(string path, string method, Exception ex)
        {
            var details = new Dictionary<string, string>
            {
                { "HTTP Method & Path", $"{method} {path}" },
                { "Exception Type", ex.GetType().FullName ?? "Exception" },
                { "Error Message", ex.Message },
                { "Target Site", ex.TargetSite?.ToString() ?? "N/A" },
                { "Inner Exception", ex.InnerException != null ? $"{ex.InnerException.GetType().Name}: {ex.InnerException.Message}" : "None" },
                { "Logged Timestamp", DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss UTC") }
            };

            var body = $@"
            <h3 style='color:#991b1b; margin-top:0;'>⚠️ Critical System Exception Logged</h3>
            <p style='color:#475569; font-size:14px;'>An unhandled exception occurred during execution of <strong>{method} {path}</strong>.</p>
            {BuildTable(details)}
            <div style='margin-top:15px; font-size:12px; color:#64748b;'>
                <strong>Stack Trace Snippet:</strong>
                <pre style='background:#f1f5f9; padding:10px; border-radius:6px; overflow-x:auto; max-height:180px;'>{ex.StackTrace}</pre>
            </div>";

            return WrapInTemplate("System Exception Alert", "#dc2626", "⚠️ ERROR TRACE LOGGED", body);
        }
    }
}
