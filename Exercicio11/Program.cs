namespace Exercicio11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Func<string, string, string> concatenaNome = (nome, sobrenome) =>
            {
                return nome + " " + sobrenome;
            };

            string resultado = concatenaNome("Gabriel", "Marques");
            Console.WriteLine(resultado);

            concatenaNome += (nome, sobrenome) =>
            {
                return (nome + " " + sobrenome).ToUpper();
            };

            string resultadoMaisuculo = concatenaNome("Gabriel", "Marques");
            Console.WriteLine(resultadoMaisuculo);

            concatenaNome += (nome, sobrenome) =>
            {
                return (nome + " " + sobrenome).Replace(" ", "");
            };

            string resultadoSemEspaco = concatenaNome("Gabriel", "Marques");
            Console.WriteLine(resultadoSemEspaco);

        }
    }
}
