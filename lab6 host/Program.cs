using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;

namespace lab6_host
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using (var host = new ServiceHost(typeof(lab6_library.Service1)))
            {
                host.Open();
                Console.WriteLine("Хост запустився");
                Console.ReadLine();
            }
        }
    }
}
