using Mail_Pazarlama_Uygulaması.Models;
using Mail_Pazarlama_Uygulaması.Repositories;

namespace Mail_Pazarlama_Uygulaması.Services
{
    public class TemplateService
    {
        private readonly ITemplateRepository _templateRepository;
        private readonly ILogger<TemplateService> _logger;

        public TemplateService(
            ITemplateRepository templateRepository,
            ILogger<TemplateService> logger)
        {
            _templateRepository = templateRepository;
            _logger = logger;
        }

        /// Kullanıcıya ait tüm şablonları getir
        public async Task<List<Templates>> GetTemplatesByUserIdAsync(int userId)
        {
            try
            {
                return await _templateRepository.GetByUserIdAsync(userId);
            }
            catch (Exception ex)
            {
                _logger.LogError($" Error getting templates: {ex.Message}");
                throw;
            }
        }

        /// Şablon detayı getir
        public async Task<Templates?> GetTemplateByIdAsync(int templateId, int userId)
        {
            try
            {
                var template = await _templateRepository.GetByIdAsync(templateId);

                if (template != null && template.UserId != userId)
                {
                    throw new UnauthorizedAccessException("Bu şablona erişim yetkiniz yok.");
                }

                return template;
            }
            catch (Exception ex)
            {
                _logger.LogError($" Error getting template: {ex.Message}");
                throw;
            }
        }

        /// Yeni şablon ekle
        public async Task<Templates> AddTemplateAsync(int userId, string title, string htmlContent)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(title))
                {
                    throw new ArgumentException("Şablon başlığı boş olamaz.");
                }

                if (string.IsNullOrWhiteSpace(htmlContent))
                {
                    throw new ArgumentException("Şablon içeriği boş olamaz.");
                }

                var template = new Templates
                {
                    Title = title.Trim(),
                    HtmlContent = htmlContent,
                    UserId = userId,
                    IsActive = true,
                    HasSentEmail = false,
                    CreatedAt = DateTime.Now
                };

                var createdTemplate = await _templateRepository.AddAsync(template);
                
                _logger.LogInformation($" Template created: {title} by User: {userId}");
                
                return createdTemplate;
            }
            catch (Exception ex)
            {
                _logger.LogError($" Error adding template: {ex.Message}");
                throw;
            }
        }

        /// Şablon sil
        public async Task DeleteTemplateAsync(int templateId, int userId)
        {
            try
            {
                var template = await _templateRepository.GetByIdAsync(templateId);

                if (template == null)
                {
                    throw new ArgumentException("Şablon bulunamadı.");
                }

                if (template.UserId != userId)
                {
                    throw new UnauthorizedAccessException("Bu şablonu silme yetkiniz yok.");
                }

                if (template.HasSentEmail)
                {
                    throw new InvalidOperationException(
                        "Bu şablon kullanılarak daha önce mail gönderildiği için silinemez.");
                }

                await _templateRepository.DeleteAsync(templateId);
                
                _logger.LogInformation($" Template deleted: {template.Title}");
            }
            catch (Exception ex)
            {
                _logger.LogError($" Error deleting template: {ex.Message}");
                throw;
            }
        }

        /// Şablon aktiflik durumunu değiştir
        public async Task ToggleTemplateStatusAsync(int templateId, int userId)
        {
            try
            {
                var template = await _templateRepository.GetByIdAsync(templateId);

                if (template == null)
                {
                    throw new ArgumentException("Şablon bulunamadı.");
                }

                if (template.UserId != userId)
                {
                    throw new UnauthorizedAccessException("Bu şablonu düzenleme yetkiniz yok.");
                }

                template.IsActive = !template.IsActive;
                template.UpdatedAt = DateTime.Now;

                await _templateRepository.UpdateAsync(template);
                
                _logger.LogInformation($" Template status changed: {template.Title} -> {(template.IsActive ? "Active" : "Passive")}");
            }
            catch (Exception ex)
            {
                _logger.LogError($" Error toggling template status: {ex.Message}");
                throw;
            }
        }

        /// Şablona mail gönderildi işaretle
        public async Task MarkEmailSentAsync(int templateId)
        {
            try
            {
                var template = await _templateRepository.GetByIdAsync(templateId);
                
                if (template != null)
                {
                    template.HasSentEmail = true;
                    template.UpdatedAt = DateTime.Now;
                    await _templateRepository.UpdateAsync(template);
                    
                    _logger.LogInformation($" Email sent marked for template: {template.Title}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($" Error marking email sent: {ex.Message}");
                throw;
            }
        }
        
    }
}
