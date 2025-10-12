using cybermod_manager.Controllers;

namespace cybermod_manager
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ModManager modManager = new ModManager();
            modManager.Initialize();
        }
    }
}
