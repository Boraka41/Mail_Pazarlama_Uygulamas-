using Mail_Pazarlama_Uygulaması.Models;
using Mail_Pazarlama_Uygulaması.Services;
using Microsoft.AspNetCore.Mvc;
using Mail_Pazarlama_Uygulaması.Requests;

namespace Mail_Pazarlama_Uygulaması.Controllers
{
    [Route("auth")]
    public class AuthController : Controller
    {
        private readonly EmailService _emailService;
        private readonly UserService _userService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(
            EmailService emailService, 
            UserService userService,
            ILogger<AuthController> logger)
        {
            _emailService = emailService;
            _userService = userService;
            _logger = logger;
        }

        [HttpGet("register")]
        public IActionResult Register()
        {
            return View("register");
        }

        [HttpPost("register")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register([FromForm] RegisterRequest registerRequest)
        {
            if (!ModelState.IsValid)
            {
                return View("register", registerRequest);
            }

            try
            {
                _logger.LogInformation($"Registration attempt: {registerRequest.Email}");
                
                var createdUser = await _userService.RegisterUserAsync(registerRequest);

                _logger.LogInformation($"User registered: {createdUser.Email}");

                TempData["SuccessMessage"] = "Kayıt başarıyla tamamlandı. Lütfen e-posta adresinizi onaylayın.";
                return RedirectToAction("Login", "Auth");
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning($"Registration error: {ex.Message}");
                ModelState.AddModelError(string.Empty, ex.Message);
                return View("register", registerRequest);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Registration failed: {ex.Message}");
                ModelState.AddModelError(string.Empty, "Kayıt işlemi sırasında bir hata oluştu. Lütfen tekrar deneyin.");
                return View("register", registerRequest);
            }
        }

        [HttpGet("verify-email")]
        public async Task<IActionResult> VerifyEmail([FromQuery] string token) 
        {
            try
            {
                _logger.LogInformation($" Email verification: {token}");
        
                if (string.IsNullOrEmpty(token))
                {
                    _logger.LogWarning("Token boş!");
                    TempData["ErrorMessage"] = "Geçersiz doğrulama linki!";
                    return RedirectToAction("Login", "Auth");
                }

                var user = await _userService.VerifyEmailByTokenAsync(token);
        
                _logger.LogInformation($" Email verified: {user.Email}");
        
                TempData["SuccessMessage"] = "Hesabınız başarıyla doğrulandı. Giriş yapabilirsiniz.";
                return RedirectToAction("Login", "Auth");
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning($"️ Verification failed: {ex.Message}");
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction("Login", "Auth");
            }
            catch (Exception ex)
            {
                _logger.LogError($" Verification error: {ex.Message}");
                TempData["ErrorMessage"] = "E-posta doğrulama sırasında bir hata oluştu.";
                return RedirectToAction("Login", "Auth");
            }
        }
        
        // Giriş formu göster
        [HttpGet("login")]
        public IActionResult Login()
        {
            return View("login");
        }

        [HttpPost("login")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("️ Login validation failed");
                return View("login", model);
            }

            try
            {
                _logger.LogInformation($" Login attempt: {model.Email}");
                
                // Kullanıcı kontrolü
                var users = await _userService.GetAllUsersAsync();
                var existingUser = users.FirstOrDefault(u => u.Email.ToLower() == model.Email.ToLower());

                if (existingUser == null)
                {
                    _logger.LogWarning($"️ User not found: {model.Email}");
                    ModelState.AddModelError("", "E-posta veya şifre hatalı!");
                    return View("login", model);
                }

                _logger.LogInformation($" User found: {existingUser.Email}");

                if (!existingUser.IsEmailVerified)
                {
                    _logger.LogWarning($" Email not verified: {existingUser.Email}");
                    ModelState.AddModelError("", "Lütfen e-posta adresinizi doğrulayın! Gelen kutunuzu kontrol edin.");
                    return View("login", model);
                }

                // Aktiflik kontrolü
                if (!existingUser.IsActive)
                {
                    _logger.LogWarning($"️ User not active: {existingUser.Email}");
                    ModelState.AddModelError("", "Hesabınız aktif değil!");
                    return View("login", model);
                }

                // Şifre kontrolü
                if (!_userService.VerifyPassword(existingUser, model.Password))
                {
                    _logger.LogWarning($"️ Wrong password: {existingUser.Email}");
                    ModelState.AddModelError("", "E-posta veya şifre hatalı!");
                    return View("login", model);
                }

                _logger.LogInformation($" Password verified: {existingUser.Email}");

                // Session oluştur
                HttpContext.Session.SetInt32("UserId", existingUser.Id);
                HttpContext.Session.SetString("UserEmail", existingUser.Email);
                HttpContext.Session.SetString("UserName", $"{existingUser.FirstName} {existingUser.LastName}");

                await HttpContext.Session.CommitAsync();

                _logger.LogInformation($" Login successful: {existingUser.Email}");
                
                return Redirect("/Home/Index");
            }
            catch (Exception ex)
            {
                _logger.LogError($" Login error: {ex.Message}");
                ModelState.AddModelError("", "Giriş işlemi sırasında bir hata oluştu.");
                return View("login", model);
            }
        }


