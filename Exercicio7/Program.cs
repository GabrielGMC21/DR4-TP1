namespace Exercicio7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Logger logger = new Logger();

            Action<string> logDelegate = null;

            logDelegate?.Invoke("Mensagem de teste sem método associado.");

            logDelegate += logger.LogToConsole;
            logDelegate += logger.LogToFile;
            logDelegate += logger.LogToDatabase;

            logDelegate?.Invoke("Sistema iniciado com sucesso.");

        }
    }
}
