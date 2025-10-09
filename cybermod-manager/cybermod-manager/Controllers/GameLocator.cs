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
        }
    }
}
