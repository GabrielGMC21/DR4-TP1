namespace Exercicio3
{
    internal class Program
    {
        static double calcularArea(double baseR, double alturaR)
        {
            return baseR * alturaR;
        }
        static void Main(string[] args)
        {
            Func<double, double, double> area = calcularArea;

            Console.Write("Digite a base de um retângulo: ");
            double baseR = double.Parse(Console.ReadLine());

            Console.Write("Digite a altura de um retângulo: ");
            double alturaR = double.Parse(Console.ReadLine());

            double resultado = area(baseR, alturaR);

            Console.WriteLine($"O resultado é igual {resultado}");
        }
    }
}
