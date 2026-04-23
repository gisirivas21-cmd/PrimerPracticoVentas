class Televisor : Producto
{
    public int Pulgadas;
    public string TipoPantalla;

    public Televisor(int codigo, string nombre, double precio, int stock, int pulgadas, string tipo)
        : base(codigo, nombre, precio, stock)
    {
        Pulgadas = pulgadas;
        TipoPantalla = tipo;
    }

    public override double CalcularPrecioFinal()
    {
        return Precio * 1.21; // 21% impuesto
    }
}