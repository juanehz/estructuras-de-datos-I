using System;
using System.Globalization;

// Programa principal: muestra el menú y pide los datos al usuario.
class Program
{
    static void Main()
    {
        ListaProductos lista = new ListaProductos();
        int opcion;

        do
        {
            // Menú principal
            Console.WriteLine("\n=== INVENTARIO INTELIGENTE ===");
            Console.WriteLine("1. Insertar producto al inicio");
            Console.WriteLine("2. Insertar producto al final");
            Console.WriteLine("3. Mostrar productos");
            Console.WriteLine("4. Buscar producto");
            Console.WriteLine("5. Eliminar producto");
            Console.WriteLine("6. Actualizar cantidad");
            Console.WriteLine("7. Contar productos");
            Console.WriteLine("8. Calcular valor del inventario");
            Console.WriteLine("9. Producto más caro");
            Console.WriteLine("10. Productos con bajo stock");
            Console.WriteLine("11. Cargar datos de prueba");
            Console.WriteLine("0. Salir");
            opcion = LeerEntero("Seleccione una opción: ");

            switch (opcion)
            {
                case 1:
                case 2:
                {
                    Producto producto = LeerProducto();
                    bool agregado;

                    // Si la opción es 1 se inserta al inicio, si es 2 al final
                    if (opcion == 1)
                        agregado = lista.InsertarInicio(producto);
                    else
                        agregado = lista.InsertarFinal(producto);

                    if (agregado)
                        Console.WriteLine("Producto registrado.");
                    else
                        Console.WriteLine("Ese código ya existe.");
                    break;
                }
                case 3:
                    lista.MostrarProductos();
                    break;
                case 4:
                {
                    int codigo = LeerEntero("Código a buscar: ");
                    Producto? encontrado = lista.BuscarProducto(codigo);
                    if (encontrado == null)
                        Console.WriteLine("Producto no encontrado.");
                    else
                        Console.WriteLine(encontrado);
                    break;
                }
                case 5:
                {
                    int codigo = LeerEntero("Código a eliminar: ");
                    if (lista.EliminarProducto(codigo))
                        Console.WriteLine("Producto eliminado.");
                    else
                        Console.WriteLine("El código no existe.");
                    break;
                }
                case 6:
                {
                    int codigo = LeerEntero("Código del producto: ");
                    if (lista.BuscarProducto(codigo) == null)
                    {
                        Console.WriteLine("El código no existe.");
                        break;
                    }

                    // Pedimos la cantidad hasta que no sea negativa
                    int cantidad;
                    do
                    {
                        cantidad = LeerEntero("Nueva cantidad (0 o más): ");
                        if (cantidad < 0)
                            Console.WriteLine("La cantidad no puede ser negativa.");
                    } while (cantidad < 0);

                    lista.ActualizarCantidad(codigo, cantidad);
                    Console.WriteLine("Cantidad actualizada.");
                    break;
                }
                case 7:
                    Console.WriteLine($"Total de productos: {lista.ContarProductos()}");
                    Console.WriteLine($"Total de unidades: {lista.ContarUnidades()}");
                    break;
                case 8:
                    Console.WriteLine($"Valor del inventario: ${lista.CalcularValorInventario():N0} COP");
                    break;
                case 9:
                {
                    Producto? masCaro = lista.ProductoMasCaro();
                    if (masCaro == null)
                        Console.WriteLine("El inventario está vacío.");
                    else
                        Console.WriteLine("Producto más caro: " + masCaro);
                    break;
                }
                case 10:
                    lista.ProductosBajoStock();
                    break;
                case 11:
                    CargarDatosDePrueba(lista);
                    break;
                case 0:
                    Console.WriteLine("Programa finalizado.");
                    break;
                default:
                    Console.WriteLine("Opción incorrecta.");
                    break;
            }
        } while (opcion != 0);
    }

    // Pide un número entero y vuelve a preguntar si el usuario escribe letras
    static int LeerEntero(string mensaje)
    {
        while (true)
        {
            Console.Write(mensaje);
            if (int.TryParse(Console.ReadLine(), out int numero))
                return numero;
            Console.WriteLine("Ingrese un número entero válido.");
        }
    }

    // Pide un texto y vuelve a preguntar si está vacío
    static string LeerTexto(string mensaje)
    {
        string texto;
        do
        {
            Console.Write(mensaje);
            texto = (Console.ReadLine() ?? "").Trim();
            if (texto == "")
                Console.WriteLine("No puede estar vacío.");
        } while (texto == "");
        return texto;
    }

    // Pide un precio y vuelve a preguntar si no es válido o es menor o igual a cero
    static decimal LeerPrecio(string mensaje)
    {
        while (true)
        {
            Console.Write(mensaje);
            string entrada = (Console.ReadLine() ?? "").Trim();

            // Se acepta punto o coma como separador de decimales
            if (decimal.TryParse(entrada.Replace(',', '.'), NumberStyles.Number,
                CultureInfo.InvariantCulture, out decimal precio) && precio > 0)
                return precio;

            Console.WriteLine("Ingrese un precio válido (mayor que cero).");
        }
    }

    // Pide todos los datos de un producto, validando cada uno
    static Producto LeerProducto()
    {
        // El código debe ser positivo
        int codigo;
        do
        {
            codigo = LeerEntero("Código (positivo): ");
            if (codigo <= 0)
                Console.WriteLine("El código debe ser mayor que cero.");
        } while (codigo <= 0);

        string nombre = LeerTexto("Nombre: ");
        string categoria = LeerTexto("Categoría: ");
        decimal precio = LeerPrecio("Precio: ");

        // La cantidad no puede ser negativa
        int cantidad;
        do
        {
            cantidad = LeerEntero("Cantidad (0 o más): ");
            if (cantidad < 0)
                Console.WriteLine("La cantidad no puede ser negativa.");
        } while (cantidad < 0);

        return new Producto(codigo, nombre, categoria, precio, cantidad);
    }

    // Carga los 8 productos de prueba del enunciado
    static void CargarDatosDePrueba(ListaProductos lista)
    {
        lista.InsertarFinal(new Producto(201, "Teclado", "Periféricos", 85000, 10));
        lista.InsertarFinal(new Producto(202, "Mouse", "Periféricos", 45000, 15));
        lista.InsertarFinal(new Producto(203, "Monitor", "Pantallas", 650000, 3));
        lista.InsertarFinal(new Producto(204, "Disco SSD", "Almacenamiento", 220000, 8));
        lista.InsertarFinal(new Producto(205, "Memoria RAM", "Componentes", 160000, 4));
        lista.InsertarFinal(new Producto(206, "Computador portátil", "Equipos", 2500000, 2));
        lista.InsertarFinal(new Producto(207, "Cámara web", "Periféricos", 120000, 12));
        lista.InsertarFinal(new Producto(208, "Audífonos", "Audio", 95000, 6));
        Console.WriteLine("Datos de prueba cargados (los códigos repetidos se ignoran).");
    }
}
