using Microsoft.AspNetCore.Mvc;
using PideYa.Web.Models;

namespace PideYa.Web.Controllers;

public class MenuAdminController(ProductoStore store) : Controller
{
    // GET /MenuAdmin
    [HttpGet]
    public IActionResult Index() => View(store.Todos());

    // POST /MenuAdmin/CambiarEstado/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult CambiarEstado(int id)
    {
        store.CambiarEstado(id);
        return RedirectToAction(nameof(Index)); // PRG
    }
}