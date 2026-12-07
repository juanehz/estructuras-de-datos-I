using System;

/// <summary>
/// Pila hecha con nodos enlazados (último en entrar, primero en salir).
/// </summary>
public class Pila
{
    private Nodo? cima;    // El último nodo que entró
    private int cantidad;  // Cuántos nodos hay

    // Constructor: la pila empieza vacía
    public Pila()
    {
        cima = null;
        cantidad = 0;
    }

    /// <summary>Dice si la pila está vacía.</summary>
    public bool IsEmpty()
    {
        return cima == null;
    }

    /// <summary>Agrega un elemento arriba de la pila.</summary>
    public void Push(string dato)
    {
        Nodo nuevo = new Nodo(dato); // Creamos el nodo nuevo
        nuevo.Siguiente = cima;      // Lo enlazamos con la cima anterior
        cima = nuevo;                // Ahora el nuevo es la cima
        cantidad++;                  // Sumamos uno al contador
    }

    /// <summary>Saca el elemento de arriba y lo devuelve (null si está vacía).</summary>
    public string? Pop()
    {
        if (cima == null)
        {
            return null; // No hay nada que sacar
        }

        string dato = cima.Dato; // Guardamos el dato antes de quitar el nodo
        cima = cima.Siguiente;   // La cima pasa al siguiente nodo
        cantidad--;              // Restamos uno al contador
        return dato;
    }

    /// <summary>Mira el elemento de arriba sin sacarlo.</summary>
    public string? Peek()
    {
        return cima == null ? null : cima.Dato;
    }

    /// <summary>Devuelve cuántos elementos hay.</summary>
    public int Count()
    {
        return cantidad;
    }

    /// <summary>Muestra la pila desde la cima hasta la base.</summary>
    public void Mostrar()
    {
        if (IsEmpty())
        {
            Console.WriteLine("(Vacía)");
            return;
        }

        Nodo? actual = cima; // Usamos una copia para no perder la cima
        int posicion = 1;

        while (actual != null)
        {
            Console.WriteLine($"{posicion}. {actual.Dato}");
            actual = actual.Siguiente; // Pasamos al siguiente nodo
            posicion++;
        }
    }

    /// <summary>Vacía la pila.</summary>
    public void Clear()
    {
        cima = null;
        cantidad = 0;
    }
}
