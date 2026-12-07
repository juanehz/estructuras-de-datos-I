using System;

/// <summary>Controla el registro, la impresión y las estadísticas.</summary>
public class GestorImpresion
{
    private readonly ColaImpresion pendientes = new ColaImpresion();
    private int siguienteCodigo = 1;     // Código consecutivo del próximo trabajo.
    private int trabajosImpresos = 0;    // Estadística: trabajos ya impresos.
    private int paginasImpresas = 0;     // Estadística: páginas ya impresas.

    // 1. Crea el trabajo con un código nuevo y lo encola.
    public void RegistrarTrabajo(string usuario, string documento, int paginas)
    {
        TrabajoImpresion trabajo = new TrabajoImpresion(siguienteCodigo, usuario, documento, paginas);
        siguienteCodigo++;
        pendientes.Enqueue(trabajo);
        Console.WriteLine($"Trabajo registrado: {trabajo}");
    }

    // 2. Retira el primero y actualiza las estadísticas.
    public void ImprimirSiguiente()
    {
        TrabajoImpresion? trabajo = pendientes.Dequeue();

        if (trabajo == null)
        {
            // Cola vacía: solo mensaje, las estadísticas no cambian.
            Console.WriteLine("No hay trabajos por imprimir.");
            return;
        }

        trabajosImpresos++;
        paginasImpresas += trabajo.Paginas;
        Console.WriteLine($"Imprimiendo: {trabajo}");
    }

    // 3. Muestra el primero sin retirarlo.
    public void ConsultarProximo()
    {
        TrabajoImpresion? trabajo = pendientes.Peek();
        if (trabajo == null)
            Console.WriteLine("No hay trabajos pendientes.");
        else
            Console.WriteLine($"Próximo trabajo: {trabajo}");
    }

    // 4. Lista los trabajos en orden FIFO.
    public void MostrarPendientes()
    {
        pendientes.Mostrar();
    }

    // 5. Muestra cuántos trabajos hay pendientes.
    public void ContarPendientes()
    {
        Console.WriteLine($"Trabajos pendientes: {pendientes.Count()}");
    }

    // 6. Muestra la suma de páginas que aún están en cola.
    public void TotalPaginasPendientes()
    {
        Console.WriteLine($"Páginas pendientes: {pendientes.TotalPaginas()}");
    }

    // 7. Muestra las estadísticas generales.
    public void MostrarEstadisticas()
    {
        Console.WriteLine($"Trabajos impresos: {trabajosImpresos}");
        Console.WriteLine($"Páginas impresas: {paginasImpresas}");
        Console.WriteLine($"Trabajos pendientes: {pendientes.Count()}");
    }

    // 8. Vacía la cola; no toca las estadísticas ni reinicia los códigos.
    public void CancelarPendientes()
    {
        pendientes.Clear();
        Console.WriteLine("Trabajos pendientes cancelados.");
    }
}
