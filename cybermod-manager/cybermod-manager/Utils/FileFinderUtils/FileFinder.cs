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
        public static string? FindSteamPath()
        {
            string? steam_registry = is64Bit ? ConfigService.GetSteamRegistry() : ConfigService.GetSteamRegistry32();

            if (!string.IsNullOrEmpty(steam_registry) && isWindows)
            {
                try
                {
                    object? value = Registry.GetValue(steam_registry, "InstallPath", null);
                    if (value is string installationPath)
                    {
                        return installationPath;
                    }
                    return null;
                }
                catch (Exception ex)
                {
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
    }
}