        // Çıkış işlemi
        [HttpGet("logout")]
        public IActionResult Logout()
        {
            _logger.LogInformation($" Logout: {HttpContext.Session.GetString("UserEmail")}");
            
            HttpContext.Session.Clear();
            TempData["SuccessMessage"] = "Başarıyla çıkış yaptınız.";
            return RedirectToAction("Login");
        }

        // Şifremi unuttum formu göster
        [HttpGet("forgot-password")]
        public IActionResult ForgotPassword()
        {
            return View("ForgotPassword");
        }

        // Şifremi unuttum işlemi
        [HttpPost("forgot-password")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword([FromForm] ForgotPasswordRequest request)
        {
            if (!ModelState.IsValid)
            {
                return View("ForgotPassword", request);
            }

            try
            {
                _logger.LogInformation($" Forgot password request: {request.Email}");
                
                var user = await _userService.GetUserByEmailAsync(request.Email);
                
                if (user == null)
                {
                    _logger.LogWarning($"️ User not found: {request.Email}");
                    // Güvenlik: Kullanıcı bulunamasa bile başarılı mesaj göster
                    TempData["SuccessMessage"] = "Eğer bu e-posta kayıtlıysa, şifre sıfırlama linki gönderildi.";
                    return RedirectToAction("Login", "Auth");
                }

                _logger.LogInformation($" User found: {user.Email} (ID: {user.Id})");

                // Şifre sıfırlama maili gönder
                await _emailService.SendPasswordResetEmailAsync(
                    user.Email, 
                    $"{user.FirstName} {user.LastName}", 
                    user.Id
                );

                _logger.LogInformation($" Password reset email sent: {user.Email}");

                TempData["SuccessMessage"] = "Şifre sıfırlama linki e-posta adresinize gönderildi.";
                return RedirectToAction("Login", "Auth");
            }
            catch (Exception ex)
            {
                _logger.LogError($" Forgot password error: {ex.Message}\n{ex.StackTrace}");
                ModelState.AddModelError(string.Empty, "E-posta gönderilirken bir hata oluştu. Lütfen tekrar deneyin.");
                return View("ForgotPassword", request);
            }
        }

        // Şifre sıfırlama formu göster
        [HttpGet("reset-password")]
        public async Task<IActionResult> ResetPassword([FromQuery] int token)
        {
            try
            {
                _logger.LogInformation($" Reset password page: token={token}");
                
                var user = await _userService.GetUserByIdAsync(token);
        
                if (user == null)
                {
                    _logger.LogWarning($"️ Invalid token: {token}");
                    TempData["ErrorMessage"] = "Geçersiz şifre sıfırlama linki.";
                    return RedirectToAction("Login", "Auth");
                }

                _logger.LogInformation($" Valid token for user: {user.Email}");

                var model = new ResetPasswordRequest
                {
                    Token = token
                };

                return View("ResetPassword", model);
            }
            catch (Exception ex)
            {
                _logger.LogError($" Reset password page error: {ex.Message}");
                TempData["ErrorMessage"] = "Bir hata oluştu. Lütfen tekrar deneyin.";
                return RedirectToAction("Login", "Auth");
            }
        }

        // Şifre sıfırlama işlemi
        [HttpPost("reset-password")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword([FromForm] ResetPasswordRequest model)
        {
            if (!ModelState.IsValid)
            {
                return View("ResetPassword", model);
            }

            try
            {
                _logger.LogInformation($"🔓 Reset password attempt: token={model.Token}");
                
                var user = await _userService.GetUserByIdAsync(model.Token);
        
                if (user == null)
                {
                    _logger.LogWarning($"⚠️ Invalid token: {model.Token}");
                    TempData["ErrorMessage"] = "Geçersiz şifre sıfırlama linki.";
                    return RedirectToAction("Login", "Auth");
                }

                _logger.LogInformation($"✅ Resetting password for: {user.Email}");

                // Şifreyi güncelle
                await _userService.UpdateUserPasswordAsync(user.Id, model.NewPassword);

                _logger.LogInformation($"✅ Password reset successful: {user.Email}");

                TempData["SuccessMessage"] = "Şifreniz başarıyla güncellendi. Giriş yapabilirsiniz.";
                return RedirectToAction("Login", "Auth");
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning($"⚠️ Password reset validation error: {ex.Message}");
                ModelState.AddModelError(string.Empty, ex.Message);
                return View("ResetPassword", model);
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ Password reset error: {ex.Message}\n{ex.StackTrace}");
                ModelState.AddModelError(string.Empty, "Şifre sıfırlama işlemi sırasında bir hata oluştu.");
                return View("ResetPassword", model);
            }
        }
    }
}
