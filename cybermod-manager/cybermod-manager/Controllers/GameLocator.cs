using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cybermod_manager.Controllers
{
    public class GameLocator
    {
        public static string? steamPath;
        public GameLocator()
        {

        }
        public static string? LocateGame()
        {
            steamPath = Utils.FileFinderUtils.FileFinder.FindSteamRegistryPath();
            if (!string.IsNullOrEmpty(steamPath))
            {
                Console.WriteLine($"{DateTime.UtcNow} DEBUG - Steam path found: {steamPath}");
            }
            else
            {
                steamPath = Utils.FileFinderUtils.FileFinder.FindCommonSteamPaths();
                if (!string.IsNullOrEmpty(steamPath))
                {
                    Console.WriteLine($"{DateTime.UtcNow} DEBUG - Steam path found: {steamPath}");
                }
                else Console.WriteLine($"{DateTime.UtcNow} ERROR - Steam path not found in registry nor in common Steam installation paths.");
            }
            return steamPath;
        }
    }
}
