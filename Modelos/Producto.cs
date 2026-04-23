using System;
using System.Collections.Generic;

abstract class Producto
{
    public int Codigo;
    public string Nombre;
    public double Precio;
    public int Stock ;
    public static int TotalProductos = 0;

    public Producto(int codigo, string nombre, double precio, int stock)
    {
        Codigo = codigo;
        Nombre = nombre;
        Precio = precio;
        Stock = stock;
        TotalProductos++;
    }
      public abstract double CalcularPrecioFinal();

    public void Mostrar()
    {
        Console.WriteLine($"{Codigo} - {Nombre} - ${Precio} - Stock: {Stock}");
    }
}