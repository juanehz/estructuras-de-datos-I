// Un nodo es una "caja" de la lista: guarda un producto
// y la referencia (el enlace) al siguiente nodo.
public class NodoProducto
{
    // El producto que guarda este nodo
    public Producto Dato { get; }

    // Enlace al siguiente nodo. Si es null, este es el último de la lista.
    public NodoProducto? Siguiente { get; set; }

    // Constructor: al crear un nodo todavía no apunta a nadie
    public NodoProducto(Producto producto)
    {
        Dato = producto;
        Siguiente = null;
    }
}
