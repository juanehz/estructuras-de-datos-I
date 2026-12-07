// Esta clase guarda los datos de un producto del inventario.
public class Producto
{
    // El código no cambia una vez creado el producto (solo se puede leer)
    public int Codigo { get; }
    public string Nombre { get; }
    public string Categoria { get; }
    public decimal Precio { get; }

    // La cantidad sí puede cambiar (por ejemplo, cuando llegan o se venden productos)
    public int Cantidad { get; set; }

    // Constructor: recibe los datos y los guarda en las propiedades
    public Producto(int codigo, string nombre, string categoria, decimal precio, int cantidad)
    {
        Codigo = codigo;
        Nombre = nombre;
        Categoria = categoria;
        Precio = precio;
        Cantidad = cantidad;
    }

    // Devuelve el producto como texto para poder mostrarlo fácilmente
    public override string ToString()
    {
        return $"Código: {Codigo} | {Nombre} | Categoría: {Categoria} | Precio: ${Precio:N0} | Cantidad: {Cantidad}";
    }
}
