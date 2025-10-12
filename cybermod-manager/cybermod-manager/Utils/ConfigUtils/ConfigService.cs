using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Primitives;

namespace cybermod_manager.Utils.ConfigUtils
{
    public class ConfigService
    {
        #region Nombres de variables de configuración
        public static readonly string STEAM_REGISTRY = "steam_registry";
        public static readonly string STEAM_REGISTRY_32BIT = "steam_registry_32bit";
        public static readonly string COMMON_STEAM_PATHS = "CommonSteamPaths";
        #endregion
        private static readonly IConfigurationRoot _configuration;

        static ConfigService()
        {
            var basePath = AppContext.BaseDirectory;

            _configuration = new ConfigurationBuilder()
                .SetBasePath(basePath)
                .AddJsonFile("config/appsettings.json", optional: false, reloadOnChange: true)
                .Build();
        }
        public static string? GetValue(string key)
        {
            return _configuration[key];
        }

        public static string? GetSteamRegistry()
        {
            return GetValue(STEAM_REGISTRY);
        }
        public static string? GetSteamRegistry32()
        {
            return GetValue(STEAM_REGISTRY_32BIT);
        }
        public static string[] GetCommonSteamPaths()
        {
            return _configuration.GetSection(COMMON_STEAM_PATHS).Get<string[]>();
        }
    }
}
