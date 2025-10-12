using cybermod_manager.Utils.ConfigUtils;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Text;
using System.Threading.Tasks;

namespace cybermod_manager.Utils.FileFinderUtils
{
    public class FileFinder
    {
        public static readonly bool is64Bit = Environment.Is64BitOperatingSystem;
        public static readonly bool isWindows = RuntimeInformation.IsOSPlatform(OSPlatform.Windows);
        public static string? FindSteamRegistryPath()
        {
            string? steam_registry = is64Bit ? ConfigService.GetSteamRegistry() : ConfigService.GetSteamRegistry32();

            if (!string.IsNullOrEmpty(steam_registry) && isWindows)
            {
                try
                {
                    if(!isWindows && !RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                    {
                        Console.WriteLine($"{DateTime.UtcNow} ERROR - Trying to access Windows registry on a non-Windows OS");
                        return null;
                    }
                    object? value = Registry.GetValue(steam_registry, "InstallPath", null);
                    if (value is string installationPath)
                    {
                        return installationPath;
                    }
                    return null;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"{DateTime.UtcNow} ERROR - Exception while accessing registry: {ex.Message}");
                    return null;
                }
            }
            return null;
        }
        public static void FindEpicPath()
        {

        }
        public static void FindGOGPath()
        {

        }
        public static string? FindCommonSteamPaths()
        {
            //Buscamos en las rutas más comunes de instalación
            List<string> steamCommonPaths = ConfigService.GetCommonSteamPaths().ToList();
            foreach(string path in steamCommonPaths)
            {
                if (Directory.Exists(path))
                {
                    return path;
                }
            }
            Console.WriteLine($"[{DateTime.UtcNow}] DEBUG - No se ha encontrado la instalación en las rutas habituales");
            return null;
        }
    }
}
