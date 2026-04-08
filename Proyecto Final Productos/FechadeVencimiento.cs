using System;
using System.Collections.Generic;
using System.Text;

namespace InventarioProductos
{
    // Clase derivada usando herencia
    public class ProductoPerecedero : Producto
    {
        private DateTime fechaVencimiento;

        public DateTime FechaVencimiento
        {
            get { return fechaVencimiento; }
            set { fechaVencimiento = value; }
        }

        // Constructor para inicializar los atributos del producto perecedero, utilizando el constructor de la clase base
        public ProductoPerecedero(string nombre, double precio, int cantidad, DateTime fechaVencimiento)
            : base(nombre, precio, cantidad) => this.fechaVencimiento = fechaVencimiento;

        // Sobrescribir método MostrarInfo (polimorfismo)
        public override void MostrarInfo()
        {
            base.MostrarInfo();
            NewMethod();
        }
        // Método privado para mostrar la fecha de vencimiento, utilizado dentro del método MostrarInfo
        private void NewMethod()
        {
            Console.WriteLine($"Fecha de vencimiento: {fechaVencimiento.ToShortDateString()}");
        }
    }
}
