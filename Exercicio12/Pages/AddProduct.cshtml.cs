using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Exercicio8.Pages
{
    public class AddProductModel : PageModel
    {
            [BindProperty]
            public string Nome { get; set; }

            [BindProperty]
            public decimal Preco { get; set; }

            public bool Enviado { get; set; }

            public void OnPost()
            {
                Enviado = true;
            }
        }
}
