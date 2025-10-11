using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cybermod_manager.Controllers
{
    public class GameLocator
    {
        public GameLocator()
        {

        }
        public static void LocateGame()
        {
            //Comenzamos probando solo con Steam
            string? steamPath = Utils.FileFinderUtils.FileFinder.FindSteamPath();
            if (!string.IsNullOrEmpty(steamPath))
            {
                Console.WriteLine($"{DateTime.UtcNow} DEBUG - Steam path found: {steamPath}");
            }
            else
            {
                Console.WriteLine($"{DateTime.UtcNow} ERROR - Steam path not found");
            }
        }
    }
}
