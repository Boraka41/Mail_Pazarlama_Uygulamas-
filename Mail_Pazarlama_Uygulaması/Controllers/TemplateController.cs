using Mail_Pazarlama_Uygulaması.Services;
using Microsoft.AspNetCore.Mvc;

namespace Mail_Pazarlama_Uygulaması.Controllers
{
    [Route("template")]
    public class TemplateController : Controller
    {
        private readonly TemplateService _templateService;
        private readonly UserService _userService;
        private readonly ILogger<TemplateController> _logger;

        public TemplateController(
            TemplateService templateService,
            UserService userService,
            ILogger<TemplateController> logger)
        {
            _templateService = templateService;
            _userService = userService;
            _logger = logger;
        }

        // Session kontrolü
        private int? GetUserId()
        {
            return HttpContext.Session.GetInt32("UserId");
        }

        // GET: /template 
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var userId = GetUserId();
            if (userId == null)
            {
                _logger.LogWarning(" Unauthorized template access attempt");
                return RedirectToAction("Login", "Auth");
            }

            try
            {
                var user = await _userService.GetUserByIdAsync(userId.Value);
                ViewBag.UserName = user != null 
                    ? $"{user.FirstName} {user.LastName}" 
                    : "Kullanıcı";

                var templates = await _templateService.GetTemplatesByUserIdAsync(userId.Value);

                ViewBag.TotalTemplates = templates.Count;
                ViewBag.ActiveTemplates = templates.Count(t => t.IsActive);
                ViewBag.PassiveTemplates = templates.Count(t => !t.IsActive);
                ViewBag.UsedTemplates = templates.Count(t => t.HasSentEmail);

                _logger.LogInformation($" Template list viewed by User {userId.Value}. Total: {templates.Count}");

                return View(templates);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, " Error loading templates for User {UserId}", userId.Value);
                TempData["ErrorMessage"] = "Şablonlar yüklenirken bir hata oluştu!";
                return View(new List<Mail_Pazarlama_Uygulaması.Models.Templates>());
            }
        }

        // POST: /template/add
        [HttpPost("add")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(string title, string htmlContent)
        {
            var userId = GetUserId();
            if (userId == null)
            {
                _logger.LogWarning(" Unauthorized add attempt");
                return RedirectToAction("Login", "Auth");
            }

            try
            {
                if (string.IsNullOrWhiteSpace(title))
                {
                    TempData["ErrorMessage"] = "️ Şablon başlığı boş olamaz!";
                    return RedirectToAction("Index");
                }

                if (string.IsNullOrWhiteSpace(htmlContent) || htmlContent == "<p><br></p>")
                {
                    TempData["ErrorMessage"] = "️ Şablon içeriği boş olamaz!";
                    return RedirectToAction("Index");
                }

                var template = await _templateService.AddTemplateAsync(
                    userId.Value, 
                    title, 
                    htmlContent
                );

                _logger.LogInformation($" Template added: '{title}' (ID: {template.Id}) by User {userId.Value}");
                TempData["SuccessMessage"] = $"✅ '{title}' şablonu başarıyla oluşturuldu!";
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning($"️ Validation error: {ex.Message}");
                TempData["ErrorMessage"] = ex.Message;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, " Error adding template for User {UserId}", userId.Value);
                TempData["ErrorMessage"] = "Şablon eklenirken bir hata oluştu!";
            }

            return RedirectToAction("Index");
        }

        // POST: /template/delete
        [HttpPost("delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = GetUserId();
            if (userId == null)
            {
                _logger.LogWarning("️ Unauthorized delete attempt");
                return RedirectToAction("Login", "Auth");
            }

            try
            {
                await _templateService.DeleteTemplateAsync(id, userId.Value);
                
                _logger.LogInformation($" Template {id} deleted by User {userId.Value}");
                TempData["SuccessMessage"] = " Şablon başarıyla silindi!";
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning($"️ Cannot delete template {id}: {ex.Message}");
                TempData["ErrorMessage"] = ex.Message;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, " Error deleting template {TemplateId} by User {UserId}", id, userId.Value);
                TempData["ErrorMessage"] = "Şablon silinirken bir hata oluştu!";
            }

            return RedirectToAction("Index");
        }

        // POST: /template/togglestatus
        [HttpPost("togglestatus")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            var userId = GetUserId();
            if (userId == null)
            {
                _logger.LogWarning("️ Unauthorized toggle status attempt");
                return RedirectToAction("Login", "Auth");
            }

            try
            {
                await _templateService.ToggleTemplateStatusAsync(id, userId.Value);
                
                _logger.LogInformation($" Template {id} status toggled by User {userId.Value}");
                TempData["SuccessMessage"] = " Şablon durumu güncellendi!";
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning($" Cannot toggle template {id}: {ex.Message}");
                TempData["ErrorMessage"] = ex.Message;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, " Error toggling template {TemplateId} status by User {UserId}", id, userId.Value);
                TempData["ErrorMessage"] = "Durum güncellenirken bir hata oluştu!";
            }

            return RedirectToAction("Index");
        }

        // GET: /template/preview/{id} (Bonus: Şablon önizleme)
        [HttpGet("preview/{id}")]
        public async Task<IActionResult> Preview(int id)
        {
            var userId = GetUserId();
            if (userId == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            try
            {
                var template = await _templateService.GetTemplateByIdAsync(id, userId.Value);
                
                if (template == null)
                {
                    TempData["ErrorMessage"] = "Şablon bulunamadı!";
                    return RedirectToAction("Index");
                }

                return Content(template.HtmlContent, "text/html");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, " Error previewing template {TemplateId}", id);
                return Content("<h1>Önizleme Hatası</h1><p>Şablon yüklenemedi.</p>", "text/html");
            }
        }
    }
}
