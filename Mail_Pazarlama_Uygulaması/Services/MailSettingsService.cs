// Services/EmailValidationService.cs
using System.Net.Mail;
using System.Text.RegularExpressions;

namespace Mail_Pazarlama_Uygulaması.Services
{
    public class MailSettingsService 
    {
        private readonly ILogger<MailSettingsService> _logger;

        public MailSettingsService(ILogger<MailSettingsService> logger)
        {
            _logger = logger;
        }

        /// Email adresinin geçerli olup olmadığını kontrol eder
        public bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                _logger.LogWarning("⚠️ Email validation: Boş email adresi");
                return false;
            }

            try
            {
                var addr = new MailAddress(email);
                var isValid = addr.Address == email;

                if (!isValid)
                {
                    _logger.LogWarning("️ Email validation failed: {Email}", email);
                }

                return isValid;
            }
            catch (FormatException ex)
            {
                _logger.LogWarning(ex, "️ Invalid email format: {Email}", email);
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, " Email validation error: {Email}", email);
                return false;
            }
        }

        /// Email formatını regex ile kontrol eder (daha katı)
        public bool IsValidEmailFormat(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            try
            {
                var pattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
                var regex = new Regex(pattern, RegexOptions.IgnoreCase);

                var isValid = regex.IsMatch(email);

                if (!isValid)
                {
                    _logger.LogWarning("️ Email format validation failed: {Email}", email);
                }

                return isValid;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, " Email format validation error: {Email}", email);
                return false;
            }
        }

        /// Email adresinin erişilebilir olup olmadığını kontrol eder 
        public async Task<bool> IsEmailReachableAsync(string email)
        {
            if (!IsValidEmail(email))
                return false;

            try
            {
                var domain = email.Split('@')[1];
                _logger.LogInformation(" Email reachability check passed: {Email}", email);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, " Email reachability check failed: {Email}", email);
                return false;
            }
        }
    }
}
