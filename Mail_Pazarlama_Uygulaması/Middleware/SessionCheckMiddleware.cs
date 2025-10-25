namespace Mail_Pazarlama_Uygulaması.Middleware
{
    public class SessionCheckMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<SessionCheckMiddleware> _logger;

        public SessionCheckMiddleware(RequestDelegate next, ILogger<SessionCheckMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var path = context.Request.Path.Value?.ToLower() ?? "";
            
            if (path.StartsWith("/admin"))
            {
                await _next(context);
                return;
            }
            
            var excludedPaths = new[]
            {
                "/auth/login",
                "/auth/register",
                "/auth/verify-email",        
                "/auth/forgot-password",     
                "/auth/reset-password",     
                "/css/",
                "/js/",
                "/lib/",
                "/favicon.ico"
            };

            if (excludedPaths.Any(p => path.StartsWith(p)))
            {
                _logger.LogInformation($"🔓 Auth sayfası: {path} - Session kontrolü atlandı");
                await _next(context);
                return;
            }

            _logger.LogInformation(" Middleware Check:");
            _logger.LogInformation($"    Path: {path}");
            
            var userId = context.Session.GetInt32("UserId");
            var sessionId = context.Session.Id;
            
            _logger.LogInformation($"    UserId: {userId?.ToString() ?? "NULL"}");
            _logger.LogInformation($"    SessionId: {sessionId}");

            if (userId == null)
            {
                _logger.LogWarning("️ SESSION YOK! Redirecting to /Auth/Login");
                _logger.LogWarning($"   Requested Path: {path}");
                
                context.Response.Redirect("/Auth/Login");
                return;
            }

            _logger.LogInformation($" Session OK - UserId: {userId}");
            await _next(context);
        }
    }
}
