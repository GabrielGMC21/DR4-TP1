namespace Exercicio4
{
    
    internal class Program
    {
        static void Main(string[] args)
        {
            TemperatureSensor sensor = new TemperatureSensor();
            sensor.TemperatureExceeded += enviaAvisoTemperaturaAlta;

            static void enviaAvisoTemperaturaAlta(object sender, EventArgs e)
            {
                Console.WriteLine("Alerta: A temperatura está muito alta!");
            }

            Console.Write("Digite uma temperatura para ser checada: ");
            double temperatura = double.Parse(Console.ReadLine());

            sensor.lerTemperatura(temperatura);

        }
    }
}
