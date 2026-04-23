class Lavarropas : Producto
{
    public int Carga;
    public string Tipo;

    public Lavarropas(int codigo, string nombre, double precio, int stock, int carga, string tipo)
        : base(codigo, nombre, precio, stock)
    {
        Carga = carga;
        Tipo = tipo;
    }

    public override double CalcularPrecioFinal()
    {
        return Precio * 1.10; // 10%
    }
}