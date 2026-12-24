namespace PideYa.Web.Models;

public class ProductoStore
{
    private readonly List<Producto> _productos = new()
    {
        new Producto { Id = 1, Nombre = "Café americano", Precio = 15.00m, Activo = true },
        new Producto { Id = 2, Nombre = "Capuchino", Precio = 22.00m, Activo = true },
        new Producto { Id = 3, Nombre = "Sándwich de pollo", Precio = 35.00m, Activo = true },
        new Producto { Id = 4, Nombre = "Té verde", Precio = 12.00m, Activo = false }
    };

    public IReadOnlyList<Producto> Todos() => _productos;
    public IReadOnlyList<Producto> Activos() => _productos.Where(p => p.Activo).ToList();
    public Producto? Buscar(int id) => _productos.FirstOrDefault(p => p.Id == id);

    public void CambiarEstado(int id)
    {
        var p = Buscar(id);
        if (p is not null) p.Activo = !p.Activo;
    }
}