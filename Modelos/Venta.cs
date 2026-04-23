
class Venta
{
    public DateTime Fecha;
    public Sucursal Sucursal;
    public List<ItemVenta> Items;

    public Venta(Sucursal sucursal)
    {
        Fecha = DateTime.Now;
        Sucursal = sucursal;
        Items = new List<ItemVenta>();
    }

    public void AgregarItem(Producto p, int cantidad)
    {
        if (p.Stock >= cantidad)
        {
            Items.Add(new ItemVenta(p, cantidad));
            p.Stock -= cantidad;
        }
        else
        {
            Console.WriteLine("Stock insuficiente");
        }
    }

    public double CalcularTotal()
    {
        double total = 0;
        foreach (var item in Items)
        {
            total += item.Subtotal();
        }
        return total;
    }

    public void MostrarComprobante()
    {
        Console.WriteLine("\n===== COMPROBANTE =====");
        Console.WriteLine($"Fecha: {Fecha}");
        Console.WriteLine($"Sucursal: {Sucursal.Nombre}");
        Console.WriteLine("\nProductos:");

        foreach (var item in Items)
        {
            Console.WriteLine($"{item.Producto.Nombre} x{item.Cantidad} = ${item.Subtotal()}");
        }

        Console.WriteLine("----------------------");
        Console.WriteLine($"TOTAL: ${CalcularTotal()}");
        Console.WriteLine("======================\n");
    }
}