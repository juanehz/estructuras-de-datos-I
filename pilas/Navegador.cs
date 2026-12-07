using System;

/// <summary>
/// Simula un navegador con botones Atrás y Adelante usando dos pilas.
/// </summary>
public class Navegador
{
    private string paginaActual = "google.com";          // Página donde estamos
    private readonly Pila pilaAtras = new Pila();        // Páginas anteriores
    private readonly Pila pilaAdelante = new Pila();     // Páginas a las que podemos avanzar

    /// <summary>Visita una página nueva.</summary>
    public void VisitarPagina(string direccion)
    {
        // Validamos que no esté vacía ni en blanco
        if (string.IsNullOrWhiteSpace(direccion))
        {
            Console.WriteLine("La dirección no puede estar vacía.");
            return;
        }

        direccion = direccion.Trim(); // Quitamos espacios sobrantes

        // Si es la misma página, no hacemos nada
        if (direccion.ToLower() == paginaActual.ToLower())
        {
            Console.WriteLine("Ya estás en esa página.");
            return;
        }

        pilaAtras.Push(paginaActual); // Guardamos la actual en Atrás
        paginaActual = direccion;     // Ahora la actual es la nueva
        pilaAdelante.Clear();         // Al visitar algo nuevo se borra Adelante
        Console.WriteLine("Visitando: " + paginaActual);
    }

    /// <summary>Vuelve a la página anterior.</summary>
    public void Retroceder()
    {
        string? anterior = pilaAtras.Pop(); // Sacamos la cima de Atrás

        // Si es null, no había páginas atrás
        if (anterior == null)
        {
            Console.WriteLine("No hay páginas para retroceder.");
            return;
        }

        pilaAdelante.Push(paginaActual); // La actual se va a Adelante
        paginaActual = anterior;         // Recuperamos la anterior
        Console.WriteLine("Retrocediste a: " + paginaActual);
    }

    /// <summary>Avanza a la página siguiente.</summary>
    public void Avanzar()
    {
        string? siguiente = pilaAdelante.Pop(); // Sacamos la cima de Adelante

        // Si es null, no había páginas adelante
        if (siguiente == null)
        {
            Console.WriteLine("No hay páginas para avanzar.");
            return;
        }

        pilaAtras.Push(paginaActual); // La actual se va a Atrás
        paginaActual = siguiente;     // Recuperamos la siguiente
        Console.WriteLine("Avanzaste a: " + paginaActual);
    }

    /// <summary>Muestra la página actual.</summary>
    public void MostrarPaginaActual()
    {
        Console.WriteLine("Página actual: " + paginaActual);
    }

    /// <summary>Muestra la pila Atrás.</summary>
    public void MostrarHistorialAtras()
    {
        Console.WriteLine("\nHISTORIAL ATRÁS");
        pilaAtras.Mostrar();
    }

    /// <summary>Muestra la pila Adelante.</summary>
    public void MostrarHistorialAdelante()
    {
        Console.WriteLine("\nHISTORIAL ADELANTE");
        pilaAdelante.Mostrar();
    }

    /// <summary>Dice cuántos elementos hay en cada pila.</summary>
    public void ContarPaginas()
    {
        Console.WriteLine("Páginas en Atrás: " + pilaAtras.Count());
        Console.WriteLine("Páginas en Adelante: " + pilaAdelante.Count());
        Console.WriteLine("Total: " + (pilaAtras.Count() + pilaAdelante.Count()));
    }

    /// <summary>Vacía las dos pilas pero deja la página actual.</summary>
    public void LimpiarHistorial()
    {
        pilaAtras.Clear();
        pilaAdelante.Clear();
        Console.WriteLine("Historial eliminado. Sigues en: " + paginaActual);
    }
}
