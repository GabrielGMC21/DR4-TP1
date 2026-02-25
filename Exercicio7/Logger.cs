using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercicio7
{
    internal class Logger
    {
        public void LogToConsole(string message)
        {
            Console.WriteLine($"[Console] {message}");
        }
        public void LogToFile(string message)
        {
            Console.WriteLine($"[Arquivo] {message}");
        }
        public void LogToDatabase(string message)
        {
            Console.WriteLine($"[Banco] {message}");
        }
    }
}
