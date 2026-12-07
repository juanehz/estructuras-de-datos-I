using System;

class Program
{
    static void Main()
    {
        GestorImpresion gestor = new GestorImpresion();
        string opcion;

        do
        {
            Console.WriteLine("\n=== CENTRO DE IMPRESIÓN ===");
            Console.WriteLine("1. Registrar trabajo");
            Console.WriteLine("2. Imprimir siguiente");
            Console.WriteLine("3. Consultar próximo");
            Console.WriteLine("4. Mostrar pendientes");
            Console.WriteLine("5. Contar pendientes");
            Console.WriteLine("6. Total de páginas pendientes");
            Console.WriteLine("7. Mostrar estadísticas");
            Console.WriteLine("8. Cancelar pendientes");
            Console.WriteLine("0. Salir");
            Console.Write("Opción: ");
            opcion = Console.ReadLine() ?? "0"; // Si se acaba la entrada, salimos.

            switch (opcion)
            {
                case "1":
                    string? usuario = LeerTexto("Usuario: ");
                    if (usuario == null) return;
                    string? documento = LeerTexto("Documento: ");
                    if (documento == null) return;
                    int? paginas = LeerPaginas("Páginas: ");
                    if (paginas == null) return;
                    gestor.RegistrarTrabajo(usuario, documento, paginas.Value);
                    break;
                case "2": gestor.ImprimirSiguiente(); break;
                case "3": gestor.ConsultarProximo(); break;
                case "4": gestor.MostrarPendientes(); break;
                case "5": gestor.ContarPendientes(); break;
                case "6": gestor.TotalPaginasPendientes(); break;
                case "7": gestor.MostrarEstadisticas(); break;
                case "8": gestor.CancelarPendientes(); break;
                case "0": Console.WriteLine("Hasta pronto."); break;
                default: Console.WriteLine("Opción inválida."); break;
            }
        } while (opcion != "0");
    }

    // Pide un texto hasta que no esté vacío. Devuelve null si termina la entrada.
    static string? LeerTexto(string mensaje)
    {
        while (true)
        {
            Console.Write(mensaje);
            string? texto = Console.ReadLine();
            if (texto == null) return null;
            if (!string.IsNullOrWhiteSpace(texto)) return texto.Trim();
            Console.WriteLine("El campo es obligatorio.");
        }
    }

    // Pide un entero mayor que cero. Rechaza letras, vacíos, 0 y negativos.
    static int? LeerPaginas(string mensaje)
    {
        while (true)
        {
            Console.Write(mensaje);
            string? texto = Console.ReadLine();
            if (texto == null) return null;
            if (int.TryParse(texto, out int paginas) && paginas > 0) return paginas;
            Console.WriteLine("Ingrese un número entero mayor que cero.");
        }
    }
}
