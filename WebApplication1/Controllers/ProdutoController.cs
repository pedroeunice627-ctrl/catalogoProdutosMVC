using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;
namespace WebApplication1.Controllers
{
    public class ProdutoController : Controller
    {

        public IActionResult Index()
        {
            var produtos = new List<Produto>
            {
                new Produto { Id = 1, Nome = "Notebook", Preco = 3500, Quantidade = 20 },
                new Produto { Id = 2, Nome = "Mouse", Preco = 80, Quantidade = 45 },
                new Produto { Id = 3, Nome = "Teclado", Preco = 150, Quantidade = 50 },
            };
            return View(produtos);
        }
    }
}
        
         