/// <summary>Nodo que guarda un trabajo y el enlace al siguiente nodo.</summary>
public class Nodo
{
    public TrabajoImpresion Dato { get; }   // Trabajo almacenado.
    public Nodo? Siguiente { get; set; }    // Siguiente nodo (o null si es el último).

    public Nodo(TrabajoImpresion dato)
    {
        Dato = dato;
        Siguiente = null; // Un nodo nuevo nace sin sucesor.
    }
}
