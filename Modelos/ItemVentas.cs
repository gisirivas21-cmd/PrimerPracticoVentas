class ItemVenta
{
    public Producto Producto;
    public int Cantidad;

    public ItemVenta(Producto p, int cantidad)
    {
        Producto = p;
        Cantidad = cantidad;
    }

    public double Subtotal()
    {
        return Producto.CalcularPrecioFinal() * Cantidad;
    }
}