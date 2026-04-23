class Sucursal
{
    public string Nombre;
    public List<Producto> Productos = new List<Producto>();

    public Sucursal(string nombre)
    {
        Nombre = nombre;
    }

    public void AgregarProducto(Producto p)
    {
        Productos.Add(p);
    }

    public void ListarProductos()
    {
        Console.WriteLine("Nombre");
        foreach (var p in Productos)
        {
            p.Mostrar();
        }
    }

       public void Vender(int codigo, int cantidad)
    {
       Venta v = new Venta(this); // ← usamos "this" (la sucursal actual)

        foreach (var p in Productos)
        {
            if (p.Codigo == codigo)
           {
               if (p.Stock >= cantidad)
               {
                v.AgregarItem(p, cantidad);
                v.MostrarComprobante(); // imprime ticket
              }
              else
              {
                Console.WriteLine("Stock insuficiente");
             }
             return;
            }
        }

       Console.WriteLine("Producto no encontrado");
}   }
