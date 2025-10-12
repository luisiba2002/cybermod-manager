using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cybermod_manager.Controllers
{
    public class ModManager
    {
        public static string? gamePath;
        public ModManager()
        {

        }
        public void Initialize()
        {
            Console.WriteLine("//// GESTOR DE MODS DEL CYBERPUNK 2077 ////");
            Console.WriteLine("//// TODO - Crear clase Logger ////");
            #region 1 Localizar la ruta de instalación del juego
            gamePath = GameLocator.LocateGame();
            if (!string.IsNullOrEmpty(gamePath))
            {

            }
            else
            {

            }
            #endregion
            Console.WriteLine("FIN del programa jeje");
        }
    }
}
