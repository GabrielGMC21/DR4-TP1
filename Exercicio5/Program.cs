namespace Exercicio5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DownloadManager downloader = new DownloadManager();

            static void avisoDownloadConcluido(object sender, EventArgs e)
            {
                Console.WriteLine("O Download foi concluído com Sucesso!");
            }

            downloader.DownloadCompleted += avisoDownloadConcluido;

            downloader.IniciarDownload();
        }
    }
}
