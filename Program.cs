
Sucursal centro = new Sucursal("Centro");
Sucursal norte = new Sucursal("Norte");

int opcion;
do
{
    Console.WriteLine("\n1-Centro  2- Norte");
    int opcionSucursal = int.Parse(Console.ReadLine());

    Sucursal SucursalActual = (opcionSucursal == 1) ? centro : norte;

    Console.WriteLine("1-Agregar 2-Listar 3-Vender 0-Salir");
    opcion = int.Parse(Console.ReadLine());

    if (opcion == 1)
    {
        Console.WriteLine("1-TV 2-Heladera 3-Lavarropas");
        int tipo = int.Parse(Console.ReadLine());

        Console.Write("Codigo: ");
        int codigo = int.Parse(Console.ReadLine());

        Console.Write("Nombre: ");
        string nombre = Console.ReadLine();

        Console.Write("Precio: ");
        double precio = double.Parse(Console.ReadLine());

        Console.Write("Stock: ");
        int stock = int.Parse(Console.ReadLine());

        if (tipo == 1)
        {
            SucursalActual.AgregarProducto(new Televisor(codigo, nombre, precio, stock, 50, "LED"));
        }
        else if (tipo == 2)
        {
            SucursalActual.AgregarProducto(new Heladera(codigo, nombre, precio, stock, 300, "No Frost"));
        }
        else
        {
            SucursalActual.AgregarProducto(new Lavarropas(codigo, nombre, precio, stock, 7, "Auto"));
        }
    }
    else if (opcion == 2)
    {
        SucursalActual.ListarProductos();
    }
    else if (opcion == 3)
    {
        Console.Write("Codigo: ");
        int cod = int.Parse(Console.ReadLine());

        Console.Write("Cantidad: ");
        int cant = int.Parse(Console.ReadLine());

        SucursalActual.Vender(cod, cant);
    }

} while (opcion != 0);


