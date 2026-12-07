using System;

// Lista simplemente enlazada propia para manejar el inventario.
// No se usa List, LinkedList, ArrayList ni arreglos.
public class ListaProductos
{
    // Referencia al primer nodo. Si es null, la lista está vacía.
    private NodoProducto? cabeza;

    // Al crear la lista, empieza vacía
    public ListaProductos()
    {
        cabeza = null;
    }

    // Revisa si la lista no tiene productos
    public bool EstaVacia()
    {
        return cabeza == null;
    }

    // Agrega un producto al comienzo de la lista.
    // Devuelve false si el código ya existe.
    public bool InsertarInicio(Producto producto)
    {
        // No se permiten códigos repetidos
        if (BuscarProducto(producto.Codigo) != null)
            return false;

        NodoProducto nuevo = new NodoProducto(producto);
        nuevo.Siguiente = cabeza; // el nuevo apunta al que era el primero
        cabeza = nuevo;           // ahora la cabeza es el nuevo nodo
        return true;
    }

    // Agrega un producto al final de la lista.
    // Devuelve false si el código ya existe.
    public bool InsertarFinal(Producto producto)
    {
        // No se permiten códigos repetidos
        if (BuscarProducto(producto.Codigo) != null)
            return false;

        NodoProducto nuevo = new NodoProducto(producto);

        // Si la lista está vacía, el nuevo nodo es el primero
        if (cabeza == null)
        {
            cabeza = nuevo;
            return true;
        }

        // Si no, recorremos hasta llegar al último nodo
        NodoProducto actual = cabeza;
        while (actual.Siguiente != null)
        {
            actual = actual.Siguiente;
        }

        // El último nodo ahora apunta al nuevo
        actual.Siguiente = nuevo;
        return true;
    }

    // Muestra todos los productos de la lista, uno por uno
    public void MostrarProductos()
    {
        if (EstaVacia())
        {
            Console.WriteLine("El inventario está vacío.");
            return;
        }

        Console.WriteLine("\nLISTADO DE PRODUCTOS");
        NodoProducto? actual = cabeza;
        while (actual != null)
        {
            Console.WriteLine(actual.Dato);
            actual = actual.Siguiente; // pasamos al siguiente nodo
        }
    }

    // Busca un producto por su código.
    // Devuelve el producto o null si no existe.
    public Producto? BuscarProducto(int codigo)
    {
        NodoProducto? actual = cabeza;
        while (actual != null)
        {
            if (actual.Dato.Codigo == codigo)
                return actual.Dato; // lo encontramos
            actual = actual.Siguiente;
        }
        return null; // llegamos al final y no estaba
    }

    // Elimina un producto por su código.
    // Devuelve true si lo eliminó, false si no existe.
    public bool EliminarProducto(int codigo)
    {
        // Caso 1: lista vacía
        if (cabeza == null)
            return false;

        // Caso 2: el producto a eliminar es el primero
        if (cabeza.Dato.Codigo == codigo)
        {
            cabeza = cabeza.Siguiente; // la cabeza pasa al segundo nodo
            return true;
        }

        // Caso 3: está en medio o al final.
        // Usamos dos referencias: anterior y actual.
        NodoProducto anterior = cabeza;
        NodoProducto? actual = cabeza.Siguiente;

        while (actual != null)
        {
            if (actual.Dato.Codigo == codigo)
            {
                // El anterior se salta al actual y apunta al siguiente
                anterior.Siguiente = actual.Siguiente;
                return true;
            }
            anterior = actual;
            actual = actual.Siguiente;
        }

        return false; // el código no existe
    }

    // Cambia la cantidad de un producto.
    // Devuelve false si el código no existe o la cantidad es negativa.
    public bool ActualizarCantidad(int codigo, int nuevaCantidad)
    {
        // No se permiten cantidades negativas
        if (nuevaCantidad < 0)
            return false;

        Producto? producto = BuscarProducto(codigo);
        if (producto == null)
            return false;

        producto.Cantidad = nuevaCantidad;
        return true;
    }

    // Cuenta cuántos productos (nodos) hay en la lista
    public int ContarProductos()
    {
        int contador = 0;
        NodoProducto? actual = cabeza;
        while (actual != null)
        {
            contador++;
            actual = actual.Siguiente;
        }
        return contador;
    }

    // Calcula el valor total del inventario: suma de precio x cantidad
    public decimal CalcularValorInventario()
    {
        decimal total = 0;
        NodoProducto? actual = cabeza;
        while (actual != null)
        {
            total += actual.Dato.Precio * actual.Dato.Cantidad;
            actual = actual.Siguiente;
        }
        return total;
    }

    // Suma todas las unidades que hay en el inventario
    public int ContarUnidades()
    {
        int unidades = 0;
        NodoProducto? actual = cabeza;
        while (actual != null)
        {
            unidades += actual.Dato.Cantidad;
            actual = actual.Siguiente;
        }
        return unidades;
    }

    // Devuelve el producto con el precio unitario más alto.
    // Si la lista está vacía devuelve null.
    public Producto? ProductoMasCaro()
    {
        if (cabeza == null)
            return null;

        // Empezamos suponiendo que el primero es el más caro
        Producto masCaro = cabeza.Dato;
        NodoProducto? actual = cabeza.Siguiente;

        while (actual != null)
        {
            // Si encontramos uno más caro, lo guardamos
            if (actual.Dato.Precio > masCaro.Precio)
                masCaro = actual.Dato;
            actual = actual.Siguiente;
        }
        return masCaro;
    }

    // Muestra los productos con menos de 5 unidades
    public void ProductosBajoStock()
    {
        if (EstaVacia())
        {
            Console.WriteLine("El inventario está vacío.");
            return;
        }

        bool hayBajoStock = false;
        NodoProducto? actual = cabeza;

        Console.WriteLine("\nPRODUCTOS CON BAJO STOCK (menos de 5)");
        while (actual != null)
        {
            if (actual.Dato.Cantidad < 5)
            {
                Console.WriteLine(actual.Dato);
                hayBajoStock = true;
            }
            actual = actual.Siguiente;
        }

        if (!hayBajoStock)
            Console.WriteLine("No hay productos con bajo stock.");
    }
}
