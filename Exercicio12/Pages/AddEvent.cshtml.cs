using Exercicio8.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Exercicio8.Pages
{
    public class AddEventModel : PageModel
    {
        [BindProperty]
        public Event Evento { get; set; }

        public bool Enviado { get; set; }

        public Action<Event> OnEventCreated;

        public AddEventModel()
        {
            OnEventCreated = RegistrarEventoNoConsole;
        }

        public void OnPost()
        {
            Enviado = true;
            OnEventCreated?.Invoke(Evento);
        }

        private void RegistrarEventoNoConsole(Event evento)
        {
            Console.WriteLine("Novo evento criado:");
            Console.WriteLine($"Título: {evento.Titulo}");
            Console.WriteLine($"Data: {evento.Data}");
            Console.WriteLine($"Local: {evento.Local}");
        }
    }
}
