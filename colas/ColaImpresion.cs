using System;

/// <summary>Cola dinámica (FIFO) hecha con nodos enlazados.</summary>
public class ColaImpresion
{
    private Nodo? frente;   // Primer nodo: de aquí se retira.
    private Nodo? final;    // Último nodo: aquí se inserta.
    private int cantidad;   // Número de trabajos en la cola.

    // Constructor: la cola empieza vacía.
    public ColaImpresion()
    {
        frente = null;
        final = null;
        cantidad = 0;
    }

    // La cola está vacía si no hay frente.
    public bool IsEmpty()
    {
        return frente == null;
    }

    // Devuelve la cantidad de trabajos (O(1) gracias al contador).
    public int Count()
    {
        return cantidad;
    }

    // Inserta un trabajo al final de la cola.
    public void Enqueue(TrabajoImpresion trabajo)
    {
        Nodo nuevo = new Nodo(trabajo);

        if (final == null)
        {
            // Cola vacía: el nuevo nodo es a la vez frente y final.
            frente = nuevo;
        }
        else
        {
            // Cola con elementos: el último nodo apunta al nuevo.
            final.Siguiente = nuevo;
        }

        final = nuevo; // El nuevo nodo pasa a ser el último.
        cantidad++;
    }

    // Retira y devuelve el primer trabajo; null si la cola está vacía.
    public TrabajoImpresion? Dequeue()
    {
        if (frente == null)
        {
            return null; // No hay nada que retirar.
        }

        TrabajoImpresion dato = frente.Dato; // Guardamos el dato a devolver.
        frente = frente.Siguiente;           // El frente avanza al siguiente nodo.
        cantidad--;

        // Si se retiró el último nodo, final también debe quedar en null
        // para no conservar una referencia vieja.
        if (frente == null)
        {
            final = null;
        }

        return dato;
    }

    // Devuelve el primer trabajo SIN retirarlo.
    public TrabajoImpresion? Peek()
    {
        return frente?.Dato;
    }

    // Recorre la cola y muestra los trabajos en orden FIFO.
    public void Mostrar()
    {
        if (IsEmpty())
        {
            Console.WriteLine("No hay trabajos pendientes.");
            return;
        }

        Nodo? actual = frente; // Referencia auxiliar: no se toca frente ni final.
        int posicion = 1;
        while (actual != null)
        {
            Console.WriteLine($"{posicion}. {actual.Dato}");
            actual = actual.Siguiente;
            posicion++;
        }
    }

    // Suma las páginas de todos los trabajos que siguen en la cola.
    public int TotalPaginas()
    {
        int total = 0;
        Nodo? actual = frente; // Recorrido auxiliar: frente y final no cambian.
        while (actual != null)
        {
            total += actual.Dato.Paginas;
            actual = actual.Siguiente;
        }
        return total;
    }

    // Vacía la cola desvinculando los nodos.
    public void Clear()
    {
        frente = null;
        final = null;
        cantidad = 0;
    }
}
