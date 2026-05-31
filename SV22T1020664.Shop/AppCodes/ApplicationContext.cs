using System.Text.Json;

namespace SV22T1020664.Shop.AppCodes
{
    public static class ApplicationContext
    {
        private static IHttpContextAccessor? _httpContextAccessor;
        private static IWebHostEnvironment? _webHostEnvironment;
        private static IConfiguration? _configuration;

        public static void Configure(IHttpContextAccessor httpContextAccessor, IWebHostEnvironment webHostEnvironment, IConfiguration configuration)
        {
            _httpContextAccessor = httpContextAccessor;
            _webHostEnvironment = webHostEnvironment;
            _configuration = configuration;
        }

        public static HttpContext? HttpContext => _httpContextAccessor?.HttpContext;
        public static IWebHostEnvironment? WebHostEnvironment => _webHostEnvironment;
        public static IConfiguration? Configuration => _configuration;
        public static string WWWRootPath => _webHostEnvironment?.WebRootPath ?? string.Empty;
        public static int PageSize => int.TryParse(_configuration?["PageSize"], out int value) ? value : 12;

        public static void SetSessionData<T>(string key, T value)
        {
            var json = JsonSerializer.Serialize(value);
            HttpContext?.Session.SetString(key, json);
        }

        public static T? GetSessionData<T>(string key)
        {
            var json = HttpContext?.Session.GetString(key);
            if (string.IsNullOrWhiteSpace(json))
                return default;
            return JsonSerializer.Deserialize<T>(json);
        }
    }
}
