namespace Mail_Pazarlama_Uygulaması.Middleware
{
    public class AdminAuthMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<AdminAuthMiddleware> _logger;

        public AdminAuthMiddleware(RequestDelegate next, ILogger<AdminAuthMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var path = context.Request.Path.Value?.ToLower() ?? "";

            if (path.StartsWith("/admin"))
            {
                if (!path.StartsWith("/admin/login") && !path.Contains("/admin/login"))
                {
                    var adminId = context.Session.GetInt32("AdminId");
                    
                    if (adminId == null)
                    {
                        _logger.LogWarning("️ Yetkisiz admin erişim denemesi: {Path}", path);
                        context.Response.Redirect("/Admin/Login");
                        return;
                    }
                    else
                    {
                        _logger.LogInformation(" Admin erişimi onaylandı: {Path}", path);
                    }
                }
            }

            await _next(context);
        }
    }
}