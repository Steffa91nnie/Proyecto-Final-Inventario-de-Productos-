using System;
using System.Collections.Generic;
using System.Text;

namespace InventarioProductos
{
    // Clase base
    public class Producto
    {
        // Encapsulación: atributos privados con propiedades públicas
        private string nombre;
        private double precio;
        private int cantidad;

        public string Nombre
        {
            get { return nombre; }
            set { nombre = value; }
        }
        // Propiedad para el precio del producto, con validación para evitar valores negativos
        public double Precio
        {
            get { return precio; }
            set
            {
                if (value >= 0)
                    precio = value;
                else
                    Console.WriteLine("El precio no puede ser negativo.");
            }
        }
        // Propiedad para la cantidad del producto, con validación para evitar valores negativos
        public int Cantidad
        {
            get { return cantidad; }
            set { cantidad = value; }
        }

        // Constructor para inicializar los atributos del producto
        public Producto(string nombre, double precio, int cantidad)
        {
            this.nombre = nombre;
            this.precio = precio;
            this.cantidad = cantidad;
        }

        // Método virtual para polimorfismo
        public virtual void MostrarInfo()
        {
            Console.WriteLine($"Producto: {nombre}, Precio: {precio:C}, Cantidad: {cantidad}");
        }
    }
}