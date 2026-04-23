class Heladera : Producto
{
    public int Capacidad;
    public string Tipo;

    public Heladera(int codigo, string nombre, double precio, int stock, int capacidad, string tipo)
        : base(codigo, nombre, precio, stock)
    {
        Capacidad = capacidad;
        Tipo = tipo;
    }

    public override double CalcularPrecioFinal()
    {
        return Precio * 1.15; // 15%
    }
}