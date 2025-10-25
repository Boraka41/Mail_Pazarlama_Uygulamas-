using System.ComponentModel.DataAnnotations;

namespace Mail_Pazarlama_Uygulaması.Requests
{
    public class ForgotPasswordRequest
    {
        [Required(ErrorMessage = "E-posta adresi gereklidir")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz")]
        [Display(Name = "E-posta Adresi")]
        public string Email { get; set; } = string.Empty;
    }
}