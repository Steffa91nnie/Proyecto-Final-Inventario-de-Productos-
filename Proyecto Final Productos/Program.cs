using System;
using System.Collections.Generic;

namespace InventarioProductos
{
    class Program
    {
        static List<Producto> inventario = new List<Producto>();

        static void Main(string[] args)
        {
            bool salir = false;

            while (!salir)
            // Menú de opciones para el usuario escojaa una acción a realizar en el inventario
            {
                Console.WriteLine("\n=== Menú de Inventario ===");
                Console.WriteLine("1. Agregar producto");
                Console.WriteLine("2. Mostrar todos los productos");
                Console.WriteLine("3. Buscar producto por nombre");
                Console.WriteLine("4. Eliminar producto");
                Console.WriteLine("5. Actualizar cantidad de producto");
                Console.WriteLine("6. Mostrar productos disponibles en el stock");
                Console.WriteLine("7. Salir");
                Console.Write("Selecciona una opción: ");

                string opcion = Console.ReadLine();

                switch (opcion)
                // Usar switch para manejar las opciones del menú de los productos
                {
                    case "1":
                        AgregarProducto();
                        break;
                    case "2":
                        MostrarProductos();
                        break;
                    case "3":
                        BuscarProducto();
                        break;
                    case "4":
                        EliminarProducto();
                        break;
                    case "5":
                        ActualizarCantidad();
                        break;
                    case "6":
                        MostrarProductosDisponibles();
                        break;
                    case "7":
                        salir = true;
                        break;
                    default:
                        Console.WriteLine("Opción inválida, intenta de nuevo.");
                        break;
                }
            }
        }
        //Agregar un nuevo producto al inventario,
        //preguntando si es perecedero o no,
        //y solicitando la información correspondiente.
        static void AgregarProducto()
        {
            Console.Write("¿Es un producto perecedero? (s/n): ");
            string tipo = Console.ReadLine().ToLower();

            Console.Write("Nombre del producto: ");
            string nombre = Console.ReadLine();

            Console.Write("Precio: ");
            double precio = double.Parse(Console.ReadLine());

            Console.Write("Cantidad: ");
            int cantidad = int.Parse(Console.ReadLine());

            if (tipo == "s")
            {
                Console.Write("Fecha de vencimiento (yyyy-mm-dd): ");
                DateTime fecha = DateTime.Parse(Console.ReadLine());
                inventario.Add(new ProductoPerecedero(nombre, precio, cantidad, fecha));
            }
            else
            {
                inventario.Add(new Producto(nombre, precio, cantidad));
            }

            Console.WriteLine("Producto agregado correctamente.");
        }

        //Mostar la informacion de los productos en el inventario
        static void MostrarProductos()
        {
            if (inventario.Count == 0)
            {
                Console.WriteLine("No hay productos en el inventario.");
                return;
            }
            static void MostrarProductos()
            {
                if (inventario.Count == 0)
                {
                    Console.WriteLine("No hay productos en el inventario.");
                    return;
                }
                //Poliformismo para mostrar la información de los productos
                foreach (var producto in inventario)
                {
                    producto.MostrarInfo();
                    Console.WriteLine("-------------------");
                }
            }
            foreach (var producto in inventario)
            {
                producto.MostrarInfo();
                Console.WriteLine("-------------------");
            }
        }

        //Buscar un producto por su nombre, mostrando su información si se encuentra en el inventario.
        static void BuscarProducto()
        {
            Console.Write("Ingrese el nombre del producto a buscar: ");
            string nombre = Console.ReadLine();

            bool encontrado = false;
            foreach (var producto in inventario)
            {
                if (producto.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase))
                {
                    producto.MostrarInfo();
                    encontrado = true;
                    break;
                }
            }

            if (!encontrado)
            {
                Console.WriteLine("Producto no encontrado.");
            }
        }
        //Eliminar un producto del inventario por su nombre.
        static void EliminarProducto()
        {
            Console.Write("Ingrese el nombre del producto a eliminar: ");
            string nombre = Console.ReadLine();
            var productoAEliminar = inventario.Find(p => p.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase));
            if (productoAEliminar != null)
            {
                inventario.Remove(productoAEliminar);
                Console.WriteLine("Producto eliminado correctamente.");
            }
            else
            {
                Console.WriteLine("Producto no encontrado.");
            }
        }

        //Actualizar la cantidad de un producto existente en el inventario.
        static void ActualizarCantidad()
        {
            Console.Write("Ingrese el nombre del producto para actualizar la cantidad: ");
            string nombre = Console.ReadLine();
            var productoAActualizar = inventario.Find(p => p.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase));
            if (productoAActualizar != null)
            {
                Console.Write("Ingrese la nueva cantidad: ");
                int nuevaCantidad = int.Parse(Console.ReadLine());
                productoAActualizar.Cantidad = nuevaCantidad;
                Console.WriteLine("Cantidad actualizada correctamente.");
            }
            else
            {
                Console.WriteLine("Producto no encontrado.");
            }
        }
        //Mostrar solo los productos que tienen una cantidad mayor a cero,
        //indicando que están disponibles en el stock.
        static void MostrarProductosDisponibles()
        {
            Console.WriteLine("\n=== Productos Disponibles en Stock ===");
            foreach (var producto in inventario)
            {
                if (producto.Cantidad > 0)
                {
                    producto.MostrarInfo();
                    Console.WriteLine("-------------------");
                }
            }
        }
    }
}



