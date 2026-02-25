using System.Security.Cryptography.X509Certificates;

namespace Exercicio1
{
    internal class Program
    {
        public delegate decimal CalculateDiscount(decimal valor);
        static void Main(string[] args)
        {
            CalculateDiscount handler = CalculaDesconto;

            Console.Write("Digite o preço original do produto: ");
            string valorInput = Console.ReadLine();

            decimal valorDecimal = decimal.Parse(valorInput);

            decimal valorComDesconto = handler(valorDecimal);
            Console.WriteLine($"O valor com 10% de desconto é: {valorComDesconto} ");
        }

        static decimal CalculaDesconto(decimal valor){
            decimal desconto = valor * 10 / 100;
            decimal valorComDesconto = valor - desconto;

            return valorComDesconto;
        } 
    }
}
