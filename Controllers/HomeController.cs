using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using atividadeView.Models;

namespace atividadeView.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
    
    public IActionResult ProdutoDetalhe(int id)
    {
       
        var produtoMock = new ProdutoLoja
        {
            Id = id,
            NomeProduto = "PC Gamer Completo ",
            Descricao = "Intel Core i7 16GB SSD 512GB Monitor 19, kit Gamer Strong Tech.",
            Preco = 1600.90m,
            PossuiEstoque = false 
        };

        
        return View(produtoMock);
    }
}