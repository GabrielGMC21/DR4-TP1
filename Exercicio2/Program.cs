namespace Exercicio2
{
    internal class Program
    {
        static void Main()
        {
            Console.WriteLine("Escolha o idioma:");
            Console.WriteLine("1 - Português");
            Console.WriteLine("2 - English");
            Console.WriteLine("3 - Español");

            Console.Write("Opção: ");
            string opcaoIdioma = Console.ReadLine();

            Action<string> mensagemPT = (idioma) => Console.WriteLine($"Olá, seja bem vindo! Você escolheu a opção {idioma}");
            Action<string> mensagemEN = (idioma) => Console.WriteLine($"Hello, welcome! You have chosen the option {idioma}");
            Action<string> mensagemES = (idioma) => Console.WriteLine($"Hola, bienvenido! Elegiste la opción {idioma} ");

            switch (opcaoIdioma)
            {
                case "1":
                    mensagemPT(opcaoIdioma);
                    break;

                case "2":
                    mensagemEN(opcaoIdioma);
                    break;

                case "3":
                    mensagemES(opcaoIdioma);
                    break;

                default:
                    Console.WriteLine("Idioma inválido.");
                    return;
            }
        }
    }
}
