using Labb_3_Anropa_Databas.Controllers;

namespace Labb_3_Anropa_Databas
{
    internal class Program
    {
        /// <summary>
        /// Starts the application by creating the controller and running it.
        /// </summary>
        static void Main(string[] args)
        {
            ApplicationController controller = new();
            controller.Run();
        }
    }
}
