/// <summary>
/// Un nodo guarda una dirección web y apunta al nodo siguiente.
/// </summary>
public class Nodo
{
    public string Dato { get; }          // La dirección (solo se lee, no se cambia)
    public Nodo? Siguiente { get; set; } // El nodo que sigue (puede ser null)

    // Constructor: recibe la dirección y deja el enlace vacío
    public Nodo(string dato)
    {
        Dato = dato;       // Guardamos la dirección
        Siguiente = null;  // Todavía no apunta a nada
    }
}
