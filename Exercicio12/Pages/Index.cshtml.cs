using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Exercicio8.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;

        public IndexModel(ILogger<IndexModel> logger)
        {
            _logger = logger;
        }
        public List<Produto> Produtos { get; set; }

        public void OnGet()
        {
            Produtos = new List<Produto>
            {
                new Produto { Nome = "Notebook", Preco = 3500.00m },
                new Produto { Nome = "Mouse", Preco = 120.00m },
                new Produto { Nome = "Teclado", Preco = 250.00m }
            };
        }
    }
    public class Produto
    {
        public string Nome { get; set; }
        public decimal Preco { get; set; }
    }
}
