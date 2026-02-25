using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercicio5
{
    internal class DownloadManager
    {
        public event EventHandler DownloadCompleted;

        public void IniciarDownload()
        {
            Console.WriteLine("Iniciando download...");
            Thread.Sleep(2000);

            Console.WriteLine("Download em 20%...");
            Thread.Sleep(2000);

            Console.WriteLine("Download em 50%...");
            Thread.Sleep(2000);

            Console.WriteLine("Download em 90%...");
            Thread.Sleep(2000);

            OnDownloadCompleted();
        }
        protected virtual void OnDownloadCompleted()
        {
            DownloadCompleted?.Invoke(this, EventArgs.Empty);
        }
    }
}
