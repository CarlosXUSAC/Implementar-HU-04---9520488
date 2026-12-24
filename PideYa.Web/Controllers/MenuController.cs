using Microsoft.AspNetCore.Mvc;
using PideYa.Web.Models;

namespace PideYa.Web.Controllers;

public class MenuController(ProductoStore store) : Controller
{
    // GET /Menu
    public IActionResult Index() => View(store.Activos());
}