using Labb_3_Anropa_Databas.Controllers;
using Labb_3_Anropa_Databas.Data;

namespace Labb_3_Anropa_Databas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var dbcontext = new SchoolDBContext();
            ApplicationController controller = new(dbcontext);
            controller.Run();
        }
    }
}
