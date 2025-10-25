using Mail_Pazarlama_Uygulaması.Data;
using Mail_Pazarlama_Uygulaması.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Mail_Pazarlama_Uygulaması.Controllers
{
    [Route("report")]
    public class ReportController : Controller
    {
        private readonly AppDbContext _context;

        public ReportController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index(
            int? templateId = null,
            DateTime? startDate = null,
            DateTime? endDate = null,
            MailStatus? status = null)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var userName = HttpContext.Session.GetString("UserName");
            ViewBag.UserName = userName;

            var templates = await _context.Templates
                .Where(t => t.UserId == userId && t.IsActive)
                .OrderBy(t => t.Title)
                .ToListAsync();

            ViewBag.Templates = templates;

            var query = _context.MailSendings
                .Include(m => m.Subscriber)
                .Include(m => m.Template)
                .Where(m => m.Template.UserId == userId)
                .AsQueryable();

            if (templateId.HasValue && templateId.Value > 0)
            {
                query = query.Where(m => m.TemplateId == templateId.Value);
            }

            if (startDate.HasValue)
            {
                query = query.Where(m => m.SentAt >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                var endDateTime = endDate.Value.AddDays(1).AddSeconds(-1); 
                query = query.Where(m => m.SentAt <= endDateTime);
            }

            if (status.HasValue)
            {
                query = query.Where(m => m.Status == status.Value);
            }

            var mailSendings = await query
                .OrderByDescending(m => m.SentAt)
                .ToListAsync();

            ViewBag.TotalSent = mailSendings.Count;
            ViewBag.SuccessCount = mailSendings.Count(m => m.Status == MailStatus.Success);
            ViewBag.FailedCount = mailSendings.Count(m => m.Status == MailStatus.Failed);
            ViewBag.PendingCount = mailSendings.Count(m => m.Status == MailStatus.Pending);

            ViewBag.SelectedTemplateId = templateId;
            ViewBag.SelectedStartDate = startDate?.ToString("yyyy-MM-dd");
            ViewBag.SelectedEndDate = endDate?.ToString("yyyy-MM-dd");
            ViewBag.SelectedStatus = status;

            return View(mailSendings);
        }

        [HttpGet("export")]
        public async Task<IActionResult> ExportToCsv(
            int? templateId = null,
            DateTime? startDate = null,
            DateTime? endDate = null,
            MailStatus? status = null)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var query = _context.MailSendings
                .Include(m => m.Subscriber)
                .Include(m => m.Template)
                .Where(m => m.Template.UserId == userId)
                .AsQueryable();

            if (templateId.HasValue && templateId.Value > 0)
                query = query.Where(m => m.TemplateId == templateId.Value);

            if (startDate.HasValue)
                query = query.Where(m => m.SentAt >= startDate.Value);

            if (endDate.HasValue)
            {
                var endDateTime = endDate.Value.AddDays(1).AddSeconds(-1);
                query = query.Where(m => m.SentAt <= endDateTime);
            }

            if (status.HasValue)
                query = query.Where(m => m.Status == status.Value);

            var mailSendings = await query
                .OrderByDescending(m => m.SentAt)
                .ToListAsync();

            // CSV içeriği oluştur
            var csv = new System.Text.StringBuilder();
            csv.AppendLine("ID,Mail Adresi,Şablon,Gönderim Zamanı,Teslim Zamanı,Durum,Hata Mesajı");

            foreach (var mail in mailSendings)
            {
                csv.AppendLine($"{mail.Id}," +
                              $"\"{mail.Subscriber?.Email ?? ""}\"," +
                              $"\"{mail.Template?.Title ?? ""}\"," +
                              $"\"{mail.SentAt:dd.MM.yyyy HH:mm:ss}\"," +
                              $"\"{mail.DeliveredAt?.ToString("dd.MM.yyyy HH:mm:ss") ?? ""}\"," +
                              $"\"{mail.Status}\"," +
                              $"\"{mail.ErrorMessage?.Replace("\"", "\"\"") ?? ""}\"");
            }

            var bytes = System.Text.Encoding.UTF8.GetBytes(csv.ToString());
            var fileName = $"mail_raporu_{DateTime.Now:yyyyMMdd_HHmmss}.csv";

            return File(bytes, "text/csv", fileName);
        }

        [HttpGet("stats")]
        public async Task<IActionResult> GetStats(int? templateId = null)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return Json(new { success = false });
            }

            var query = _context.MailSendings
                .Include(m => m.Template)
                .Where(m => m.Template.UserId == userId)
                .AsQueryable();

            if (templateId.HasValue && templateId.Value > 0)
            {
                query = query.Where(m => m.TemplateId == templateId.Value);
            }

            var stats = new
            {
                total = await query.CountAsync(),
                success = await query.CountAsync(m => m.Status == MailStatus.Success),
                failed = await query.CountAsync(m => m.Status == MailStatus.Failed),
                pending = await query.CountAsync(m => m.Status == MailStatus.Pending),
                successRate = await query.CountAsync() > 0 
                    ? Math.Round((double)await query.CountAsync(m => m.Status == MailStatus.Success) / await query.CountAsync() * 100, 2) 
                    : 0
            };

            return Json(stats);
        }
    }
}
